using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Verdant.Walls;

public class VerdantLeafWall_Unsafe : VerdantLeafWall
{
    public override void SetStaticDefaults()
    {
        Main.wallHouse[Type] = false;
        DustType = DustID.Grass;
        AddMapEntry(new Color(20, 82, 39));
    }

    public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;
}