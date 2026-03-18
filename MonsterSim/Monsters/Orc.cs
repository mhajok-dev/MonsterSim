
namespace MonsterSim.Monsters
{
    public class Orc : MonsterBase
    {
        public Orc()
        {
            HP = Random.Shared.Next(20, 50);
            MaxHP = HP;
            Atk = 13;
            Def = 5;
            Init = Random.Shared.Next(1, 5);

            monsterID = MonsterID.Orc;

            monsterPic =
            [
                "                         ORC                         ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
                "                          ⢀⡀                         ",
                "                         ⢠⣿⣿⡄                        ",
                "                     ⣀⣤⣶⣧⣄⣉⣉⣠⣼⣶⣤⣀                    ",
                "                   ⢰⣿⣿⣿⣿⡿⣿⣿⣿⣿⢿⣿⣿⣿⣿⡆                  ",
                "                   ⣼⣤⣤⣈⠙⠳⢄⣉⣋⡡⠞⠋⣁⣤⣤⣧                  ",
                "             ⢲⣶⣤⣄⡀⢀⣿⣄⠙⠿⣿⣦⣤⡿⢿⣤⣴⣿⠿⠋⣠⣿⠀⢀⣠⣤⣶⡖            ",
                "              ⠙⣿⠛⠇⢸⣿⣿⡟⠀⡄⢉⠉⢀⡀⠉⡉⢠⠀⢻⣿⣿⡇⠸⠛⣿⠋             ",
                "               ⠘⣷⠀⢸⡏⠻⣿⣤⣤⠂⣠⣿⣿⣄⠑⣤⣤⣿⠟⢹⡇⠀⣾⠃              ",
                "                ⠘⠀⢸⣿⡀⢀⠙⠻⢦⣌⣉⣉⣡⡴⠟⠋⡀⢀⣿⡇⠀⠃               ",
                "                  ⢸⣿⣧⠈⠛⠂⠀⠉⠛⠛⠉⠀⠐⠛⠁⣼⣿⡇                 ",
                "                  ⠸⣏⠀⣤⡶⠖⠛⠋⠉⠉⠙⠛⠲⢶⣤⠀⣹⠇                 ",
                "                     ⢹⣿⣶⣿⣿⣿⣿⣿⣿⣶⣿⡏                    ",
                "                     ⠈⠉⠉⠉⠛⠛⠛⠛⠉⠉⠉⠁                    ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
            ];
        }

        public override ConsoleColor MonsterColor => ConsoleColor.DarkYellow;
    }
}
