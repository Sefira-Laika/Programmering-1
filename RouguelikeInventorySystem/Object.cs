namespace RouguelikeInventorySystem;

abstract class Object //Will be used for Character, Items, and Weapons (This defines common functions and variables that may be overriden)
{
    abstract public UInt64 Count
    {
        public get => Count;
        protected set => Count = value;
    }
    abstract public string Name
    {
        public get => Name;
        protected set => Name = value;
    }
    abstract public double AttackSpeedModifier
    {
        public get => AttackSpeedModifier;
        protected set => AttackSpeedModifier = value;
    }
    abstract public double AttackSpeedPercentageModifier
    {
        public get => AttackRangePercentageModifier;
        protected set => AttackRangePercentageModifier = value;
    }
    abstract public double DamageModifier
    {
        public get => DamageModifier;
        protected set => DamageModifier = value;
    }
    abstract public double DamagePercentageModifier
    {
        public get => DamagePercentageModifier;
        protected set => DamagePercentageModifier = value;
    }
    abstract public double CritChance
    {
        public get => CritChance;
        protected set => CritChance = value;
    }
    abstract public double AttackRangePercentageModifier
    {
        public get => AttackRangePercentageModifier;
        protected set => AttackRangePercentageModifier = value;
    }
    abstract public double MoveSpeedModifier
    {
        public get => MoveSpeedModifier;
        protected set => MoveSpeedModifier = value;
    }
    abstract public double MoveSpeedPercentageModifier
    {
        public get => MoveSpeedPercentageModifier;
        protected set => MoveSpeedPercentageModifier = value;
    }
    protected double MultiplyPercentageByPercentage(double originalPercentage, double percentageIncrease, UInt64 times)
    {
        resultPercentage = originalPercentage;
        for (UInt64 i = 0; i < times; i++) resultPercentage * (percentageIncrease);
        return resultPercentage;
    }
    protected double MultiplyPercentageByItself(double percentage, UInt64 times)
    {
        return MultiplyPercentageByPercentage(percentage, percentage, times);

    }
}

class Movable : Object
{
    abstract public double[] Position
    {
        public get => Position;
        protected set => Position = value;
    }
    protected double[] velocity = [0, 0, 0];
    protected double movementDirection;
}


abstract class Item : Object
{
    abstract public override double AttackSpeedModifier
    {
        public get => AttackSpeedModifier * Count;
        protected set => AttackSpeedModifier = value;
    }
    abstract public override double AttackSpeedPercentageModifier
    {
        public get => MultiplyPercentageByItself(AttackSpeedPercentageModifier, Count);
        protected set => AttackSpeedPercentageModifier = value;
    }
    abstract public override double DamageModifier
    {
        public get => DamageModifier * Count;
        protected set => DamageModifier = value;
    }
    abstract public override double DamagePercentageModifier
    {
        public get => MultiplyPercentageByItself(DamagePercentageModifier, Count);
        protected set => DamagePercentageModifier = value;
    }
    abstract public override double MoveSpeedModifier
    {
        public get => MoveSpeedModifier * count;
        protected set => MoveSpeedModifier = value;
    }
    abstract public override double MoveSpeedPercentageModifier
    {
        public get => MultiplyPercentageByItself(MoveSpeedPercentageModifier, Count);
        protected set => MoveSpeedPercentageModifier = value;
    }
    //This value is divided by Count as attacks will scale linearly with how many you pick up.
    //Below 1 the value will increase the amount of attacks according to the mathmatical rule of 1/x. 0.5 kills per attack = 2 attacks per kill, 0.25 kills per attack = 4 attacks per kill.
    abstract public override double KillsPerAttack
    {
        public get => KillsPerAttack / Count;
        protected set => KillsPerAttack = value;
    }

    //protected value for storing the value before split
    abstract protected double AttackChancePerKill_
    {
        protected get => MultiplyPercentageByItself(AttackChancePerKill, Count);
        protected set => AttackChancePerKill_ = value;
    }
    //Above 1 (100%) this value will have the nearest lower integer subtracted and put into AttacksPerKill
    abstract public double AttackChancePerKill
    {
        public get => (AttackChancePerKill * Count) - (Uint64)(AttackChancePerKill * Count); //Should round down as that is normally standard for integer conversion
        protected set => AttackChancePerKill_ = value;
    }
    abstract public Uint64 AttacksPerKill
    {
        public get => AttacksPerKill + (Uint64)AttackChancePerKill_ + (Uint64)(1 / KillsPerAttack);
        protected set => AttacksPerKill = value;
    }
    abstract public double AttacksPerKill
    {
        public get => AttacksPerKill * Count;
        protected set => AttacksPerKill = value;
    }
    abstract protected double AttackDamage_
    {
        protected get => AttackDamage_;
        protected set => AttackDamage_ = value;
    }
    abstract public double AttackDamage
    {
        public get => (AttackDamage + DamageModifier) * DamagePercentageModifier;
        protected set => AttackDamage_ = value;
    }

}

abstract class Weapon : Item
{
    protected UInt64 level;
    //Used for randomizing upgrades
    protected int randomSeed;
    abstract public double AttackRange
    {
        public get => AttackRange * AttackRangePercentageModifier;
        protected set => AttackRange = value;
    }
    public void Weapon()
    {
        // RandomSeed = (Number from random value generator)
        level = 1;
    }
    public void ApplyWeaponUpgrade()
    {
        //Applies what weaponupgrade shows
        level++;
    }
    protected Weapon WeaponUpgrade() //Uses it's own class or equivalent as return type so the values can easily be added.
    {
        //switch based on result from seed and level defines what will be upgraded next time it's chosen.
    }
    public string ShowWeaponUpgrade()
    {
        Weapon UpgradeValues = WeaponUpgrade();
        // prints values so the user can see what changes if they choose the upgrade
    }
}
