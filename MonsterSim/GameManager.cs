using MonsterSim.Monsters;

namespace MonsterSim
{
    public static class GameManager
    {
        public static void Main()
        {
            Console.Title = "Monsterfight-Simulator";
            Console.CursorVisible = false;
            Console.OutputEncoding = System.Text.Encoding.Unicode;

            do
            {
                Console.Clear();
                ConsoleUI.PrintTitleScreen();

                MonsterBase monsterA;
                MonsterBase monsterB;

                do
                {
                    monsterA = ConsoleUI.ChooseMonster("first");
                    monsterB = ConsoleUI.ChooseMonster("second");

                    if (monsterA.ID == monsterB.ID)
                        ConsoleUI.PrintSameRaceError();

                } while (monsterA.ID == monsterB.ID);

                (MonsterBase firstFighter, MonsterBase secondFighter) = BattleEngine.DetermineOrder(monsterA, monsterB);
                BattleEngine.MonsterFight(firstFighter, secondFighter);
                ConsoleUI.PrintEndScreen(firstFighter, secondFighter);

            } while (ConsoleUI.AskPlayAgain());
        }
    }
}