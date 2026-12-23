using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using Verdant.Items.Verdant.Blocks.Mysteria;

namespace Verdant.Items.Verdant.Food;

internal class MysteriaBowl : ModItem
{
    public override void SetStaticDefaults() => Item.ResearchUnlockCount = 3;

    public override void SetDefaults()
    {
        Item.CloneDefaults(ItemID.Feather);
        Item.Size = new Vector2(30, 28);
        Item.rare = ItemRarityID.Blue;
    }

    public override void AddRecipes() => CreateRecipe(3).AddIngredient<MysteriaWood>(2).AddTile(TileID.WorkBenches).Register();
}
