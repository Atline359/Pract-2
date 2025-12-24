using System;
using System.Linq;

public class Player
{
    private readonly Inventory _inventory = new Inventory(20);
    private int _damageBonusPercent = 0;
    private int _damageBonusTurns = 0;
    private double _experience = 0;
    private int _mana = 50;
    private double ExperienceToNextLevel => 100 * Level;
    
    // Счётчики для задания №1
    private int _enemiesKilled = 0;
    private double _totalDamageDealt = 0;

    public string Nickname { get; private set; }
    public double HealthPoints { get; private set; } = 100.0;
    public int Level { get; private set; } = 1;
    public IWeapon Weapon { get; private set; }
    public Inventory Inventory => _inventory;
    public int Mana 
    { 
        get => _mana;
        private set => _mana = Math.Max(0, value);
    }
    
    // Публичные свойства для доступа к счётчикам
    public int EnemiesKilled => _enemiesKilled;
    public double TotalDamageDealt => _totalDamageDealt;
    
    // Координаты игрока для расчёта дистанции
    public (double x, double y) CurrentCoordinates { get; set; } = (0, 0);

    public Player(string nickname)
    {
        Nickname = nickname;
        AddStartingItems();
    }

    private void AddStartingItems()
    {
        var sword = new Sword();
        var bow = new Bow();
        var staff = new Staff();
        var healthPotion = new HealthPotion();
        
        _inventory.AddNewItem(sword);
        _inventory.AddNewItem(bow);
        _inventory.AddNewItem(staff);
        _inventory.AddNewItem(healthPotion);
        
        EquipWeapon(sword);
    }

    public void EquipWeapon(IWeapon weapon)
    {
        Weapon = weapon;
        Console.WriteLine($"\n{Nickname} экипировал {weapon.Name} ({weapon.Type})");
        
        if (weapon is Bow)
        {
            Console.WriteLine($"Дистанция атаки: 2-{weapon.Range} метров");
        }
        else
        {
            Console.WriteLine($"Дистанция атаки: до {weapon.Range} метров");
        }
    }

    public double DoDmg(Npc target)
    {
        if (Weapon == null) 
        {
            Console.WriteLine($"{Nickname} не имеет оружия!");
            return 5.0;
        }
        
        // Используем метод расширения GetDistance из задания №2
        double distance = target.GetDistance(CurrentCoordinates.x, CurrentCoordinates.y);
        
        // Определяем зону агрессии
        int aggressionZone = Npc.AggressionArea(target, CurrentCoordinates.x, CurrentCoordinates.y);
        string zoneName;
        
        // Заменяем pattern matching на if-else для C# 7.3
        if (aggressionZone == 0)
            zoneName = "Вне зоны агрессии";
        else if (aggressionZone == 1)
            zoneName = "Средняя зона";
        else if (aggressionZone == 2)
            zoneName = "Ближняя зона";
        else
            zoneName = "Неизвестная зона";
            
        Console.WriteLine($"Дистанция: {distance:F1}м, Зона: {aggressionZone} ({zoneName})");
        
        if (!Weapon.CanAttackAtDistance(distance))
        {
            if (Weapon is Bow && distance < 2)
            {
                Console.WriteLine($"Цель слишком близко для лука! Минимальная дистанция: 2м");
            }
            else if (distance > Weapon.Range)
            {
                Console.WriteLine($"Цель слишком далеко! Максимальная дистанция: {Weapon.Range}м");
            }
            return 0;
        }
        
        double baseDamage = 0;
        
        if (Weapon is IMagicWeapon magicWeapon)
        {
            if (!magicWeapon.HasEnoughMana(_mana))
            {
                Console.WriteLine($"Недостаточно маны! Требуется: {magicWeapon.ManaCost}");
                return 0;
            }
            _mana -= magicWeapon.ManaCost;
            Console.WriteLine($"Использовано маны: {magicWeapon.ManaCost}, Осталось: {_mana}");
            
            baseDamage = Weapon.DoDamage(distance, 0);
        }
        else
        {
            baseDamage = Weapon.DoDamage(distance, 0);
        }
        
        // Применяем бонус урона от зелья силы
        if (_damageBonusPercent > 0)
        {
            double bonusMultiplier = 1 + _damageBonusPercent / 100.0;
            baseDamage *= bonusMultiplier;
            _damageBonusTurns--;
            
            if (_damageBonusTurns <= 0)
            {
                Console.WriteLine($"Эффект зелья силы закончился!");
                _damageBonusPercent = 0;
            }
            else
            {
                Console.WriteLine($"Действует бафф: +{_damageBonusPercent}% урона (осталось {_damageBonusTurns} ходов)");
            }
        }
        
        // Бонус за уровень
        double levelMultiplier = 1 + (Level - 1) * 0.1;
        baseDamage *= levelMultiplier;
        
        // Учёт урона для задания №1
        _totalDamageDealt += baseDamage;
        
        string weaponTypeInfo;
        
        // Заменяем switch expression на if-else для C# 7.3 (это была строка 156)
        if (Weapon.Type == WeaponType.Melee)
            weaponTypeInfo = "ближнего боя";
        else if (Weapon.Type == WeaponType.Ranged)
            weaponTypeInfo = "дальнего боя";
        else if (Weapon.Type == WeaponType.Magic)
            weaponTypeInfo = "магической атаки";
        else
            weaponTypeInfo = "неизвестного типа";
        
        Console.WriteLine($"{Nickname} атакует {Weapon.Name} ({weaponTypeInfo}, Урон: {baseDamage:F1})");
        return Math.Round(baseDamage, 1);
    }

    public bool Fight(Npc enemy)
    {
        double damage = DoDmg(enemy);
        
        if (damage <= 0)
            return false;
            
        if (!enemy.TakeDamage(damage))
        {
            try
            {
                // Враг убит
                _enemiesKilled++; // Увеличиваем счётчик убийств
                
                double expGained = enemy.GetExp();
                Console.WriteLine($"\n{Nickname} победил {enemy.Name}!");
                Console.WriteLine($"Убито врагов: {_enemiesKilled}");
                Console.WriteLine($"Получено опыта: {expGained}");
                Console.WriteLine($"Всего нанесено урона: {_totalDamageDealt:F1}");
                
                object loot = enemy.Loot();
                if (loot != null)
                {
                    ProcessLoot(loot);
                }
                
                GainExperience(expGained);
                
                while (_experience >= ExperienceToNextLevel)
                {
                    LevelUp();
                }
                
                double healthRestored = 15 + (Level * 2);
                HealthPoints += healthRestored;
                Console.WriteLine($"{Nickname} восстановил {healthRestored:F1} здоровья");
                
                int manaRestored = 5 + Level;
                RegenerateMana(manaRestored);
                
                return true;
            }
            catch (MethodAccessException ex)
            {
                Console.WriteLine($"Ошибка при получении добычи: {ex.Message}");
                return false;
            }
        }
        else
        {
            Console.WriteLine($"{enemy.Name} выжил! Осталось здоровья: {enemy.HealthPoints:F1}");
            return false;
        }
    }

    public void UseSpecialAbility(Npc target)
    {
        if (Weapon is IMagicWeapon magicWeapon)
        {
            magicWeapon.CastSpell(this, target);
        }
        else
        {
            Console.WriteLine($"{Weapon?.Name ?? "Текущее оружие"} не поддерживает специальные умения");
        }
    }

    public void ShowStats()
    {
        Console.WriteLine($"\n=== СТАТИСТИКА {Nickname} ===");
        Console.WriteLine($"Уровень: {Level}");
        Console.WriteLine($"Здоровье: {HealthPoints:F1}/{(100 + (Level * 20)):F1}");
        Console.WriteLine($"Мана: {_mana}/{(50 + (Level * 10))}");
        Console.WriteLine($"Опыт: {_experience:F1}/{ExperienceToNextLevel:F1}");
        Console.WriteLine($"Убито врагов: {_enemiesKilled}");
        Console.WriteLine($"Всего нанесено урона: {_totalDamageDealt:F1}");
        Console.WriteLine($"Позиция: ({CurrentCoordinates.x}, {CurrentCoordinates.y})");
        Console.WriteLine($"Оружие: {Weapon?.Name ?? "Нет"} ({Weapon?.Type.ToString() ?? "Нет"})");
        
        if (_damageBonusPercent > 0)
        {
            Console.WriteLine($"Активный бафф: +{_damageBonusPercent}% урона ({_damageBonusTurns} ходов)");
        }
    }

    private void GainExperience(double exp)
    {
        _experience += exp;
    }

    private void LevelUp()
    {
        _experience -= ExperienceToNextLevel;
        Level++;
        
        double oldHealth = HealthPoints;
        HealthPoints += 25;
        HealthPoints *= 1.1;
        
        int oldMaxMana = 50 + ((Level - 1) * 10);
        int newMaxMana = 50 + (Level * 10);
        _mana = (int)(_mana * ((double)newMaxMana / oldMaxMana));
        
        Console.WriteLine($"\n{Nickname} достиг {Level} уровня!");
        Console.WriteLine($"Здоровье увеличено: {oldHealth:F1} → {HealthPoints:F1}");
        Console.WriteLine($"Максимальная мана: {oldMaxMana} → {newMaxMana}");
    }

    private void ProcessLoot(object loot)
    {
        if (loot is int gold)
        {
            Console.WriteLine($"Получено золота: {gold}");
        }
        else if (loot is string itemDescription)
        {
            Console.WriteLine($"Найден предмет: {itemDescription}");
            
            if (itemDescription.Contains("Лук охотника"))
            {
                var bow = new Bow();
                if (_inventory.AddNewItem(bow))
                {
                    Console.WriteLine($"Добавлен в инвентарь: {bow.Name}");
                }
                else
                {
                    Console.WriteLine($"Не удалось добавить в инвентарь: {bow.Name}");
                }
            }
            else if (itemDescription.Contains("зелья"))
            {
                var potion = new HealthPotion();
                if (_inventory.AddNewItem(potion))
                {
                    Console.WriteLine($"Добавлено в инвентарь: {potion.Name}");
                }
                else
                {
                    Console.WriteLine($"Не удалось добавить в инвентарь: {potion.Name}");
                }
            }
        }
        else if (loot is Meat[] meatArray)
        {
            foreach (var meat in meatArray)
            {
                var meatItem = new FoodItem(meat.FoodValue, meat.Name);
                if (_inventory.AddNewItem(meatItem))
                {
                    Console.WriteLine($"Добавлено в инвентарь: {meatItem.Name}");
                }
                else
                {
                    Console.WriteLine($"Не удалось добавить в инвентарь: {meatItem.Name}");
                }
            }
        }
    }

    public void ReceiveDamage(double damage)
    {
        HealthPoints -= damage;
        if (HealthPoints < 0) HealthPoints = 0;
        Console.WriteLine($"{Nickname} получает {damage:F1} урона. Осталось здоровья: {HealthPoints:F1}");
    }

    public void ReceiveHealing(int amount)
    {
        double oldHealth = HealthPoints;
        HealthPoints += amount;
        double maxHealth = 100 + (Level * 20);
        if (HealthPoints > maxHealth) 
            HealthPoints = maxHealth;
        
        double actualHeal = HealthPoints - oldHealth;
        Console.WriteLine($"{Nickname} восстановил {actualHeal:F1} здоровья. Текущее: {HealthPoints:F1}/{maxHealth:F1}");
    }

    public void RegenerateMana(int amount)
    {
        double oldMana = _mana;
        _mana += amount;
        int maxMana = 50 + (Level * 10);
        if (_mana > maxMana) _mana = maxMana;
        
        double actualRegen = _mana - oldMana;
        if (actualRegen > 0)
        {
            Console.WriteLine($"{Nickname} восстановил {actualRegen:F1} маны. Текущая: {_mana}/{maxMana}");
        }
    }

    public void AddDamageBonus(int percent, int turns)
    {
        _damageBonusPercent = percent;
        _damageBonusTurns = turns;
        Console.WriteLine($"{Nickname} получил +{percent}% к урону на {turns} хода!");
    }

    public void UseItem(int position)
    {
        if (position >= 0 && position < _inventory.Count)
        {
            var item = _inventory[position];
            
            if (item is IConsumable consumable)
            {
                consumable.Use(this);
                _inventory.RemoveItemFromPos(position);
                Console.WriteLine($"Использован: {consumable.Name}");
            }
            else if (item is IWeapon weapon)
            {
                EquipWeapon(weapon);
            }
            else
            {
                Console.WriteLine($"{item} нельзя использовать");
            }
        }
        else
        {
            Console.WriteLine($"Неправильный номер предмета: {position}");
        }
    }

    public void ShowInventory()
    {
        Console.WriteLine($"\n=== ИНВЕНТАРЬ {Nickname} ===");
        Console.WriteLine($"Экипировано: {Weapon?.Name ?? "Нет оружия"} ({Weapon?.Type.ToString() ?? "Нет"})");
        Console.WriteLine($"Свободно мест: {20 - _inventory.Count}/20");
        Console.WriteLine($"Общий вес: {_inventory.TotalWeight():F1}кг");
        Console.WriteLine($"Мана: {_mana}/{(50 + (Level * 10))}");
        
        if (_inventory.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст");
        }
        else
        {
            Console.WriteLine("\nПредметы:");
            for (int i = 0; i < _inventory.Count; i++)
            {
                var item = _inventory[i];
                string equipped = (item == Weapon) ? "[Экипировано] " : "";
                string typeInfo = "";
                
                if (item is IWeapon weapon)
                {
                    typeInfo = $" [{weapon.Type}]";
                }
                else if (item is IConsumable)
                {
                    typeInfo = " [Расходник]";
                }
                
                Console.WriteLine($"{i}. {equipped}{item}{typeInfo}");
            }
        }
        
        if (_damageBonusPercent > 0)
        {
            Console.WriteLine($"\n⚡ Активный бафф: +{_damageBonusPercent}% урона (осталось {_damageBonusTurns} ходов)");
        }
    }

    public void ShowWeaponStats()
    {
        if (Weapon == null)
        {
            Console.WriteLine($"{Nickname} не имеет экипированного оружия");
            return;
        }
        
        Console.WriteLine($"\n=== ХАРАКТЕРИСТИКИ ОРУЖИЯ ===");
        Console.WriteLine($"Название: {Weapon.Name}");
        Console.WriteLine($"Тип: {Weapon.Type}");
        Console.WriteLine($"Бонус урона: +{Weapon.DamageBonus}");
        Console.WriteLine($"Дистанция: {Weapon.Range}м");
        
        if (Weapon is IMagicWeapon magicWeapon)
        {
            Console.WriteLine($"Стоимость маны: {magicWeapon.ManaCost}");
        }
        
        // Показываем рекомендации по использованию
        Console.WriteLine($"\nРекомендации:");
        
        // Заменяем switch на if-else для C# 7.3
        if (Weapon.Type == WeaponType.Melee)
        {
            Console.WriteLine($"- Используйте в ближнем бою (до {Weapon.Range}м)");
            Console.WriteLine($"- Высокий урон на короткой дистанции");
            Console.WriteLine($"- Не эффективно против летающих или дальних врагов");
        }
        else if (Weapon.Type == WeaponType.Ranged)
        {
            Console.WriteLine($"- Эффективная дистанция: 2-{Weapon.Range}м");
            Console.WriteLine($"- Можно атаковать с безопасного расстояния");
            Console.WriteLine($"- Штраф на очень близкой дистанции");
        }
        else if (Weapon.Type == WeaponType.Magic)
        {
            Console.WriteLine($"- Дистанция: до {Weapon.Range}м");
            Console.WriteLine($"- Требует ману для атаки");
            Console.WriteLine($"- Урон снижается на больших дистанциях");
        }
    }

    public bool EquipWeaponByType(WeaponType type)
    {
        var weapon = _inventory.GetAllItems().FirstOrDefault(i => 
            i is IWeapon w && w.Type == type) as IWeapon;
        
        if (weapon != null)
        {
            EquipWeapon(weapon);
            return true;
        }
        
        Console.WriteLine($"В инвентаре нет оружия типа: {type}");
        return false;
    }

    public void ChangePosition(double x, double y)
    {
        CurrentCoordinates = (x, y);
        Console.WriteLine($"{Nickname} переместился на позицию: ({x}, {y})");
    }

    public override string ToString()
    {
        string weaponInfo = Weapon != null ? 
            $", Оружие: {Weapon.Name} ({Weapon.Type})" : 
            ", Без оружия";
            
        string manaInfo = (Weapon is IMagicWeapon) ? 
            $", Мана: {_mana}" : 
            "";
            
        return $"{Nickname} (Ур. {Level}, HP: {HealthPoints:F1}, Убито: {_enemiesKilled}, Урон: {_totalDamageDealt:F1}{weaponInfo}{manaInfo})";
    }
}