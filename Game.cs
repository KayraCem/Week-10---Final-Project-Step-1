using System;
using System.Collections.Generic;
using System.Text;

namespace LanternTale
{
    // Oyun dongusu: girdi, tur, cizim.
    public class Game
    {
        private static readonly string[] Level =
        {
            "##############################",
            "#@.....#..........#.........o#",
            "#......#..o.......#..........#",
            "#..o...#.....S....#....###...#",
            "#......####...........#S.....#",
            "#.............o.......#......#",
            "#####.....#######.....#..o...#",
            "#.........#.....#............#",
            "#..S......#..o..#.....####...#",
            "#.....o...#.....#........#...#",
            "#.........###.###...S....#...#",
            "#.o..................o...#..X#",
            "##############################"
        };

        private readonly Map map;
        private readonly LanternBearer bearer;
        private readonly List<Entity> entities = new List<Entity>();
        private int turn;
        private string message;
        private bool won;
        private bool quit;

        public Game()
        {
            map = new Map(Level);

            // veri sinifindan nesne olusturma
            LanternStats stats = new LanternStats("Eski Fener", 100, 2, 7);
            bearer = new LanternBearer(stats, map.PlayerStart, 80);

            foreach (Position p in map.ShadowStarts) entities.Add(new Shadow(p, 20, 6, 2));
            foreach (Position p in map.FlaskStarts) entities.Add(new OilFlask(p, 25));

            turn = 0;
            message = "Fenerin sönmeden çıkışa (X) ulaş!";
        }

        public void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;
            Console.Clear();

            while (bearer.IsLit && !won && !quit)
            {
                Draw();
                HandleInput(Console.ReadKey(true).Key);
            }

            Draw();
            Console.WriteLine();
            if (won) Console.WriteLine("KAZANDIN! " + bearer.Steps + " adımda, " + bearer.Oil + " yağ ile çıkışa ulaştın.");
            else if (quit) Console.WriteLine("Oyundan çıktın.");
            else Console.WriteLine("Fener söndü... Karanlıkta kaldın. (" + bearer.Steps + " adım)");
            Console.CursorVisible = true;
            Console.WriteLine("Kapatmak için bir tuşa bas.");
            Console.ReadKey(true);
        }

        private void HandleInput(ConsoleKey key)
        {
            int dx = 0, dy = 0;
            switch (key)
            {
                case ConsoleKey.W: case ConsoleKey.UpArrow: dy = -1; break;
                case ConsoleKey.S: case ConsoleKey.DownArrow: dy = 1; break;
                case ConsoleKey.A: case ConsoleKey.LeftArrow: dx = -1; break;
                case ConsoleKey.D: case ConsoleKey.RightArrow: dx = 1; break;
                case ConsoleKey.Spacebar: break; // bekle (yine yag yakar)
                case ConsoleKey.Q: case ConsoleKey.Escape: quit = true; return;
                default: return;
            }

            Position next = bearer.Position.Offset(dx, dy);
            if (!map.IsWalkable(next))
            {
                message = "Duvar!";
                return;
            }

            turn++;
            message = "";
            bearer.MoveTo(next);
            CheckTouches();

            foreach (Entity e in entities)
            {
                if (e.IsActive) e.TakeTurn(map, bearer, turn);
            }
            CheckTouches();

            if (bearer.IsLit && bearer.Position.SameAs(map.Exit)) won = true;
        }

        private void CheckTouches()
        {
            foreach (Entity e in entities)
            {
                if (e.IsActive && e.Position.SameAs(bearer.Position))
                {
                    message = e.Touch(bearer); // polimorfizm: her nesne kendi isini yapar
                }
            }
        }

        private void Draw()
        {
            Console.SetCursorPosition(0, 0);
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=== LanternTale ===   WASD / oklar: hareket, Boşluk: bekle, Q: çık");
            sb.AppendLine();

            int radius = bearer.LightRadius;
            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    Position p = new Position(x, y);
                    bool visible = p.DistanceTo(bearer.Position) <= radius;
                    sb.Append(CharAt(p, visible));
                }
                sb.AppendLine();
            }

            sb.AppendLine();
            sb.AppendLine(bearer.Stats.Name + "  Yağ: " + OilBar() + " " + bearer.Oil.ToString().PadLeft(3) + "/" + bearer.Stats.MaxOil
                + "   Işık: " + radius + "   Adım: " + bearer.Steps + "      ");
            sb.AppendLine((message ?? "").PadRight(60));
            Console.Write(sb.ToString());
        }

        private char CharAt(Position p, bool visible)
        {
            if (p.SameAs(bearer.Position)) return '@';
            if (p.SameAs(map.Exit)) return 'X'; // cikis hep gorunur
            if (!visible) return ' ';

            foreach (Entity e in entities)
            {
                if (e.IsActive && e.Position.SameAs(p)) return e.Symbol;
            }
            return map.TileAt(p);
        }

        private string OilBar()
        {
            const int size = 20;
            int filled = (int)Math.Round((double)bearer.Oil / bearer.Stats.MaxOil * size);
            return "[" + new string('#', filled) + new string('.', size - filled) + "]";
        }
    }
}
