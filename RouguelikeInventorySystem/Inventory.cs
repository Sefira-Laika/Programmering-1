namespace RouguelikeInventorySystem;

class Inventory
{

    private Dictionary<string, Item> inventory;
    private Dictionary<string, Weapon> weapons;
    public void Inventory(String starterWeapon)
    {
        inventory = [];
        weapons = [(starterweapon, 1)];
    }

}
