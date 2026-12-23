using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Verdant.Items.Verdant.Food;
using Verdant.Tiles.Verdant.Basic.Blocks;
using Verdant.Tiles.Verdant.Mounted;

namespace Verdant.Walls;

public class VerdantLeafWall : ModWall
{
    public override void SetStaticDefaults()
    {
        Main.wallHouse[Type] = true;
        DustType = DustID.Grass;
        AddMapEntry(new Color(20, 82, 39));
    }

    public override void NumDust(int i, int j, bool fail, ref int num) => num = fail ? 1 : 3;

    public override void RandomUpdate(int i, int j)
    {
        if (Main.rand.NextBool(6000))
            VerdantGrassLeaves.PlaceSynced(i, j, ModContent.TileType<BowlfruitTile>(), (0, 0));
        else if (NotEnoughWallFlowers(i, j))
        {
            if (Main.rand.NextBool(2500))
                VerdantGrassLeaves.PlaceSynced(i, j, ModContent.TileType<Flower_2x2>(), (0, 3));
            else if (Main.rand.NextBool(3200))
                VerdantGrassLeaves.PlaceSynced(i, j, ModContent.TileType<Flower_3x3>(), (0, 1));
            else if (Main.rand.NextBool(2900))
                VerdantGrassLeaves.PlaceSynced(i, j, ModContent.TileType<MountedLightbulb_2x2>(), (0, 1));
        }
    }

    private static bool NotEnoughWallFlowers(int i, int j)
    {
        int count = 0;

        for (int x = i - 8; x < i + 8; ++x)
        {
            for (int y = j - 8; y < j + 8; ++y)
            {
                Tile tile = Main.tile[x, y];

                if (tile.HasTile && MountedFlowerSet.MountedFlower[tile.TileType])
                    count++;

                if (count >= 20)
                    return false;
            }
        }

        return true;
    }
}