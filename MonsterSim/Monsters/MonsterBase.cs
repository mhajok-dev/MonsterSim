namespace MonsterSim.Monsters
{
    /// <summary>
    /// It is the base class of all monsters
    /// </summary>
    public abstract class MonsterBase
    {
        //─── Protected ──────────────

        //─── Variables ──────────────
        protected MonsterID monsterID;
        protected string[] monsterPic = [];

        //─── Public ──────────────

        //─── Variables ──────────────
        public int HP { get; protected set; }
        public int MaxHP { get; protected set; }
        public int Atk { get; protected set; }
        public int Def { get; protected set; }
        public int Init { get; protected set; }
        public bool IsDead { get; protected set; }
        public abstract ConsoleColor MonsterColor { get; }

        //─── Methods ──────────────
        public bool TakeDmg(int damage, out int dmg)
        {
            dmg = Math.Max(0, damage - Def);
            HP = Math.Max(0, HP - dmg);

            if (HP == 0)
                return IsDead = true;

            return IsDead = false;
        }

        //─── Skills ──────────────
        public virtual string? OnAttack(int damage) { return null; }
        public virtual string? OnTurnEnd() { return null; }
        public virtual int Attack() => Random.Shared.Next(Math.Max(1, Atk - 2), Atk + 3);

        //─── Properties ──────────────
        public MonsterID ID => monsterID;
        public string[] Pic => monsterPic;
    }
}
