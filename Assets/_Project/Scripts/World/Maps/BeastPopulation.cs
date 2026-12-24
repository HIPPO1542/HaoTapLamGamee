using System;
using System.Collections.Generic;

namespace MaPhap.World
{
    // Một bản ghi cho mỗi mạng, kể cả khi khu không được tải.
    [Serializable]
    public sealed class BeastPopulation
    {
        [Serializable]
        public sealed class Slot
        {
            public int Map, Zone, Species, Count, Generation, Channels;
            public bool Awake, Locked;
            public long Hp, NextHeal, Until;
            public bool Waiting => !Awake && Hp == 0;
            public HiddenMaps.Form Form => HiddenMaps.Forms[1 + Species * 2 + (Awake ? 1 : 0)];

            public void Wake(long now)
            {
                if (Waiting || Awake) return;
                Awake = true;
                NextHeal = 0;
                Hp = Form.hp;
                Until = now + HiddenMaps.Data.lifetime;
            }

            public void Clear(long now)
            {
                Awake = Locked = false;
                Channels=0;
                NextHeal = Hp = Count = 0;
                Until = now + HiddenMaps.Respawn;
            }

            public void Hit(long remaining, long now)
            {
                if (Waiting) return;
                if (remaining <= 0) { Clear(now); return; }
                var c = HiddenMaps.Data;
                long before = Hp;
                Hp = remaining;
                if (Awake || Locked || before*100 < Form.hp*c.trigger || Hp*100 >= Form.hp*c.trigger) return;
                Locked = true;
                if (++Count >= c.petGrowthHits) Wake(now);
                else if (NextHeal == 0) NextHeal = now+1;
            }

            internal void Advance(long now)
            {
                if (Awake && now >= Until) Clear(Until);
                if (NextHeal == 0 || now < NextHeal) return;
                var c = HiddenMaps.Data;
                long ticks = now-NextHeal+1;
                Hp = Math.Min(Form.hp, Hp + ticks * (Form.hp*c.recover/100));
                if (Hp*100 >= Form.hp*c.rearm) Locked = false;
                NextHeal = Hp == Form.hp ? 0 : now+1;
            }
        }

        public long WorldWindow,WorldHp;
        public int WorldUsed,WorldMilestone;
        public Slot[] Slots;
        public long Last = -1;
        public int Serial, Capacity;
        public int Revision;
        public long LastNight = -1;

        public Slot At(int map,int zone)
        {
            if (map == 0 || Slots == null) return null;
            foreach (var s in Slots)
                if (!s.Waiting && s.Map==map && s.Zone==zone) return s;
            return null;
        }

        public static bool Eligible(int n) => n>=WorldAtlas.First && n<=WorldAtlas.Last &&
            WorldAtlas.Cluster(n)<=4 && !WorldAtlas.Safe(n) && HiddenMaps.Find(WorldAtlas.Key(n))==null;

        private void Populate(long at)
        {
            int[] counts = new int[WorldAtlas.Last+1];
            int[] used = new int[counts.Length];
            foreach (var s in Slots)
            {
                s.Advance(at);
                if (s.Waiting) continue;
                counts[s.Map]++;
                used[s.Map] |= 1 << s.Zone;
            }
            // Giữ chỗ hồi trước khi lấp vị trí chưa từng sinh.
            for (int pass=0;pass<2;pass++)
            foreach (var s in Slots)
            {
                if (!s.Waiting || at<s.Until || (s.Generation==0)!=(pass==1)) continue;
                if (s.Generation==0 && (Last!=-1 || Serial>=Capacity)) continue;
                int chosen=0, choices=0;
                var rng=new Random(unchecked(HiddenMaps.Seed + Serial * 7919));
                for(int n=WorldAtlas.First;n<=WorldAtlas.Last;n++)
                    if (n!=s.Map && counts[n]<2 && Eligible(n) && rng.Next(++choices)==0) chosen=n;
                if (chosen==0 && s.Map!=0 && counts[s.Map]<2) chosen=s.Map;
                if (chosen==0) continue;
                int zone=0;
                choices=0;
                for(int z=1;z<=HiddenMaps.Zones;z++)
                    if ((used[chosen] & (1<<z))==0 && (chosen!=s.Map || z!=s.Zone) && rng.Next(++choices)==0) zone=z;
                if(zone==0) continue;
                s.Generation=++Serial;
                s.Species=rng.Next(4);
                s.Map=chosen;
                s.Zone=zone;
                s.Hp=s.Form.hp;
                s.Until=0;
                counts[chosen]++;
                used[chosen]|=1<<zone;
                Revision++;
            }
        }

        public void Tick(long now)
        {
            if (now<=Last) return;
            var c=HiddenMaps.Data;
            if (Slots==null)
            {
                Last=-1;
                Slots=new Slot[c.limit];
                int fields=0;
                for(int i=WorldAtlas.First;i<=WorldAtlas.Last;i++) if(Eligible(i)) fields++;
                // Khi thiếu bãi, chừa một phần để các lần hồi sau có thể đổi map.
                Capacity=Math.Min(c.limit,fields*2>=c.limit?fields*2:fields+fields/2);
                for(int i=0;i<Slots.Length;i++) Slots[i]=new Slot();
                Populate(now);
                Last=now-1;
            }
            // Chỉ duyệt các đợt ban đêm đã tới, không lặp từng giây ngoại tuyến.
            long offset=(c.nightStart-7)*3600L;
            long day=(Last-offset)/86400;
            for(;day<=(now-offset)/86400;day++)
            for(int m=0;m<c.nightMinutes;m+=c.nightInterval)
            {
                long t=day*86400+(c.nightStart-7)*3600+m*60;
                if(t<=Last || t>now) continue;
                Populate(t);
                var pool=new List<Slot>();
                foreach(var s in Slots) if(!s.Waiting && !s.Awake) pool.Add(s);
                var rng=new Random(unchecked((int)t ^ c.seed));
                for(int i=0;i<c.nightCount && pool.Count>0;i++)
                {
                    int k=rng.Next(pool.Count);
                    pool[k].Wake(t);
                    pool.RemoveAt(k);
                    LastNight=t;
                    Revision++;
                }
            }
            bool needed=false;
            foreach(var s in Slots)
            {
                long hp=s.Hp;
                s.Advance(now);
                if(s.Hp!=hp) Revision++;
                if(s.Waiting && s.Generation!=0 && now>=s.Until) needed=true;
            }
            if(needed) Populate(now);
            Last=now;
        }
    }
}
