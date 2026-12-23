using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Verdant.Systems.ScreenText.Caches;
using Verdant.Systems.ScreenText;
using Terraria.ID;
using Terraria;
using Verdant.Items.Verdant.Materials;

namespace Verdant.Items.Verdant.Food;

public class FreshSalad : FoodItem
{
    internal override Color[] ParticleColors => [new Color(33, 124, 22), new Color(39, 113, 206)];
    internal override Point Size => new(34, 30);
    internal override int BuffTime => 5 * 60 * 60;

    public override bool? UseItem(Player player)
    {
        if (player.ItemAnimationJustStarted)
            player.QuickSpawnItem(player.GetSource_ItemUse(Item), ModContent.ItemType<LushBowl>());

        player.AddBuff(BuffID.ManaRegeneration, BuffTime);
        return true;
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient<Waterberry>(15).AddIngredient<LushLeaf>(5).AddIngredient<LushBowl>().AddTile(TileID.CookingPots).Register();

    [DialogueCacheKey(nameof(ApotheoticItem) + "." + nameof(FreshSalad))]
    public override ScreenText Dialogue(bool forServer)
    {
        if (forServer)
            return null;

        if (!ModContent.GetInstance<VerdantClientConfig>().CustomDialogue)
            return ApotheosisDialogueCache.ChatLength("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.FreshSalad.", 2, true);

        return ApotheosisDialogueCache.StartLine("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.FreshSalad.0").
            FinishWith(new ScreenText("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.FreshSalad.1"));
    }
}