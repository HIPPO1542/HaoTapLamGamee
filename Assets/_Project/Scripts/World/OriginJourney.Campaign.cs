using MaPhap.Player;
using MaPhap.Combat;
using MaPhap.Core;
using MaPhap.Placeholder;
using MaPhap.Enemies;
using UnityEngine;

namespace MaPhap.World
{
    public sealed partial class OriginJourney
    {
        private VillageLore _homeLore;
        private OriginSettings.Hunt _targets;
        private OriginCampaign Q => Profile.Quests;
        private bool LocalRoute => Profile.Local == Profile.Element && !Station;
        private bool CompleteGoal => Q.Ready(Profile.Inventory, Data);
        private bool CanAccept => Q.Stage == Chapter.Den && !Q.Accepted && Stats.TinhLuc >= Data.DenThreshold;
        private bool AtMentor => CompleteGoal || CanAccept;
        private bool NeedSmith => Q.Stage == Chapter.Forge && !CompleteGoal && !Q.Retrying;
        private RegionalMap _level;
        private Transform _mark;
        private int _markIndex;
        private string _markName;

        private void TrackEnemy(EnemyController enemy)
        {
            var victim = enemy.GetComponent<Damageable>();
            victim.HitBy += RecordAttack;
            if (!LocalRoute) return;
            var form = enemy.Definition;
            bool first = form.Archetype == Data.Scorpion;
            bool field = Here == "Map_CanhDong" && (first || form.Archetype == Data.Wolf);
            if (field)
            {
                if (first) _firstPrey = form.DisplayName;
                else _secondPrey = form.DisplayName;
            }
            string location = LocationId;
            // Damaged chạy sau HitBy, khi sổ sát thương đã ghi cả đòn cuối của lần sống này.
            victim.Damaged += (_, _) =>
            {
                if (!this || _leaving || MapTravel.Busy || LocationId != location || !LocalRoute ||
                    !victim.Stats.IsDead || !enemy.HasContribution(Stats)) return;
                if (Profile.Step == Lesson.Hunt && field && Profile.CountKill(first,Data))
                {
                    if (Profile.Step == Lesson.Return) _view.Notify("Đủ số quái. Về gặp " + Lore.Mentor + " nhận thưởng.");
                    Save();
                }
                else if (Profile.Step == Lesson.Complete)
                {
                    bool retry = Q.Retrying, guarding = Q.Defending;
                    if (!Q.Record(Here,form,_targets,Data)) return;
                    if (guarding && !Q.Defending)
                    {
                        SetQuestMarker(_level);
                        _view.Notify(Q.SideReady ? "Đoàn xe thoát nạn rồi. Về bến quê xác nhận." : $"Đã dọn sạch chốt {Q.Posts}. Tiến tới chốt kế tiếp.");
                    }
                    else if (retry && !Q.Retrying) _view.Notify($"Đã cấp lại {Q.Stones} đá và phí rèn. Gặp {Lore.Smith}.");
                    else if (form == _targets.boss)
                        _view.ShowDenClue(form);
                    else if (Q.Stage == Chapter.Forest && CompleteGoal) _view.Notify($"Đủ {Q.Fangs(Data)} nanh. Trở về gặp {Lore.Mentor}.");
                    else if (CompleteGoal) _view.Notify("Đủ mục tiêu. Trở về gặp " + Lore.Mentor + ".");
                    else if (Q.Stage == Chapter.Forest && Q.Forest % Data.FangInterval == 0)
                        _view.Notify($"+1 Nanh Nhiễm Độc • Đã lưu {Q.Fangs(Data)} nanh trong sổ.");
                    Save();
                }
            };
        }

        public string Forge(int slot)
        {
            if (!Available || !Village || !LocalRoute || ActionText() != Lore.Smith ||
                Profile.Step != Lesson.Complete) return "Hãy trở về lò quê.";
            if (Now < Profile.CombatUntil) return "Đang giao chiến.";
            string reply = slot == -1 ? Q.Outfit(Profile,Data) : Q.Practice(Profile,Data,slot,Random.Range(0,100));
            Profile.Inventory.Apply(Profile.Element,Stats,Data);
            GetComponent<CharacterEquipment>()?.SyncInventory(Profile);
            Save();
            return reply;
        }

        public bool UseCapsule(int stone)
        {
            if (Stats.IsDead || MapTravel.Busy || !Q.UseCapsule(Profile,stone)) return false;
            Save();
            return true;
        }

        internal bool SideTurnIn(string action) => Q.SideReady && Stats.TinhLuc>=Data.BridgeThreshold(Q.Side) && Q.Side switch
        {
            Bridge.Samples => Village && LocalRoute && action==Lore.Mentor && !AtMentor,
            Bridge.Caravan => Village && LocalRoute && (action==Lore.Courier || action=="Trạm Vân Môn"),
            Bridge.Pipe => Station && action=="Vân Chi",
            _ => false
        };

        private bool CampaignInteraction(string action)
        {
            if (_mark != null && !Q.Defending && action == _markName)
            {
                if (!Q.Inspect(_markIndex)) return true;
                _view.Notify(Q.Defending ? $"Giữ chốt {Q.Posts+1} • Hạ {Data.GuardGoal} {_targets.road.DisplayName}." :
                    Q.SideReady ? SideGoal : "Đã ghi vào sổ. " + SideGoal);
                SetQuestMarker(_level);
                Save();
                return true;
            }

            bool mentor = Village && LocalRoute && action == Lore.Mentor;
            if (SideTurnIn(action))
            {
                string name = SideTitle;
                int reward = Q.ReportSide(Stats.TinhLuc, Data);
                if (reward > 0)
                {
                    Stats.GainTinh(reward);
                    _view.Reply($"{name} • +{reward:N0} TL và TN.");
                    Save();
                    return true;
                }
            }
            if (!mentor) return false;
            if (CanAccept && Q.AcceptDen(Stats.TinhLuc,Data))
            {
                _view.Reply($"Đã nhận MQ-06. Vào {DenName} hạ {Data.EliteGoal} {_targets.elite.DisplayName} và {_targets.boss.DisplayName} — bước vào là sinh tử tự chịu.");
                Save();
                return true;
            }
            if (!CompleteGoal)
            {
                _view.Reply(Q.SideReady && Q.Side == Bridge.Samples ? SideGoal : CampaignObjective());
                return true;
            }
            Chapter chapter = Q.Stage;
            if (!Q.Report(Profile,Data))
            {
                _view.Reply("Túi đã đầy. Dọn một ô để nhận Đá Hộ Thể rồi quay lại gặp Đạo Sư.");
                return true;
            }
            int gold = Data.QuestGold(chapter), tinh = Data.QuestTinh(chapter);
            _wallet.Add(gold);
            Stats.GainTinh(tinh);
            SyncSlots();
            _collect.Play(transform.position + Vector3.up * 0.32f);
            _view.Reply($"{Story(chapter)}\n+{gold:N0} Vàng • +{tinh:N0} TL và TN • {ExtraReward(chapter)}");
            Save();
            return true;
        }

        // Mỗi tuyến chọn cọc theo ao, cây và van trên nền riêng của địa phương.
        private static readonly float[,] Sites =
        {
            { 13, 7, 14 }, { 11, 24, 17 }, { 6, 18, 10 }, { 5, 3, 14 }, { 15, 20, 16 }
        };

        private void SetQuestMarker(RegionalMap level)
        {
            if (_mark != null) { _mark.gameObject.SetActive(false); Destroy(_mark.gameObject); }
            _mark = null;
            _level = level;
            if (level == null || !LocalRoute || !Q.SideOpen || Q.SideReady) return;
            float x;
            if (Q.Side == Bridge.Samples)
            {
                _markIndex = Here switch { "Map_CanhDong" => 0, "Map_BiaRung" => 1, "Map_DuongMon" => 2, _ => -1 };
                if (_markIndex < 0 || (Q.Marks & (1 << _markIndex)) != 0) return;
                x = Sites[(int)Profile.Element,_markIndex];
                _markName = _markIndex switch { 0 => "Đo cọc ao", 1 => "Đo cọc gốc cây", _ => "Đo cọc van" };
            }
            else if (Q.Side == Bridge.Caravan)
            {
                if (Here != "Map_DuongMon") return;
                _markIndex = Q.Posts;
                x = _markIndex switch { 0 => -5f, 1 => Sites[(int)Profile.Element,2], _ => 27f };
                _markName = $"Giữ chốt {_markIndex+1}";
            }
            else
            {
                if (Here != "Map_DuongMon" && Here != "Map_HangSoi") return;
                _markIndex = Here == "Map_DuongMon" ? 0 : 1;
                if ((Q.Marks & (1 << _markIndex)) != 0) return;
                x = _markIndex == 0 ? level.transform.Find("Exits/Exit_KheNut").position.x : -7f;
                _markName = _markIndex == 0 ? "Xem ống ở khe nứt" : "Xem ống cửa hang";
            }
            var floor = level.GetComponentInChildren<PolygonCollider2D>();
            var points = floor.GetPath(0);
            for (int i=1; i<points.Length-2; i++)
            {
                Vector2 a = points[i-1], b = points[i];
                if (x > b.x) continue;
                float y = Mathf.Lerp(a.y,b.y,Mathf.InverseLerp(a.x,b.x,x));
                _mark = new GameObject("QuestMarker").transform;
                _mark.SetParent(level.transform,false);
                _mark.position = floor.transform.TransformPoint(x,y,0);
                var art = _mark.gameObject.AddComponent<OriginArt>();
                var tone = Data.Element(Profile.Element).EnergyColor;
                var item = new GameObject("Prop").AddComponent<SpriteRenderer>();
                item.transform.SetParent(_mark,false);
                if (Q.Side == Bridge.Caravan)
                {
                    art.Paint(Profile.Element,tone);
                    item.sprite = art.Cart;
                }
                else item.sprite = Q.Side == Bridge.Pipe ? art.BrokenPipe() : art.SurveyPost(tone);
                item.sortingOrder = 4;
                item.transform.localPosition = Vector3.up*(item.sprite.bounds.extents.y-0.04f);
                string label = Q.Defending ? $"Đang giữ chốt {Q.Posts+1}" : _markName;
                WorldLabel.Create(_mark,label+"\n▼",Vector3.up*2.1f,new Color32(255,222,97,255),28);
                break;
            }
        }
    }
}
