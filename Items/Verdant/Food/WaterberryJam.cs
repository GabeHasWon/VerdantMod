using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Verdant.Systems.ScreenText.Caches;
using Verdant.Systems.ScreenText;
using Terraria.ID;
using Terraria;

namespace Verdant.Items.Verdant.Food;

public class WaterberryJam : FoodItem
{
    internal override Color[] ParticleColors => [new Color(21, 123, 196)];
    internal override Point Size => new(18, 24);
    internal override int BuffTime => 5 * 60 * 60;

    public override bool? UseItem(Player player)
    {
        if (player.ItemAnimationJustStarted)
            player.QuickSpawnItem(player.GetSource_ItemUse(Item), ItemID.Bottle);

        return true;
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient<Waterberry>(10).AddIngredient(ItemID.Bottle).AddTile(TileID.CookingPots).Register();

    [DialogueCacheKey(nameof(ApotheoticItem) + "." + nameof(WaterberryJam))]
    public override ScreenText Dialogue(bool forServer)
    {
        if (forServer)
            return null;

        if (!ModContent.GetInstance<VerdantClientConfig>().CustomDialogue)
            return ApotheosisDialogueCache.ChatLength("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.WaterberryJam.", 3, true);

        return ApotheosisDialogueCache.StartLine("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.WaterberryJam.0").
            With(new ScreenText("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.WaterberryJam.1")).
            FinishWith(new ScreenText("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.WaterberryJam.2"));
    }
}