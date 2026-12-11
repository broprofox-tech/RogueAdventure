using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RogueAdventure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int necromancerHealth = 60;
            int warriorHealth = 80;
            int gold = 0;

            int mapWidth = 10;
            int mapHeight = 8;

            int positionX = 0;
            int positionY = 0;

            int goblinDamage = 10;
            int goldReward = 10;
            int healingCost = 5;
            int healingAmount = 10;

            bool gameOver = false;
            Random random = new Random();

            Console.WriteLine("=== ROGUE ADVENTURE ===");
            Console.WriteLine("Цель: довести караван до безопасного места.");
            Console.WriteLine("Управление: Q W E / A S D");
            Console.WriteLine("Для выхода введите EXIT.");
            Console.WriteLine("Нажмите Enter, чтобы начать.");
            Console.ReadLine();

            while (!gameOver)
            {
                Console.Clear();
                Console.WriteLine("=== ROGUE ADVENTURE ===");

                for (int y = 0; y < mapHeight; y++)
                {
                    for (int x = 0; x < mapWidth; x++)
                    {
                        if (x == positionX && y == positionY)
                            Console.Write(" K ");
                        else if (x == mapWidth - 1 && y == mapHeight - 1)
                            Console.Write(" X ");
                        else
                            Console.Write(" . ");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine();
                Console.WriteLine($"Некромант: {necromancerHealth}/60 HP");
                Console.WriteLine($"Воин: {warriorHealth}/80 HP");
                Console.WriteLine($"Золото: {gold}");

                Console.Write("\nВведите направление (QWEASD): ");
                string command = (Console.ReadLine() ?? "").Trim().ToLower();

                if (command == "exit")
                    break;

                int moveX = 0;
                int moveY = 0;

                switch (command)
                {
                    case "q": moveX = -1; moveY = 0; break;
                    case "w": moveX = 0; moveY = -1; break;
                    case "e": moveX = 1; moveY = -1; break;
                    case "a": moveX = -1; moveY = 1; break;
                    case "s": moveX = 0; moveY = 1; break;
                    case "d": moveX = 1; moveY = 0; break;
                    default:
                        Console.WriteLine("Неизвестная команда!");
                        Console.ReadKey();
                        continue;
                }

                int newX = positionX + moveX;
                int newY = positionY + moveY;

                if (newX < 0 || newX >= mapWidth ||
                    newY < 0 || newY >= mapHeight)
                {
                    Console.WriteLine("Вы не можете выйти за пределы карты!");
                    Console.ReadKey();
                    continue;
                }

                positionX = newX;
                positionY = newY;

                if (random.Next(100) < 35)
                {
                    int eventType = random.Next(3);

                    if (eventType == 0)
                    {
                        Console.WriteLine("Гоблины напали на караван!");

                        if (random.Next(2) == 0)
                            necromancerHealth -= goblinDamage;
                        else
                            warriorHealth -= goblinDamage;

                        necromancerHealth = Math.Max(0, necromancerHealth);
                        warriorHealth = Math.Max(0, warriorHealth);
                    }
                    else if (eventType == 1)
                    {
                        Console.WriteLine("Вы нашли золото!");
                        gold += goldReward;
                    }
                    else
                    {
                        Console.WriteLine("Вы встретили торговца.");

                        if (gold >= healingCost)
                        {
                            gold -= healingCost;
                            necromancerHealth = Math.Min(60, necromancerHealth + healingAmount);
                            Console.WriteLine("Некромант восстановил здоровье.");
                        }
                        else
                        {
                            Console.WriteLine("Недостаточно золота для лечения.");
                        }
                    }
                }

                if (necromancerHealth == 0 && warriorHealth == 0)
                {
                    Console.WriteLine("Весь караван погиб! Игра окончена.");
                    gameOver = true;
                }
                else if (positionX == mapWidth - 1 &&
                         positionY == mapHeight - 1)
                {
                    Console.WriteLine("Караван добрался до безопасного места!");
                    Console.WriteLine("ПОБЕДА!");
                    gameOver = true;
                }

                if (!gameOver)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения.");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("\nСпасибо за игру!");
        }
    }
}
