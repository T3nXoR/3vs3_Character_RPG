namespace Classes
{
    public class Character
    {
        public Character(string name, int maxHP, int dmg, int def)
        {
            Name = name;
            MaxHP = maxHP;
            CurHP = maxHP;
            Dmg = dmg;
            Def = def;
            IsTurn = false;
            IsAlive = true;
        }

        public string Name { get; set; } // 캐릭터명
        public int MaxHP { get; set; } // 최대 생명력
        public int CurHP { get; set; } // 현재 생명력
        public int Dmg { get; set; } // 공격력
        public int Def { get; set; } // 방어력
        public bool IsTurn { get; set; } // 해당 캐릭터 공격 차례 여부
        public bool IsAlive { get; set; } // 생존 여부(현재 생명력이 양수일 때만 참)
        public int SkillCoolDown { get; set; } // 스킬 쿨타임(턴)
        public int TurnsUntilSkillReady { get; set; } // 스킬 사용 가능까지 남은 턴 수

        public virtual void Damage(int damage, Character target) // 데미지를 주는 함수
        {
            // 상대의 방어력이 본인의 공격력보다 더 크면 데미지가 들어가지 않는다.
            int actualDmg = Math.Max(damage - target.Def, 0);
            // 상대방의 생명력보다 실제 데미지가 더 크면 체력은 0이 되고 상대방은 사망한다.
            target.CurHP = Math.Max(target.CurHP - actualDmg, 0);
            if (target.CurHP == 0)
            {
                target.IsAlive = false;
            }
        }
        public virtual void Heal(int heal, Character target) // 생명력을 회복하는 함수
        {
            if (target.IsAlive) // 체력을 회복시키려면 대상 캐릭터가 살아있어야 한다.
            {
                // 회복은 최대 생명력을 넘어서 할 수 없다.
                target.CurHP += Math.Min(heal, target.MaxHP - target.CurHP);
            }
        }
        public virtual void UseSkill(Player player) { } // 본인 또는 상대방의 모든 캐릭터에게 스킬 사용
        public virtual void UseSkill(Character target1, Character target2) { } // 타겟 2명에게 스킬 사용
        public virtual void UseSkill(Character target) { } // 타겟 1명에게 스킬 사용
        public virtual void UseSkill() { } // 본인에게 스킬 사용
        public virtual void OnTurnStart() // 턴 넘어갈때 실행
        {
            if (TurnsUntilSkillReady > 0) { TurnsUntilSkillReady--; }
        }

        public void DisplayStatus()
        {
            if (IsAlive)
            {
                if (IsTurn) { Console.WriteLine($"| {Name} | HP:{CurHP}/{MaxHP} Dmg:{Dmg} Def:{Def}  (*)"); }
                else { Console.WriteLine($"| {Name} | HP:{CurHP}/{MaxHP} Dmg:{Dmg} Def:{Def}"); }
                if (TurnsUntilSkillReady == 0) { Console.WriteLine($"| Remaining turns until skill is ready: {TurnsUntilSkillReady} (Ready)"); }
                else { Console.WriteLine($"| Remaining turns until skill is ready: {TurnsUntilSkillReady}"); }
            }
            else { Console.WriteLine($"| {Name} | (Dead)\n|"); }
        }
    }


    public class Knight : Character
    {
        public Knight() : base("Knight", 200, 35, 30) { SkillCoolDown = 2; }
        public override void UseSkill()
        {
            Console.WriteLine("Knight uses Shield Strengthening.");
            if (Def < 50) { Def += 5; } // 방패 강화: 본인 방어력 5 증가, 방어력은 최대 50까지 증가할 수 있다.
        }
    }
    public class Warrior : Character
    {
        public Warrior() : base("Warrior", 120, 50, 20) { SkillCoolDown = 3; }
        public override void UseSkill(Character target)
        {
            Console.WriteLine("Warrior uses Strong Attack.");
            Damage(70, target); // 강한 일격: 적에게 70의 데미지를 줌
        }
    }

    public class Archer : Character
    {
        public Archer() : base("Archer", 100, 35, 5) { SkillCoolDown = 2; }
        public override void UseSkill(Character target)
        {
            Console.WriteLine("Archer uses Sniper Shot.");
            Random random = new Random();
            int critical_dice = random.Next(5);
            // 저격: 적에게 50의 데미지를 주나, 1/5의 확률로 치명타가 적용되어 100의 데미지를 줄 수도 있음.
            if (critical_dice == 4)
            {
                Console.WriteLine("Critical Damage!");
                Damage(100, target);
            }
            else { Damage(50, target); }
        }
    }

    public class Wizard : Character
    {
        public Wizard() : base("Wizard", 100, 40, 10) { SkillCoolDown = 2; }
        public override void UseSkill(Player opponent)
        {
            Console.WriteLine("Wizard uses Meteor Attack.");
            foreach (Character enemy in opponent.player_deck)
            {
                Damage(30, enemy); // 메테오 공격: 모든 적에게 각각 30의 데미지를 줌.
            }
        }
    }

    public class Healer : Character
    {
        public Healer() : base("Healer", 80, 20, 5) { SkillCoolDown = 1; }
        public override void UseSkill(Character target)
        {
            Console.WriteLine("Healer uses Heal.");
            Heal(30, target); // 회복: 아군 중 1명의 체력을 30 회복
        }

    }
}