using MaPhap.Enemies;
using MaPhap.Placeholder;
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
        private RaptorArt _wings;
        private EnemyDefinition _bird;
        private Transform _planes;
        private float _middle;
        private Camera _camera;
        private PlayerMotor2D _player;
        private OriginJourney _journey;
        private Rigidbody2D _body;

        internal static bool Install(MapInfo map,int i)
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
                if (enemy.name=="Flight") stage.Flight(enemy);
            foreach(var gate in terrain.GetComponentsInChildren<MapExit>(true))
            {
                string condition=WorldAtlas.Requirement(i,WorldAtlas.Number(gate.TargetScene));
                if (!Preview && condition!=null) gate.Redirect(gate.DisplayName+"\n"+condition,"","");
            }
            stage.gameObject.SetActive(true);
            map.ExtendRight(WorldAtlas.Right(i));
            map.Setup(WorldAtlas.Name(i),WorldAtlas.Safe(i),terrain.GetComponent<RegionalMap>().Entry,map.HeightRange);
            return true;
        }

        private void Flight(EnemyController enemy)
        {
            if (!_bird)
            {
                _wings=new RaptorArt(WorldAtlas.Theme(_zone));
                var f=_wings.Frames;
                _bird=Instantiate(enemy.Definition);
                _bird.SetRegionalForm(enemy.Definition,enemy.Definition.DisplayName,f,1.5f);
                var flap=new Sprite[12];
                System.Array.Copy(f,flap,12);
                _bird.SetupFrames(flap,flap,new[]{f[0],f[12],f[13],f[14],f[7]},new[]{f[7],f[9]},new[]{f[3],f[5],f[6]});
            }
            enemy.name=_bird.DisplayName;
            enemy.ConfigureFlight(_bird,enemy.transform.position.x);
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
            float scale=Mathf.Max(1.76f,2*_camera.orthographicSize*_camera.aspect/27+1.06f);
            for(int i=0;i<3;i++)
            {
                float delta=i==0?0:i==1?.09f:.21f;
                var plane=_planes.GetChild(i);
                plane.position=new Vector3(at.x+(_middle-at.x)*delta,at.y+(4-at.y)*delta);
                plane.localScale=Vector3.one*scale;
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
            _wings?.Dispose();
            if (_bird) Destroy(_bird);
        }
    }
}
