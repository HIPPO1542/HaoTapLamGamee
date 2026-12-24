using MaPhap.Enemies;
using MaPhap.Player;
using UnityEngine;

namespace MaPhap.World
{
    public sealed class AtlasStage : MonoBehaviour
    {
        public static bool Preview
        {
#if UNITY_EDITOR
            get => Application.isPlaying && UnityEditor.SessionState.GetBool("MaPhap.AtlasPreview",false);
            set => UnityEditor.SessionState.SetBool("MaPhap.AtlasPreview",value);
#else
            get => false;
#endif
        }
        private int _zone;
        private Transform _planes;
        private float _middle;
        private Camera _camera;
        private PlayerMotor2D _player;
        private OriginJourney _journey;
        private Rigidbody2D _body;

        internal static bool Install(MapInfo map,int i,bool trial = false)
        {
            var prefab=Resources.Load<GameObject>("Atlas/"+i);
            if (!prefab) throw new System.InvalidOperationException(WorldAtlas.Name(i));
            foreach(var root in map.gameObject.scene.GetRootGameObjects())
                if(root.name is "Enemies" or "CocTap") root.SetActive(false);
            foreach(string name in new[]{"Canh","L6_Ground","Exits"})
                map.transform.Find(name).gameObject.SetActive(false);
            var stage=new GameObject(WorldAtlas.Name(i)).AddComponent<AtlasStage>();
            stage.gameObject.SetActive(false);
            stage.transform.SetParent(map.transform,false);
            stage._zone=i;
            var terrain=Instantiate(prefab,stage.transform,false);
            foreach(var enemy in terrain.GetComponentsInChildren<EnemyController>(true))
                if (enemy.name=="Flight") Flight(enemy);
            foreach(var gate in terrain.GetComponentsInChildren<MapExit>(true))
            {
                string condition=WorldAtlas.Requirement(i,WorldAtlas.Number(gate.TargetScene));
                if (!trial && !Preview && condition!=null && (i,WorldAtlas.Number(gate.TargetScene)) is not ((11,13) or (17,18))) gate.Redirect(gate.DisplayName+"\n"+condition,"","");
            }
            stage.gameObject.SetActive(true);
            map.ExtendRight(WorldAtlas.Right(i));
            map.Setup(WorldAtlas.Name(i),WorldAtlas.Safe(i),terrain.GetComponent<RegionalMap>().Entry,map.HeightRange);
            return true;
        }

        private static void Flight(EnemyController enemy)
        {
            var form = enemy.Definition;
            enemy.name = form.DisplayName;
            enemy.ConfigureFlight(form,enemy.transform.position.x);
        }

        internal void Backdrop(Camera camera)
        {
            _camera=camera;
            _planes=transform.GetChild(0).Find("AtlasLayers");
            _middle=(WorldAtlas.Right(_zone)-10)*.5f;
            _journey=FindAnyObjectByType<OriginJourney>();
            if (!_journey) return;
            _player=_journey.GetComponent<PlayerMotor2D>();
            _body=_player.GetComponent<Rigidbody2D>();
        }

        private void LateUpdate()
        {
            if (!_camera || !_planes) return;
            var at=_camera.transform.position;
            float viewH = _camera.orthographicSize*2;
            float viewW = viewH*_camera.aspect;
            float pan = Mathf.Clamp((at.x-_middle)/Mathf.Max(1,_middle+10-viewW*.5f),-1,1);
            for (int i=0;i<3;i++)
            {
                // Mép ảnh luôn ngoài khung hình kể cả khi đổi tỉ lệ màn hình và bay sát trần.
                var plane = _planes.GetChild(i);
                float width = i==0 ? 47.75f : 32;
                float height = i==0 ? 7.6875f : 12;
                float scale = Mathf.Max((viewH+1.7f)/height,(viewW+3)/width);
                float room = Mathf.Max(0,(width*scale-viewW)*.5f-.12f);
                float x = pan*room*(i==0?.77f:i==1?.87f:.97f);
                float y = Mathf.Clamp((at.y-4)*.13f,-.65f,.65f);
                plane.position = new Vector3(at.x-x,at.y-y);
                plane.localScale = Vector3.one*scale;
            }
        }

        private void FixedUpdate()
        {
            if (!_player || MapTravel.Busy || _journey.Stats.IsDead) return;
            var p=_body.position;
            if (_zone==8) _player.TerrainSpeed=p.y<0 && !_player.IsFlying ? .9f : 1f;
            if (_zone==16 && p.y<-.8f)
            {
                int span=Mathf.Clamp(Mathf.FloorToInt((p.x+12)/20),0,4);
                _journey.Stats.PayHp(_journey.Stats.Hp/20);
                _body.linearVelocity=Vector2.zero;
                _body.position=new Vector2(-6+20*span,3+span%2);
            }
            if (_zone==14 && _player.IsFlying && _player.Input!=null && _player.Input.Move.sqrMagnitude<.01f && _player.AutoMove.sqrMagnitude<.01f)
                _body.position+=Vector2.left*(Mathf.Max(0,Mathf.Sin(Time.time*1.7f))*Time.fixedDeltaTime);
        }

        private void OnDestroy()
        {
            if (_player && _zone==8) _player.TerrainSpeed=1f;
        }
    }
}
