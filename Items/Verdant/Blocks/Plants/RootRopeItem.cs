using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Verdant.Tiles.Verdant.Basic.Plants;

namespace Verdant.Items.Verdant.Blocks.Plants;

public class RootRopeItem : ModItem
{
    public override void SetDefaults()
    {
        QuickItem.SetBlock(this, 16, 16, ModContent.TileType<RootRopeTile>(), true);
        Item.useAnimation = Item.useTime = 12;
        Item.tileBoost = 2;
    }

    public override void AddRecipes()
    {
        QuickItem.AddRecipe(this, TileID.WorkBenches, 2, (ModContent.ItemType<LushWood.VerdantWoodBlock>(), 1));
        QuickItem.AddRecipe(ModContent.ItemType<LushWood.VerdantWoodBlock>(), TileID.WorkBenches, 1, (Type, 2));
    }

    public override bool? UseItem(Player player) => QuickItem.RopePlaceCheck(Item.createTile);
}
