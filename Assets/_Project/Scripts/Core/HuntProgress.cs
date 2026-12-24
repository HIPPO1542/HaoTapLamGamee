using System;
using System.Collections.Generic;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.World;

namespace MaPhap.Core
{
    [Serializable]
    public sealed class HuntProgress
    {
        public long LastWorld;
        public int WorldMarks;
        public bool Paper, Rubbing, Returned, Cave, Leader, Reported, Bridge, Guardian;
        public int Crabs, Bats, Training, Kills, Bones, Chests, Champion, Participation;
        public int[] Food=new int[4], Stored=new int[12];
        public long FusionEnd, FusionNext;
        public Companion Pet=new Companion();
        public List<Companion> Offers=new List<Companion>();
        public bool Ready => Leader && Crabs>=10 && Bats>=40;
        public int Through => Reported ? Guardian ? 23 : 17 : 12;
        public bool Allows(string key,ElementType local,ElementType home) => key switch
        {
            "Map_W12"=>Cave && !Ready && !Reported,
            "Map_TanTich"=>local==home && Paper && !Rubbing && !Returned,
            _=>false
        };

        public void Count(string key,EnemyDefinition enemy)
        {
            if (key=="Map_W12" && Cave && !Reported)
            {
                if(enemy.Rank==EnemyRank.ThuLinh) Leader=true;
                else if(enemy.name=="Zone12_1") Crabs=Math.Min(Crabs+1,10);
                else if(enemy.name=="Zone12_0") Bats=Math.Min(Bats+1,40);
            }
            if(key=="Map_W17" && enemy.Rank==EnemyRank.ThuLinh) Guardian=true;
        }

        public void Award(OriginProfile owner,int species,bool top,bool participant)
        {
            var rng=new Random(Guid.NewGuid().GetHashCode());
            Offers.Add(Companion.Roll(species,rng));
            if (top) Champion++;
            if (participant) Participation++;
        }

        public void Decide(OriginProfile owner,bool accept)
        {
            if (Offers.Count==0) return;
            if(accept)
            {
                for(int i=0;i<4;i++)
                    if(Pet.Gear[i]>0) Store(i,Pet.Gear[i],Pet.Plus[i]);
                Pet=Offers[0];
                owner.Inventory.UnlockPet(OriginBag.AwakenedContract);
                if(owner.Inventory.ActiveContract==0) owner.Inventory.TogglePet(OriginBag.AwakenedContract);
                if(Training<4) Kills=0;
            }
            else Chests++;
            Offers.RemoveAt(0);
        }

        // Túi trang bị thú tách khỏi túi đồ người, bảo toàn cả cấp + khi đổi thú.
        public int[] Upgrades=new int[72];
        public void Store(int i,int tier,int plus=0)
        {
            int key=(tier-1)*4+i;
            Stored[key]++;
            Upgrades[key*6+plus]++;
        }

        public bool Swap(int slot,int tier)
        {
            int key=(tier-1)*4+slot;
            if(tier>0 && (Stored[key]==0 || Pet.TL<CompanionRules.Data.power[tier==1?0:tier])) return false;
            int plus=0;
            if(tier>0)
            {
                for(int k=5;k>=0;k--)
                    if(Upgrades[key*6+k]>0) {plus=k;Upgrades[key*6+k]--;break;}
                Stored[key]--;
            }
            if(Pet.Gear[slot]>0) Store(slot,Pet.Gear[slot],Pet.Plus[slot]);
            Pet.Gear[slot]=tier;
            Pet.Plus[slot]=plus;
            return true;
        }
    }
}
