using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Verdant.Systems.ScreenText.Caches;
using Verdant.Systems.ScreenText;
using Terraria.ID;
using Terraria;

namespace Verdant.Items.Verdant.Food;

public class SweetSoupBowl : FoodItem
{
    internal override Color[] ParticleColors => [new Color(19, 130, 105), new Color(21, 123, 196), new Color(21, 123, 196)];
    internal override Point Size => new(18, 24);
    internal override int BuffTime => 5 * 60 * 60;
    internal override int BuffType => BuffID.WellFed3;

    public override bool? UseItem(Player player)
    {
        player.AddBuff(BuffID.Swiftness, BuffTime);
        return true;
    }

    public override void AddRecipes() 
        => CreateRecipe().AddIngredient<Mystuber>().AddIngredient<BowlFruit>().AddIngredient<Waterberry>(6).AddIngredient<Dropberry>().AddTile(TileID.CookingPots).Register();

    [DialogueCacheKey(nameof(ApotheoticItem) + "." + nameof(SweetSoupBowl))]
    public override ScreenText Dialogue(bool forServer)
    {
        if (forServer)
            return null;

        if (!ModContent.GetInstance<VerdantClientConfig>().CustomDialogue)
            return ApotheosisDialogueCache.ChatLength("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.SweetSoupBowl.", 3, true);

        return ApotheosisDialogueCache.StartLine("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.SweetSoupBowl.0").
            With(new ScreenText("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.SweetSoupBowl.1")).
            FinishWith(new ScreenText("$Mods.Verdant.ScreenText.Apotheosis.ItemInteractions.SweetSoupBowl.2"));
    }
}