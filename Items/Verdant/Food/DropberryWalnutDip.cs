using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Verdant.Systems.ScreenText.Caches;
using Verdant.Systems.ScreenText;
using Terraria.ID;
using Terraria;
using Verdant.Items.Verdant.Materials;

namespace Verdant.Items.Verdant.Food;

public class DropberryWalnutDip : FoodItem
{
    internal override Color[] ParticleColors => [new Color(85, 114, 209), new Color(122, 75, 53)];
    internal override Point Size => new(34, 30);
    internal override int BuffTime => 5 * 60 * 60;

    public override bool? UseItem(Player player)
    {
        if (player.ItemAnimationJustStarted)
            player.QuickSpawnItem(player.GetSource_ItemUse(Item), ModContent.ItemType<MysteriaBowl>());

        player.AddBuff(BuffID.Calm, BuffTime);
        return true;
    }

    public override void AddRecipes() => CreateRecipe().AddIngredient<Waterberry>(15).AddIngredient<LushLeaf>(5).AddIngredient<MysteriaBowl>().AddTile(TileID.CookingPots).Register();

    [DialogueCacheKey(nameof(ApotheoticItem) + "." + nameof(DropberryWalnutDip))]
    public override ScreenText Dialogue(bool forServer)
    {
        if (forServer)
            return null;

        if (!ModContent.GetInstance<VerdantClientConfig>().CustomDialogue)
            return ApotheosisDialogueCache.ChatLength("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.DropberryWalnutDip.", 2, true);

        return ApotheosisDialogueCache.StartLine("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.DropberryWalnutDip.0").
            FinishWith(new ScreenText("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.DropberryWalnutDip.1"));
    }
}