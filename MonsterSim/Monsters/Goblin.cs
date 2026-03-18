namespace MonsterSim.Monsters
{
    public class Goblin : MonsterBase
    {
        public Goblin()
        {
            HP = Random.Shared.Next(20,50);
            MaxHP = HP;
            Atk = 12;
            Def = 3;
            Init = Random.Shared.Next(1, 5);

            monsterID = MonsterID.Goblin;

            monsterPic =
            [
                "                        GOBLIN                       ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
                "                        ⣠⣶⣿⣿⣶⣄                       ",
                "                      ⣠⣾⣿⣿⣿⣿⣿⣿⣷⣄                     ",
                "                    ⢀⡼⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⢧⡀                   ",
                "             ⠢⣤⣀⡀⠀⠀⠀⢿⣧⣄⡉⠻⢿⣿⣿⡿⠟⢉⣠⣼⡿⠀⠀⠀⠀⣀⣤⠔            ",
                "              ⠈⢻⣿⣶⠀⣷⠀⠉⠛⠿⠶⡴⢿⡿⢦⠶⠿⠛⠉⠀⣾⠀⣶⣿⡟⠁             ",
                "                ⠻⣿⡆⠘⡇⠘⠷⠠⠦⠀⣾⣷⠀⠴⠄⠾⠃⢸⠃⢰⣿⠟               ",
                "                 ⠋⢠⣾⣥⣴⣶⣶⣆⠘⣿⣿⠃⣰⣶⣶⣦⣬⣷⡄⠙                ",
                "                  ⢋⠛⠻⠿⣿⠟⢹⣆⠸⠇⣰⡏⠻⣿⠿⠟⠛⡙                 ",
                "                  ⠈⢧⡀⠠⠄⠀⠈⠛⠀⠀⠛⠁⠀⠠⠄⢀⡼⠁                 ",
                "                   ⠈⢻⣦⡀⠃⠀⣿⡆⢰⣿⠀⠘⢀⣴⡟⠁                  ",
                "                     ⠹⣿⣦⡀⠘⠇⠸⠃⢀⣴⣿⠏                    ",
                "                      ⠘⢿⣿⣷⣄⣠⣾⣿⡿⠃                     ",
                "                        ⠙⠻⣿⣿⠟⠋                       ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
                "                                                     ",
            ];
        }

        public override ConsoleColor MonsterColor => ConsoleColor.Cyan;
    }
}