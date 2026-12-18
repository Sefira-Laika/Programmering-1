namespace RouguelikeInventorySystem;

class LongSword : Weapon
{
    public void LongSword()
    {
        AttackDamage = 4;
        AttackRange = 1.5; // meters
        AttackSpeed = 1; //Attacks per second
        CritChance = 0; //No extra crit chance
    }

}
