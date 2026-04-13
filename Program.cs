using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGmini
{
    internal class Program
    {
        static char[,] map =
        {
            {'#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#'},
            {'#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
            {'#',' ','#',' ','#',' ',' ',' ','#',' ',' ',' ',' ',' ',' ','#'},
            {'#',' ',' ',' ','#',' ',' ',' ','#','#','#',' ',' ',' ',' ','#'},
            {'#',' ','#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
            {'#',' ','#',' ',' ',' ',' ','#',' ',' ',' ','#',' ','#','#','#'},
            {'#',' ',' ',' ',' ',' ',' ','#',' ',' ',' ','#',' ',' ',' ','#'},
            {'#',' ',' ',' ',' ',' ',' ','#','#','#',' ',' ',' ',' ',' ','#'},
            {'#',' ',' ',' ',' ',' ',' ',' ',' ','#',' ',' ',' ','#','#','#'},
            {'#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#','#',' ',' ','#'},
            {'#',' ',' ',' ',' ',' ',' ',' ',' ','#',' ',' ',' ',' ',' ','#'},
            {'#',' ',' ','#','#',' ',' ',' ','#','#','#',' ',' ',' ',' ','#'},
            {'#',' ',' ','#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
            {'#',' ',' ','#',' ','#',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
            {'#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#'},
        };

        static Knight player = new Knight();
        static List<Enemy> enemies = new List<Enemy>();

        static void Main()
        {
            enemies.Add(new Enemy(30, 6, 1));
            enemies.Add(new Enemy(30, 6, 3));
            enemies.Add(new Enemy(30, 4, 7));
            enemies.Add(new Enemy(30, 8, 6));
            enemies.Add(new Enemy(30, 11, 4));

            while (true)
            {
                Console.Clear();
                DrawMap();

                Console.WriteLine($"HP: {player.Health}");

                if (player.Health <= 0)
                {
                    Console.WriteLine("You died!");
                    break;
                }

                if (enemies.Count == 0)
                {
                    Console.WriteLine("You win!");
                    break;
                }

                var key = Console.ReadKey(true).Key;
                MovePlayer(key);
            }
        }

        static void DrawMap()
        {
            for (int x = 0; x < map.GetLength(0); x++)
            {
                for (int y = 0; y < map.GetLength(1); y++)
                {
                    bool drawn = false;

                    // player
                    if (player.X == x && player.Y == y)
                    {
                        Console.Write("P");
                        continue;
                    }

                    // enemies
                    foreach (var e in enemies)
                    {
                        if (e.X == x && e.Y == y)
                        {
                            Console.Write("E");
                            drawn = true;
                            break;
                        }
                    }

                    if (!drawn)
                        Console.Write(map[x, y]);
                }
                Console.WriteLine();
            }
        }

        static void MovePlayer(ConsoleKey key)
        {
            int newX = player.X;
            int newY = player.Y;

            if (key == ConsoleKey.W) newX--;
            if (key == ConsoleKey.S) newX++;
            if (key == ConsoleKey.A) newY--;
            if (key == ConsoleKey.D) newY++;

            // wall
            if (map[newX, newY] == '#')
                return;

            // enemy check
            Enemy enemy = enemies.Find(e => e.X == newX && e.Y == newY);

            if (enemy != null)
            {
                Fight(enemy);

                if (enemy.Health <= 0)
                    enemies.Remove(enemy);

                return;
            }

            // move
            player.X = newX;
            player.Y = newY;
        }

        static void Fight(Enemy enemy)
        {
            Console.Clear();
            Console.WriteLine("Battle started!\n");
            Console.ReadKey(true);

            while (enemy.Health > 0 && player.Health > 0)
            {
                enemy.Health -= player.Damage;
                Console.WriteLine($"You hit enemy: -{player.Damage}");

                if (enemy.Health <= 0)
                    break;

                player.Health -= enemy.Damage;
                Console.WriteLine($"Enemy hits you: -{enemy.Damage}");

                Console.ReadKey(true);
            }

            Console.WriteLine("\nBattle ended!");
            Console.ReadKey(true);
        }
    }

    class Character
    {
        public int Health;
        public int Damage;
        public int X;
        public int Y;
    }

    class Knight : Character
    {
        public Knight()
        {
            Health = 100;
            Damage = 15;
            X = 1;
            Y = 1;
        }
    }

    class Enemy : Character
    {
        public Enemy(int hp, int x, int y)
        {
            Health = hp;
            Damage = 5;
            X = x;
            Y = y;
        }
    }

}