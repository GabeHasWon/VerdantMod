using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using Verdant.Items.Verdant.Blocks.LushWood;

namespace Verdant.Items.Verdant.Food;

internal class LushBowl : ModItem
{
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 3;

    public override void SetDefaults()
    {
        Item.CloneDefaults(ItemID.Feather);
        Item.Size = new Vector2(34, 26);
        Item.rare = ItemRarityID.Blue;
    }

    public override void AddRecipes() => CreateRecipe(3).AddIngredient<VerdantWoodBlock>(2).AddTile(TileID.WorkBenches).Register();
}
