namespace RouguelikeInventorySystem;

class Inventory
{

    private Dictionary<string, Item> inventory; //unlimited
    private Dictionary<Weapon> weapons; //limited amount
    public void Inventory(Weapon starterWeapon)
    {
        inventory = [];
        weapons = [(starterWeapon.Name, starterWeapon)];
    }

}
