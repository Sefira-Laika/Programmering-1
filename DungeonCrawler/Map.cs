using System.Numerics;
namespace DungeonCrawler;

class Map
{
    public bool vertical = true;
    public bool horizontal = false;
    bool[,] map = new bool[21,21];
    byte[,] mapContent = new byte[21,21];
    public void Initialise()
    {
        //fill map with walls
        for (int x = 0; x < 21; x++)
        {
            for (int y = 0; y < 21; y++)
            {
                map[x,y] = false;//movement allowed = false (Wall)
            }
        }
        //Initialise map content array
        for (int x = 0; x < 21; x++)
        {
            for (int y = 0; y < 21; y++)
            {
                mapContent[x,y] = 0;//default - Chance of enemy
            }
        }
        //Boss content region 10 - 19
        //Loot region 100-199
        mapContent[16,13] = 10; //Boss - Exit opens after boss
        mapContent[4,8] = 100; //Loot - Weapon of advantage
        mapContent[16, 3] = 101; //Loot - Armor of disadvantage (like DND)
        mapContent[1, 10] = 1; //Coin
        mapContent[10, 15] = 1; //Coin
        mapContent[15, 14] = 1; //Coin
        mapContent[15, 12] = 1; //Coin
        mapContent[17, 14] = 1; //Coin
        mapContent[17, 12] = 1; //Coin

        /*
        21-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX
        20-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX
        19-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX
        18-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX
        17-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX
        15-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-C -XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX
        14-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-  -XX-XX-XX-XX-C -  -C -XX-XX-XX-XX
        13-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-  -XX-XX-XX-XX-  -B -  -XX-XX-XX-XX
        12-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-  -XX-XX-XX-XX-C -  -C -XX-XX-XX-XX
        11-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX
        10-XX-C -  -  -  -  -  -  -  -  -  -  -  -  -XX-XX-  -XX-XX-XX-XX-XX
        09-XX-  -XX-XX-XX-XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX
        08-XX-  -  -  -L -XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX
        07-XX-  -XX-XX-XX-XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX
        06-XX-  -XX-XX-XX-XX-XX-XX-XX-XX-  -  -  -  -  -  -  -XX-XX-XX-XX-XX
        05-XX-  -XX-XX-XX-XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX
        04-XX-  -XX-XX-XX-XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX
        03-XX-  -XX-XX-XX-XX-XX-XX-XX-XX-  -XX-XX-XX-XX-XX-L -XX-XX-XX-XX-XX
        02-XX-  -  -  -  -  -  -  -  -  -  -XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX
        01-XX-  -XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX
        00-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX-XX
           00-01-02-03-04-05-06-07-08-09-10-11-12-13-14-15-16-17-18-19-20-21
        */
        MakeTunnel(1, 1, vertical, 10);
        MakeTunnel(1, 2, horizontal, 10);
        MakeTunnel(1, 8, horizontal, 4);
        MakeTunnel(1, 10, horizontal, 13);
        MakeTunnel(10, 3, vertical, 15);
        MakeTunnel(10, 6, horizontal, 16);
        //Boss room
        MakeTunnel(16, 3, vertical, 14);
        MakeTunnel(15, 12, vertical, 14);
        MakeTunnel(17, 12, vertical, 14);
    }
    public (bool north, bool east, bool south, bool west) GetAvailableDirections(int x, int y)
    {
        bool north = map[x, y + 1];
        bool east = map[x + 1, y];
        bool south = map[x, y - 1];
        bool west = map[x - 1, y];
        return (north, east, south, west);
    }

    public byte Discovery(int x, int y) { return mapContent[x, y]; }

    //Vertical refers too Y coordinate direction, north and south, and NOT up or down in the game world.
    void MakeTunnel(int x, int y, bool directionVertical, int targetPoint)
    {
        if (directionVertical)
        {
            if (y < targetPoint)
            {
                for (int i = y; i <= targetPoint; i++) map[x,i] = true;
            }
            else
            {
                for (int i = y; i >= targetPoint; i--) map[x,i] = true;
            }
        }
        else
        {
            if (x < targetPoint)
            {
                for (int i = x; i <= targetPoint; i++) map[i,y] = true;
            }
            else
            {
                for (int i = x; i >= targetPoint; i--) map[i,y] = true;
            }
        }
    }
}
