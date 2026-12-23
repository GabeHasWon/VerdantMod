using Terraria;
using Terraria.ModLoader;
using Verdant.Tiles.Verdant.Basic.Plants;

namespace Verdant.Items.Verdant.Blocks.Plants;

public class VineRopeItem : ModItem
{
    public override void SetDefaults()
    {
        QuickItem.SetBlock(this, 16, 16, ModContent.TileType<VineRopeTile>(), true);
        Item.useAnimation = Item.useTime = 8;
        Item.tileBoost = 3;
    }

    public override bool? UseItem(Player player) => QuickItem.RopePlaceCheck(Item.createTile);
}
