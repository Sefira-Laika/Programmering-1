namespace RouguelikeInventorySystem;

class Player : Movable //Used to collect stat changes, position, look direction
{
    double[] lookDirection; //[angle from top, angle for looking up and down ]
    public void Player( double [3] spawnPoint)
    {
        Position = spawnPoint;
        lookDirection[0, 0];
    }

}
