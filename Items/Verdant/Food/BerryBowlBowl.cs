using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Verdant.Systems.ScreenText.Caches;
using Verdant.Systems.ScreenText;
using Terraria.ID;
using Terraria;

namespace Verdant.Items.Verdant.Food;

public class BerryBowlBowl : FoodItem
{
    internal override Color[] ParticleColors => [new Color(63, 112, 204), new Color(204, 99, 204)];
    internal override Point Size => new(34, 30);
    internal override int BuffTime => 5 * 60 * 60;

    public override bool? UseItem(Player player)
    {
        if (player.ItemAnimationJustStarted)
            player.QuickSpawnItem(player.GetSource_ItemUse(Item), ModContent.ItemType<MysteriaBowl>());

        player.AddBuff(BuffID.Builder, BuffTime);
        return true;
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient<BowlFruit>().AddIngredient<Waterberry>(4).AddIngredient<MysteriaBowl>().AddTile(TileID.CookingPots).Register();

    [DialogueCacheKey(nameof(ApotheoticItem) + "." + nameof(BerryBowlBowl))]
    public override ScreenText Dialogue(bool forServer)
    {
        if (forServer)
            return null;

        if (!ModContent.GetInstance<VerdantClientConfig>().CustomDialogue)
            return ApotheosisDialogueCache.ChatLength("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.BerryBowlBowl.", 2, true);

        return ApotheosisDialogueCache.StartLine("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.BerryBowlBowl.0").
            FinishWith(new ScreenText("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.BerryBowlBowl.1"));
    }
}