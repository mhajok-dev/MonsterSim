using MonsterSim.Monsters;

namespace MonsterSim
{
    public static class MonsterFactory
    {
        public static MonsterBase CreateMonster(MonsterID monsterID)
        {
            return monsterID switch
            {
                MonsterID.Orc => new Orc(),
                MonsterID.Goblin => new Goblin(),
                MonsterID.Troll => new Troll(),
                MonsterID.Dragon => new Dragon(),
                MonsterID.Vampire => new Vampire(),
                _ => new Orc()
            };
        }
    }
}
