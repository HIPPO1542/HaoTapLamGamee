using System;
using MaPhap.Stats;
using MaPhap.Elements;

namespace MaPhap.Core
{
    [Serializable]
    public sealed class Companion
    {
        public bool Owned, AutoSpecial=true;
        public int Species, Mode, Skill=-1, Passive=-1, Diet, Plan;
        public ElementType Element;
        public long TL,TN,Hp,Ki,ReviveAt,NextMeal,FoodUntil,RestAt;
        public long[] Next=new long[4];
        public int[] Base=new int[5], Points=new int[4], Gear=new int[4], Plus=new int[4];
        public long[] Invested=new long[5];
        private static CompanionRules R => CompanionRules.Data;
        public string Name => R.names[Species];
        public int Stage => TL>=R.power[3]?3:TL>=R.power[2]?2:TL>=R.power[1]?1:0;
        public int Link => Array.FindLastIndex(R.fusion,x=>TL>=x*1000000L);
        public int Level(int slot) => Array.FindLastIndex(R.levels,x=>Points[slot]>=x)+1;
        public int Strength(int slot) => R.scale[Level(slot)-1];
        public string Move(int slot) => slot>Stage?"Chưa mở":slot switch
        {
            0=>R.basic[Species],1=>R.active[Skill],2=>R.passive[Passive],_=>R.ultimate[Species]
        };

        public static Companion Roll(int species,Random rng)
        {
            var pet=new Companion{Owned=true,Species=species,Element=(ElementType)rng.Next(5)};
            for(int i=0;i<5;i++)
            {
                int k=species*5+i;
                pet.Base[i]=rng.Next(R.low[k],R.high[k]+1);
            }
            pet.Hp=pet.Total(0);
            pet.Ki=pet.Total(1);
            return pet;
        }

        public void Learn(Random rng)
        {
            if(Stage>=1 && Skill<0)
            {
                int n=rng.Next(100), k=Species*3;
                Skill=n<R.group[k]?rng.Next(4):n<R.group[k+1]?4:n<R.group[k+2]?rng.Next(5,7):7;
            }
            if(Stage>=2 && Passive<0) Passive=rng.Next(10);
        }

        public void Train(int slot)
        {
            if(Stage>=slot) Points[slot]=Math.Min(R.levels[6],Points[slot]+R.gain[slot]);
        }

        public int Raw(int i)
        {
            int slot=i switch {0=>2,1 or 4=>3,2=>0,_=>1};
            int b=Gear[slot];
            if(b==0) return Base[i];
            int col= i switch {0=>2,1=>3,2=>0,3=>1,_=>4};
            return Base[i]+R.gear[(b-1)*5+col]*(100+Plus[slot]*8)/100;
        }

        public int Total(int i)
        {
            int percent=Element==ElementType.Tho && (i==0 || i==3)?10:Element==ElementType.Kim && i==2?8:0;
            if (Passive>=0)
            {
                int k=Strength(2);
                if(Passive==1 && i==4) return Raw(i)+(5*k+50)/100;
                percent+=(Passive,i) switch {(0,2)=>12*k/100,(3,0)=>15*k/100,(4,1)=>20*k/100,_=>0};
            }
            return Raw(i)*(100+percent)/100;
        }

        public StatSettings Settings => new StatSettings{BaseHp=Total(0),BaseKi=Total(1),BaseCongLuc=Total(2),BaseGiap=Total(3),BaseChiMang=Total(4)};

        public int Buy(int i,int count)
        {
            int done=0;
            var type=(StatType)i;
            int step=(int)StatUpgradeRules.Step(type);
            while(done<count && Base[i]+step<=R.caps[i])
            {
                long price=StatUpgradeRules.CostOne(type,Base[i],UpgradeCostSettings.Default);
                if (TN<price) break;
                TN-=price;
                Invested[i]+=price;
                Base[i]+=step;
                done++;
            }
            return done;
        }

        public bool Allocate()
        {
            if(Plan==0) return false;
            int n=0;
            while(n<100)
            {
                int best=-1;
                double min=double.MaxValue;
                for(int i=0;i<5;i++)
                {
                    if(Base[i]+StatUpgradeRules.Step((StatType)i)>R.caps[i]) continue;
                    double ratio=(double)Invested[i]/R.auto[(Plan-1)*5+i];
                    if(ratio<min) {min=ratio;best=i;}
                }
                if(best<0 || Buy(best,1)==0) break;
                n++;
            }
            return n>0;
        }
    }
}
