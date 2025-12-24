public interface IMele
{
    double DoMeleDmg(double x, double y);
}

public interface IRange
{
    double DoRangeDmg(double x, double y);
}

public interface IWeapon
{
    double DoDamage(double x, double y);
    string Name { get; set; }
    int DamageBonus { get; set; }
    double Range { get; set; }
    WeaponType Type { get; }
    bool CanAttackAtDistance(double distance);
}

public enum WeaponType
{
    Melee,      // Ближний бой
    Ranged,     // Дальний бой
    Magic       // Магическое
}

public interface IConsumable
{
    void Use(Player player);
    string Name { get; }
    string Description { get; }
}

public interface IMagicWeapon : IWeapon
{
    int ManaCost { get; set; }
    bool HasEnoughMana(int currentMana);
    void CastSpell(Player player, Npc target);
}