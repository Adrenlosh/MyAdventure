using System.Drawing;

namespace MyAdventure
{
    public enum CharatcerState
    {
        HitBlock,
        HitHole,
        HitCoin,
        HitEdge,
        HitMonster,
        Empty
    }

    public class DisplayElement
    {
        public Point Point { get; set; }

        public char Value { get; set; }
    }

    internal class Program
    {
        private static bool run = false;
        private static int score = 0;
        private static int oxygen = 100000000;
        private static DisplayElement[][] display;
        private static Random random = new Random(Guid.NewGuid().GetHashCode());
        private static Point characterPoint = new Point(5, 5);
        private static Point characterOldPoint = new Point();
        private static List<Point> monstersPoints = new List<Point>();
        private static int totalCoin = 0;
        private static int getCoin = 0;
        private static int mapWidth = Console.WindowWidth;
        private static int mapHeight = Console.WindowHeight;
        private const char emptyChar = '█';
        private const char characterChar = 'A';
        private const char coinChar = 'O';
        private const char blockChar = 'X';
        private const char holeChar = '▓';
        private const char monsterChar = '◆';

        static void Main()
        {
            Console.CursorVisible = false;
            Console.Clear();
            Console.WriteLine(@"------------MY ADVENTURE------------");
            Console.WriteLine("Enter 开始");
            Console.WriteLine("Esc 退出");
            ConsoleKey key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Escape)
                Environment.Exit(0);
            else if (key == ConsoleKey.Enter)
                GameStart();
        }

        private static void GameStart()
        {
            score = 0;
            totalCoin = 0;
            getCoin = 0;
            oxygen = 100000000;
            Console.Clear();
            run = true;
            GenerateMap();
            Task.Run(GameLoop);
            while(run)
            {
                characterOldPoint = characterPoint;
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.UpArrow:
                        characterPoint.Y--;
                        break;
                    case ConsoleKey.DownArrow:
                        characterPoint.Y++;
                        break;
                    case ConsoleKey.LeftArrow:
                        characterPoint.X--;
                        break;
                    case ConsoleKey.RightArrow:
                        characterPoint.X++;
                        break;
                    case ConsoleKey.Escape:
                        run = false;
                        break;
                }
                switch (CheckCharacterState())
                {
                    case CharatcerState.HitHole:
                    case CharatcerState.HitMonster:
                        run = false;
                        GameOver();
                        break;
                    case CharatcerState.HitCoin:
                        score += 10;
                        getCoin += 1;
                        if (getCoin >= totalCoin)
                        {
                            NextLevel();
                        }
                        break;
                    case CharatcerState.HitBlock:
                    case CharatcerState.HitEdge:
                        characterPoint = characterOldPoint;
                        break;
                    default:
                        break;
                }
                OutputDisplayItem(new DisplayElement() { Point = characterOldPoint, Value = emptyChar });
                Console.BackgroundColor = ConsoleColor.Gray;
                Console.ForegroundColor = ConsoleColor.Green;
                OutputDisplayItem(new DisplayElement() { Point = characterPoint, Value = characterChar });
                SetDefaultColor();
                ShowState();
            }
            run = false;
            GameOver();
        }

        private static void GenerateMap()
        {
            monstersPoints = new List<Point>();
            Console.Clear();
            display = new DisplayElement[mapWidth - 2][];
            for (var item = 0; item < display.Length; item++)
            {
                var widthCol = new DisplayElement[mapHeight - 2];
                for (var i = 0; i < widthCol.Length; i++)
                {
                    if (random.Next(0, 10) == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.Gray;
                        Console.ForegroundColor = ConsoleColor.Black;
                        widthCol[i] = new DisplayElement { Value = blockChar, Point = new Point(item, i) };
                    }
                    else if (random.Next(0, 50) == 1)
                    {
                        widthCol[i] = new DisplayElement { Value = holeChar, Point = new Point(item, i) };
                    }
                    else if (random.Next(0, 200) == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.Yellow;
                        Console.ForegroundColor = ConsoleColor.Red;
                        widthCol[i] = new DisplayElement { Value = coinChar, Point = new Point(item, i) };
                        totalCoin++;
                    }
                    else if(random.Next(0, 234) == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.Magenta;
                        Console.ForegroundColor = ConsoleColor.Black;
                        monstersPoints.Add(new Point(item, i));
                        widthCol[i] = new DisplayElement { Value = monsterChar, Point = new Point(item, i) };
                    }
                    else
                    {
                        widthCol[i] = new DisplayElement { Value = emptyChar, Point = new Point(item, i) };
                    }
                    OutputDisplayItem(widthCol[i]);
                    SetDefaultColor();
                }
                display[item] = widthCol;
            }
        }

        private static void GameLoop()
        {
            while (run)
            {
                oxygen--;
                if (oxygen <= 0)
                {
                    run = false;
                    GameOver();
                }
                ShowState();
                MoveMonster();
                Thread.Sleep(150);
            }
        }

        private static CharatcerState CheckCharacterState()
        {
            if (characterPoint.X >= display.Length || characterPoint.Y >= display[0].Length || characterPoint.X < 0 || characterPoint.Y < 0)
            {
                return CharatcerState.HitEdge;
            }
            else if (GetElementByPoint(characterPoint).Value == blockChar)
            {
                return CharatcerState.HitBlock;
            }
            else if (GetElementByPoint(characterPoint).Value == holeChar)
            {
                return CharatcerState.HitHole;
            }
            else if (GetElementByPoint(characterPoint).Value == coinChar)
            {
                return CharatcerState.HitCoin;
            }
            else if(GetElementByPoint(characterPoint).Value == monsterChar)
            {
                return CharatcerState.HitMonster;
            }
            return CharatcerState.Empty;
        }

        private static void NextLevel()
        {
            Console.Clear();
            Console.WriteLine("---下一关---");
            Thread.Sleep(1000);
            oxygen += 40;
            if(oxygen > 100)
                oxygen = 100;
            score += 100;
            totalCoin = 0;
            getCoin = 0;
            GenerateMap();
        }

        private static void GameOver()
        {
            Console.Clear();
            Console.WriteLine($"游戏结束 分数: {score}");
            Console.WriteLine("按任意键继续");
            Console.ReadKey();
            Main();
        }

        private static void MoveMonster()
        {
            if(monstersPoints.Count > 0)
            {
                Point oldPoint;
                for(int i = 0; i < monstersPoints.Count; i++)
                {
                    oldPoint = monstersPoints[i];
                MoveMonster:
                    switch (random.Next(0, 5))
                    {
                        case 0:
                            monstersPoints[i] = new Point(monstersPoints[i].X + 1, monstersPoints[i].Y);
                            break;
                        case 1:
                            monstersPoints[i] = new Point(monstersPoints[i].X - 1, monstersPoints[i].Y);
                            break;
                        case 2:
                            monstersPoints[i] = new Point(monstersPoints[i].X, monstersPoints[i].Y + 1);
                            break;
                        case 3:
                            monstersPoints[i] = new Point(monstersPoints[i].X, monstersPoints[i].Y - 1);
                            break;
                        default:
                            break;
                    }
                    if (monstersPoints[i].X >= display.Length || monstersPoints[i].Y >= display[0].Length || monstersPoints[i].X < 0 || monstersPoints[i].Y < 0 || GetElementByPoint(monstersPoints[i]).Value == blockChar || GetElementByPoint(monstersPoints[i]).Value == holeChar || GetElementByPoint(monstersPoints[i]).Value == coinChar || GetElementByPoint(monstersPoints[i]).Value == monsterChar)
                        goto MoveMonster;
                    OutputDisplayItem(new DisplayElement() { Value = emptyChar, Point = oldPoint });
                    Console.BackgroundColor = ConsoleColor.Magenta;
                    Console.ForegroundColor = ConsoleColor.Black;
                    OutputDisplayItem(new DisplayElement() { Value = monsterChar, Point = monstersPoints[i] });
                    SetDefaultColor();
                }
            }
        }

        private static void ShowState()
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"分数: {score}  氧气: {oxygen}   ");
        }

        private static void OutputDisplayItem(DisplayElement displayElement)
        {
            Console.SetCursorPosition(displayElement.Point.X, displayElement.Point.Y + 1);
            Console.Write(displayElement.Value);
        }

        private static DisplayElement GetElementByPoint(Point point)
        {
            return display[point.X][point.Y];
        }

        private static void SetDefaultColor()
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Gray;
        }
    }
}