using MonsterSim.Monsters;

namespace MonsterSim
{
    public static class ConsoleUI
    {
        public static void PrintTitleScreen()
        {
            Console.SetCursorPosition(30, Console.CursorTop);
            Console.WriteLine("WELCOME TO");
            const string title =
            @"
                • ▌ ▄ ·.        ▐ ▄ .▄▄ ·▄▄▄▄▄▄▄▄ .▄▄▄  ▄ •▄  ▄▄▄· • ▌ ▄ ·.  ▄▄▄··▄▄▄
                ·██ ▐███▪▪     •█▌▐█▐█ ▀.•██  ▀▄.▀·▀▄ █·█▌▄▌▪▐█ ▀█ ·██ ▐███▪▐█ ▄█▐▄▄·
                ▐█ ▌▐▌▐█· ▄█▀▄ ▐█▐▐▌▄▀▀▀█▄▐█.▪▐▀▀▪▄▐▀▀▄ ▐▀▀▄·▄█▀▀█ ▐█ ▌▐▌▐█· ██▀·██▪ 
                ██ ██▌▐█▌▐█▌.▐▌██▐█▌▐█▄▪▐█▐█▌·▐█▄▄▌▐█•█▌▐█.█▌▐█ ▪▐▌██ ██▌▐█▌▐█▪·•██▌.
                ▀▀  █▪▀▀▀ ▀█▄▀▪▀▀ █▪ ▀▀▀▀ ▀▀▀  ▀▀▀ .▀  ▀·▀  ▀ ▀  ▀ ▀▀  █▪▀▀▀.▀   ▀▀▀ 
                .▄▄ · ▪  • ▌ ▄ ·. ▄• ▄▌▄▄▌   ▄▄▄·▄▄▄▄▄      ▄▄▄                      
                ▐█ ▀. ██ ·██ ▐███▪█▪██▌██•  ▐█ ▀█•██  ▪     ▀▄ █·                    
                ▄▀▀▀█▄▐█·▐█ ▌▐▌▐█·█▌▐█▌██▪  ▄█▀▀█ ▐█.▪ ▄█▀▄ ▐▀▀▄                     
                ▐█▄▪▐█▐█▌██ ██▌▐█▌▐█▄█▌▐█▌▐▌▐█ ▪▐▌▐█▌·▐█▌.▐▌▐█•█▌                    
                 ▀▀▀▀ ▀▀▀▀▀  █▪▀▀▀ ▀▀▀ .▀▀▀  ▀  ▀ ▀▀▀  ▀█▄▀▪.▀  ▀                    
            ";
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(title);
            Console.ResetColor();
            Thread.Sleep(2000);
            Console.Clear();

            Console.WriteLine("Welcome to monsterfight-simulator\n");
        }

        public static void PrintEndScreen(MonsterBase firstFighter, MonsterBase secondFighter)
        {
            Console.Clear();
            string firstFighterString = firstFighter.ID.ToString().ToUpper();
            string secondFighterString = secondFighter.ID.ToString().ToUpper();

            if (firstFighter.IsDead)
                Console.WriteLine($"{firstFighterString} died.\n{secondFighterString} has won.\n\n");
            else
                Console.WriteLine($"{secondFighterString} died.\n{firstFighterString} has won.\n\n");

            Console.WriteLine("THANKS FOR PLAYING MY MONSTERFIGHT SIMULATOR.");
            Console.WriteLine("I HOPE YOU ENJOYED TO PLAY THIS GAME.");
            Console.ReadLine();
        }

        public static void DisplayFightingScreen(MonsterBase firstMonster, MonsterBase secondMonster)
        {
            string[] picA = firstMonster.Pic;
            string[] picB = secondMonster.Pic;
            int lines = Math.Max(picA.Length, picB.Length);

            for (int i = 0; i < lines; i++)
            {
                Console.ForegroundColor = firstMonster.MonsterColor;
                string lineA = i < picA.Length ? picA[i] : new string(' ', 20);
                Console.Write(lineA);

                Console.ResetColor();
                Console.Write("       ");

                Console.ForegroundColor = secondMonster.MonsterColor;
                string lineB = i < picB.Length ? picB[i] : "";
                Console.WriteLine(lineB);
            }
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine();
        }

        public static void DisplayHPBar(MonsterBase monster, string name)
        {
            int hp = monster.HP;
            int maxHP = monster.MaxHP;

            const int barLength = 20;
            int filled = (int)((double)hp / maxHP * barLength);
            int empty = barLength - filled;

            string bar = new string('█', filled) + new string('░', empty);

            ConsoleColor hpColor = hp > maxHP * 0.5 ? ConsoleColor.Green :
                                   hp > maxHP * 0.2 ? ConsoleColor.Yellow :
                                   ConsoleColor.Red;

            Console.ForegroundColor = monster.MonsterColor;
            Console.Write($"  {name,-10} ");

            Console.ForegroundColor = hpColor;
            Console.Write($"[{bar}] {hp}/{maxHP}");

            Console.ResetColor();
            Console.WriteLine();
        }

        public static void LogAttack(MonsterBase attacker, MonsterBase defender, int dmg)
        {
            Console.ForegroundColor = attacker.MonsterColor;
            Console.Write(attacker.ID.ToString().ToUpper());
            Console.ResetColor();
            Console.Write(" did ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(dmg.ToString());
            Console.ResetColor();
            Console.Write(" damage to ");
            Console.ForegroundColor = defender.MonsterColor;
            Console.Write(defender.ID.ToString().ToUpper());
            Console.ResetColor();
            Console.WriteLine(".");
        }

        public static MonsterBase ChooseMonster(string monsterNumber)
        {
            Console.WriteLine($"Please choose your {monsterNumber} contender!\n");
            Console.WriteLine("| [1] Orc | [2] Troll | [3] Goblin | [4] Dragon | [5] Vampire |\n");

            int monsterInput;
            bool check = false;

            do
            {
                if (check)
                    Console.WriteLine("Please enter only number between 1 - 5");
                else
                    Console.Write($"Please enter the number of your {monsterNumber} monster: ");


                check = int.TryParse(Console.ReadLine(), out monsterInput);
            } while ((!check) || !(monsterInput < 6 && monsterInput > 0));

            Console.Clear();
            Console.WriteLine($"You have chosen {(MonsterID)monsterInput} as your {monsterNumber} contender\n");
            Console.ReadKey();
            Console.Clear();

            return MonsterFactory.CreateMonster((MonsterID)monsterInput);
        }

        public static void PrintSameRaceError()
        {
            Console.WriteLine("Two monsters of the same race can't fight each other.");
            Console.WriteLine("Please choose again!\n");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Press [Enter] to proceed...");
            Console.ResetColor();
            Console.ReadLine();
            Console.Clear();
        }

        public static bool AskPlayAgain()
        {
            Console.WriteLine("Do you want to play again? [Y/N]");
            string? input = Console.ReadLine();
            return input?.ToUpper() == "Y";
        }
    }
}