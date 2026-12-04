namespace DungeonCrawler;
class Entity
{
    static public int CalculateDiceRoll(string roll, bool advantage = false, bool disadvantage = false)
    {
        int[] diceRoll = [int.Parse(roll.Split('d')[0]), int.Parse(roll.Split('d')[1])];
        int addition = 0;
        if (roll.Contains('+')) addition = int.Parse(roll.Split('+')[1]); // for examples like 1d4+2
        int roll1 = DiceRoll(diceRoll[0], diceRoll[1]) + addition;
        int roll2 = DiceRoll(diceRoll[0], diceRoll[1]) + addition;
        if (disadvantage)
        { return Math.Min(roll1, roll2); }
        else if (advantage) { return Math.Max(roll1, roll2); }
        else { return roll1; }
    }
    static int DiceRoll(int dice, int diceType)
    {
        Random random = new();
        int result = 0;
        for (int roll = 0; roll < dice; roll++)
        { result += random.Next(1, diceType); }
        return result;
    }
    public class Object
    {
        int maxHealth = 10;
        int health = 10;
        int posX = 1;
        int posY = 1;
        string damageRoll = "1d4";
        bool advantageOnHit = false;
        bool disadvantageOnHit = false;
        public string DamageRoll()
        { return damageRoll; }

        public int TakeDamage(string damageRoll, bool advantage, bool disadvantage)
        {
            health -= CalculateDiceRoll(damageRoll);
            return health;
        }
        public int GetHealth() { return health; }
        public int Heal(int amount)
        {
            health += amount;
            if (health > maxHealth) health = maxHealth;
            return health;
        }
        public int GetPositionX()
        {
            return posX;
        }
        public int GetPositionY()
        {
            return posY;
        }
        public void SetPosition(int x, int y)
        {
            posX = x;
            posY = y;
            return;
        }
        public char Move(char dir)
        {
            switch (dir)
            {
                case 'N':
                case 'n':
                    posY++;
                    return 'N';
                case 'E':
                case 'e':
                    posX++;
                    return 'E';
                case 'S':
                case 's':
                    posY--;
                    return 'S';
                case 'W':
                case 'w':
                    posX--;
                    return 'W';
            }
            return '?';
        }
    }
    public class Player : Object
    {
        public char WASDMove(char dir)
        {
            switch (dir)
            {
                case 'W':
                case 'w':
                    return Move('N');
                case 'D':
                case 'd':
                    return Move('E');
                case 'S':
                case 's':
                    return Move('S');
                case 'A':
                case 'a':
                    return Move('W');
            }
            return '?';
        }
    }
    public void Start()
    {

    }
}
