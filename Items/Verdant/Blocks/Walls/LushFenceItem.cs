using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Verdant.Items.Verdant.Blocks.LushWood;
using Verdant.Walls;

namespace Verdant.Items.Verdant.Blocks.Walls;

public class LushFenceItem : ModItem
{
    public override void SetDefaults() => QuickItem.SetWall(this, 32, 30, ModContent.WallType<LushFence>());

    public override void AddRecipes()
    {
        CreateRecipe(4).AddIngredient<VerdantWoodBlock>().AddTile(TileID.WorkBenches).Register();
        Recipe.Create(ModContent.ItemType<VerdantWoodBlock>()).AddIngredient(Type, 4).AddTile(TileID.WorkBenches).Register();
    }
}