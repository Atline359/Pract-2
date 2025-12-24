using System;
using System.Collections.Generic;

internal class Program 
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== RPG System со счётчиками и зонами агрессии ===\n");
        
        // Создаём игрока
        var player = new Player("Герой");
        player.CurrentCoordinates = (0, 0);
        
        Console.WriteLine($"Добро пожаловать, {player.Nickname}!");
        Console.WriteLine($"Начальная позиция: ({player.CurrentCoordinates.x}, {player.CurrentCoordinates.y})");
        
        // Создаём врагов с разными координатами
        var enemies = new List<Npc>
        {
            new Bandit("Головорез 'братства'") { CurrentCoordinates = (5, 5) },
            new Wolf("Ручной волк 'братства'") { CurrentCoordinates = (15, 0) },
            new Bull("Яростный бык") { CurrentCoordinates = (30, 30) },
            new ForestBandit("Егерь 'Лесного Братства'") { CurrentCoordinates = (8, 6) },
            new Bandit("Разбойник с большой дороги") { CurrentCoordinates = (25, 10) }
        };

        Console.WriteLine($"\nВсего врагов на карте: {Npc.Count}");
        Console.WriteLine($"Позиция игрока: ({player.CurrentCoordinates.x}, {player.CurrentCoordinates.y})");
        
        // Показываем стартовую статистику
        player.ShowStats();
        player.ShowInventory();
        
        // Исправляем строку с PadRight
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("НАЧАЛО ПРИКЛЮЧЕНИЯ!");
        Console.WriteLine(new string('=', 60));
        
        Random rand = new Random();
        bool playerAlive = true;
        int currentEnemyIndex = 0;

        while (playerAlive && currentEnemyIndex < enemies.Count)
        {
            var enemy = enemies[currentEnemyIndex];
            
            // Исправляем PadRight - используем string
            Console.WriteLine($"\n" + new string('=', 50));
            Console.WriteLine($"Встреча #{currentEnemyIndex + 1}: {enemy}");
            
            // Используем метод расширения GetDistance
            double distance = enemy.GetDistance(player.CurrentCoordinates.x, player.CurrentCoordinates.y);
            
            // Используем статический метод AggressionArea
            int zone = Npc.AggressionArea(enemy, player.CurrentCoordinates.x, player.CurrentCoordinates.y);
            
            string zoneDescription;
            
            // Заменяем switch на if-else для C# 7.3
            if (zone == 0)
                zoneDescription = "Вне зоны агрессии (враг не атакует)";
            else if (zone == 1)
                zoneDescription = "Средняя зона (враг может атаковать с дистанции)";
            else if (zone == 2)
                zoneDescription = "Ближняя зона (враг активно атакует)";
            else
                zoneDescription = "Неизвестная зона";
            
            Console.WriteLine($"Дистанция до врага: {distance:F1}м");
            Console.WriteLine($"Зона агрессии: {zone} - {zoneDescription}");
            
            // Если враг вне зоны агрессии, пропускаем
            if (zone == 0)
            {
                Console.WriteLine($"{enemy.Name} слишком далеко и игнорирует вас");
                currentEnemyIndex++;
                continue;
            }
            
            // Рекомендация по оружию
            Console.WriteLine("\nРекомендация по оружию:");
            if (distance > 10)
            {
                Console.WriteLine("- Враг далеко, лучше использовать ЛУК");
                Console.WriteLine("- Или переместитесь ближе для атаки мечом");
            }
            else if (distance <= 3)
            {
                Console.WriteLine("- Враг очень близко, лучше использовать МЕЧ");
                Console.WriteLine("- Лук будет неэффективен на такой дистанции");
            }
            else
            {
                Console.WriteLine("- Средняя дистанция, можно использовать любое оружие");
                Console.WriteLine("- ПОСОХ хорош для магических атак");
            }
            
            // Меню действий
            bool combatContinues = true;
            int round = 1;
            
            while (combatContinues && player.HealthPoints > 0 && enemy.HealthPoints > 0)
            {
                Console.WriteLine($"\n--- Раунд {round} ---");
                player.ShowStats();
                
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Атаковать текущим оружием");
                Console.WriteLine("2. Сменить оружие");
                Console.WriteLine("3. Использовать предмет из инвентаря");
                Console.WriteLine("4. Использовать специальное умение (только для магии)");
                Console.WriteLine("5. Проверить характеристики оружия");
                Console.WriteLine("6. Отступить (пропустить врага)");
                Console.Write("Ваш выбор: ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1": // Атака
                        bool enemyKilled = player.Fight(enemy);
                        
                        if (enemyKilled)
                        {
                            Console.WriteLine($"\n{enemy.Name} побеждён!");
                            combatContinues = false;
                            currentEnemyIndex++;
                        }
                        else if (enemy.HealthPoints > 0)
                        {
                            // Враг контратакует
                            double enemyDamage = rand.Next(8, 18);
                            Console.WriteLine($"\n{enemy.Name} контратакует!");
                            player.ReceiveDamage(enemyDamage);
                            
                            if (player.HealthPoints <= 0)
                            {
                                playerAlive = false;
                                combatContinues = false;
                                Console.WriteLine($"\n{player.Nickname} погиб в бою с {enemy.Name}!");
                            }
                        }
                        break;
                        
                    case "2": // Смена оружия
                        Console.WriteLine("\nВыберите тип оружия:");
                        Console.WriteLine("1. Меч (ближний бой)");
                        Console.WriteLine("2. Лук (дальний бой)");
                        Console.WriteLine("3. Посох (магический)");
                        Console.Write("Ваш выбор: ");
                        
                        if (int.TryParse(Console.ReadLine(), out int weaponChoice))
                        {
                            WeaponType type;
                            
                            // Заменяем switch на if-else
                            if (weaponChoice == 1)
                                type = WeaponType.Melee;
                            else if (weaponChoice == 2)
                                type = WeaponType.Ranged;
                            else if (weaponChoice == 3)
                                type = WeaponType.Magic;
                            else
                                type = WeaponType.Melee;
                            
                            player.EquipWeaponByType(type);
                        }
                        break;
                        
                    case "3": // Использование предмета
                        player.ShowInventory();
                        if (player.Inventory.Count > 0)
                        {
                            Console.Write("\nВведите номер предмета для использования: ");
                            if (int.TryParse(Console.ReadLine(), out int itemIndex))
                            {
                                player.UseItem(itemIndex);
                            }
                        }
                        break;
                        
                    case "4": // Специальное умение
                        player.UseSpecialAbility(enemy);
                        break;
                        
                    case "5": // Характеристики оружия
                        player.ShowWeaponStats();
                        break;
                        
                    case "6": // Отступление
                        Console.WriteLine($"{player.Nickname} отступает от {enemy.Name}!");
                        combatContinues = false;
                        currentEnemyIndex++;
                        break;
                        
                    default:
                        Console.WriteLine("Неверный выбор, пропускаю ход");
                        break;
                }
                
                round++;
                
                if (combatContinues && player.HealthPoints > 0 && enemy.HealthPoints > 0)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения боя...");
                    Console.ReadKey();
                }
            }
            
            // Если игрок умер, выходим из цикла
            if (!playerAlive) break;
        }
        
        // ФИНАЛЬНЫЕ РЕЗУЛЬТАТЫ
        Console.WriteLine($"\n" + new string('=', 60));
        Console.WriteLine("ИГРА ОКОНЧЕНА");
        Console.WriteLine(new string('=', 60));
        
        Console.WriteLine("\n" + new string('*', 40));
        Console.WriteLine("ФИНАЛЬНАЯ СТАТИСТИКА:");
        Console.WriteLine(new string('*', 40));
        
        player.ShowStats();
        
        Console.WriteLine($"\nОбщие результаты:");
        Console.WriteLine($"Всего врагов на карте: {Npc.Count}");
        Console.WriteLine($"Врагов встречено: {currentEnemyIndex}");
        Console.WriteLine($"Врагов побеждено: {player.EnemiesKilled}");
        
        if (currentEnemyIndex > 0)
        {
            double percent = (player.EnemiesKilled * 100.0 / currentEnemyIndex);
            Console.WriteLine($"Процент побеждённых: {percent:F1}%");
        }
        else
        {
            Console.WriteLine($"Процент побеждённых: 0%");
        }
        
        if (player.EnemiesKilled > 0)
        {
            double avgDamagePerKill = player.TotalDamageDealt / player.EnemiesKilled;
            double hits = player.EnemiesKilled + (currentEnemyIndex - player.EnemiesKilled);
            double avgDamagePerHit = player.TotalDamageDealt / hits;
            
            Console.WriteLine($"\nАнализ эффективности:");
            Console.WriteLine($"Средний урон за убийство: {avgDamagePerKill:F1}");
            Console.WriteLine($"Средний урон за атаку: {avgDamagePerHit:F1}");
            
            // Оценка эффективности
            if (avgDamagePerKill > 50)
                Console.WriteLine("Эффективность: ОТЛИЧНО! Вы мастер боя!");
            else if (avgDamagePerKill > 30)
                Console.WriteLine("Эффективность: ХОРОШО! Вы опытный воин!");
            else if (avgDamagePerKill > 15)
                Console.WriteLine("Эффективность: НОРМАЛЬНО! Вы справляетесь!");
            else
                Console.WriteLine("Эффективность: НУЖНО ТРЕНИРОВАТЬСЯ!");
        }
        
        if (playerAlive)
            Console.WriteLine($"\nРезультат: ПОБЕДА! Вы выжили!");
        else
            Console.WriteLine($"\nРезультат: ПОРАЖЕНИЕ! Вы пали в бою.");
        
        // Демонстрация метода расширения
        Console.WriteLine($"\n" + new string('=', 50));
        Console.WriteLine(new string('=', 50));
        
        if (enemies.Count > 0 && currentEnemyIndex < enemies.Count)
        {
            var testEnemy = enemies[0];
            double testDistance = testEnemy.GetDistance(10, 10);
            Console.WriteLine($"Дистанция от (10,10) до {testEnemy.Name}: {testDistance:F1}м");
        }
        
        // Демонстрация агрессивных зон
        Console.WriteLine($"\nДемонстрация зон агрессии:");
        Console.WriteLine("Зона 0: >40м - враг игнорирует вас");
        Console.WriteLine("Зона 1: 10-40м - враг атакует с дистанции");
        Console.WriteLine("Зона 2: 0-10м - враг активно атакует");
        
        Console.WriteLine("\nСпасибо за игру!");
    }
}