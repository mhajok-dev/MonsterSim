using MonsterSim.Monsters;

namespace MonsterSim
{
    public static class BattleEngine
    {
        private static MonsterBase _displayLeft = null!;
        private static MonsterBase _displayRight = null!;

        public static void MonsterFight(MonsterBase firstFighter, MonsterBase secondFighter)
        {
            _displayLeft = firstFighter;
            _displayRight = secondFighter;

            do
            {
                ExecuteTurn(firstFighter, secondFighter);
                if (secondFighter.IsDead)
                    break;

                ExecuteTurn(secondFighter, firstFighter);
                Console.Clear();

            } while (!firstFighter.IsDead && !secondFighter.IsDead);
        }

        private static void ExecuteTurn(MonsterBase attacker, MonsterBase defender)
        {
            defender.TakeDmg(attacker.Attack(), out int dmg);

            string attackerString = attacker.ID.ToString().ToUpper();

            DisplayBattleScreen();
            ConsoleUI.LogAttack(attacker, defender, dmg);

            string? attackLog = attacker.OnAttack(dmg);
            string? turnLog = attacker.OnTurnEnd();

            if (LogSkill(attackerString, attackLog, turnLog))
            {
                DisplayBattleScreen();
                ConsoleUI.LogAttack(attacker, defender, dmg);
                LogSkill(attackerString, attackLog, turnLog);
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Press [ENTER] to proceed...");
            Console.ResetColor();
            Console.ReadLine();
        }

        private static void DisplayBattleScreen()
        {
            string firstFighterString = _displayLeft.ID.ToString().ToUpper();
            string secondFighterString = _displayRight.ID.ToString().ToUpper();

            Console.Clear();
            ConsoleUI.DisplayFightingScreen(_displayLeft, _displayRight);
            ConsoleUI.DisplayHPBar(_displayLeft, firstFighterString);
            ConsoleUI.DisplayHPBar(_displayRight, secondFighterString);
            Console.WriteLine();
        }

        private static bool LogSkill(string fighterString, string? attackLog, string? turnLog)
        {
            if (attackLog == null && turnLog == null) return false;

            if (attackLog != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{fighterString} ");
                Console.WriteLine(attackLog);
                Console.ResetColor();
            }
            if (turnLog != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{fighterString} ");
                Console.WriteLine(turnLog);
                Console.ResetColor();
            }
            return true;
        }

        public static (MonsterBase first, MonsterBase second) DetermineOrder(MonsterBase a, MonsterBase b)
        {
            if (a.Init > b.Init) return (a, b);
            if (b.Init > a.Init) return (b, a);

            bool coinFlip = Random.Shared.Next(2) == 0;
            return coinFlip ? (a, b) : (b, a);
        }
    }
}