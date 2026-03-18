namespace MonsterSim.Monsters
{
    public class Troll : MonsterBase
    {
        public Troll()
        {
            HP = Random.Shared.Next(20,50);
            MaxHP = HP;
            Atk = 10;
            Def = 4;
            Init = Random.Shared.Next(1, 5);

            monsterID = MonsterID.Troll;

            //HABE LEIDER KEINEN TROLL GEFUNDEN, DESWEGEN TROLL FACE ^^
            monsterPic =
            [
                "                        TROLL                        ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
                "                ⣀⣠⠤⠶⠶⣖⡛⠛⠿⠿⠯⠭⠍⠉⣉⠛⠚⠛⠲⣄                 ",
                "             ⢀⡴⠋⠁⠀⡉⠁⢐⣒⠒⠈⠁⠀⠀⠀⠈⠁⢂⢅⡂⠀⠀⠘⣧                ",
                "             ⣼⠀⠀⠀⠁⠀⠀⠀⠂⠀⠀⠀⠀⢀⣀⣤⣤⣄⡈⠈⠀⠀⠀⠘⣇               ",
                "           ⢠⡾⠡⠄⠀⠀⠾⠿⠿⣷⣦⣤⠀⠀⣾⣋⡤⠿⠿⠿⠿⠆⠠⢀⣀⡒⠼⢷⣄             ",
                "           ⣿⠊⠊⠶⠶⢦⣄⡄⠀⢀⣿⠀⠀⠀⠈⠁⠀⠀⠙⠳⠦⠶⠞⢋⣍⠉⢳⡄⠈⣧            ",
                "           ⢹⣆⡂⢀⣿⠀⠀⡀⢴⣟⠁⠀⢀⣠⣘⢳⡖⠀⠀⣀⣠⡴⠞⠋⣽⠷⢠⠇⠀⣼            ",
                "            ⢻⡀⢸⣿⣷⢦⣄⣀⣈⣳⣆⣀⣀⣤⣭⣴⠚⠛⠉⣹⣧⡴⣾⠋⠀⠀⣘⡼⠃            ",
                "            ⢸⡇⢸⣷⣿⣤⣏⣉⣙⣏⣉⣹⣁⣀⣠⣼⣶⡾⠟⢻⣇⡼⠁⠀⠀⣰⠋              ",
                "            ⢸⡇⠸⣿⡿⣿⢿⡿⢿⣿⠿⠿⣿⠛⠉⠉⢧⠀⣠⡴⠋⠀⠀⠀⣠⠇               ",
                "            ⢸⠀⠀⠹⢯⣽⣆⣷⣀⣻⣀⣀⣿⣄⣤⣴⠾⢛⡉⢄⡢⢔⣠⠞⠁                ",
                "            ⢸⠀⠀⠀⠢⣀⠀⠈⠉⠉⠉⠉⣉⣀⠠⣐⠦⠑⣊⡥⠞⠋                   ",
                "            ⢸⡀⠀⠁⠂⠀⠀⠀⠀⠀⠀⠒⠈⠁⣀⡤⠞⠋⠁                      ",
                "             ⠙⠶⢤⣤⣤⣤⣤⡤⠴⠖⠚⠛⠉⠁                          ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
            ];
        }

        public override ConsoleColor MonsterColor => ConsoleColor.Green;

        public override string? OnTurnEnd() // Troll heals 3 HP after every turn
        {
            if (!IsDead)
            {
                int hpBefore = HP;
                HP = Math.Min(MaxHP, HP + 3);
                return $"regenerates 3 HP! ({hpBefore} → {HP})";
            }
            return null;
        }
    }
}