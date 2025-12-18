using KeepSkillsAndLvlForHeir.Utils;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace KeepSkillsAndLvlForHeir.Behavior;

public class TransferStatsBehavior : CampaignBehaviorBase
{
    public override void RegisterEvents()
    {
        CampaignEvents.OnPlayerCharacterChangedEvent.AddNonSerializedListener(this, OnPlayerCharacterChanged);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }

    /// <summary>
    /// Transfère les statistiques, compétences, perks et points non dépensés de l’ancien héros principal
    /// vers le nouveau (héritier) lorsque le personnage du joueur change.
    /// </summary>
    /// <param name="lastMainHero">Ancien héros principal (avant la mort / succession).</param>
    /// <param name="newMainHero">Nouveau héros principal (héritier choisi du joueur).</param>
    /// <param name="oldParty">Ancienne party du joueur, avant le changement de héros.</param>
    /// <param name="isMainHeroChanged">Indique si le héros principal a réellement changé.</param>
    private static void OnPlayerCharacterChanged(Hero lastMainHero, Hero newMainHero, MobileParty oldParty,
        bool isMainHeroChanged)
    {
        var unspentAttribuePointsBefore = newMainHero.HeroDeveloper.UnspentAttributePoints;
        var unspentFocusPointBefore = newMainHero.HeroDeveloper.UnspentFocusPoints;

        newMainHero.ClearPerks();
        TransferStatsUtils.TransferPerk(lastMainHero, newMainHero);

        newMainHero.ClearAttributes();

        TransferStatsUtils.TransferFocusAndSkills(lastMainHero, newMainHero);
        TransferStatsUtils.TransferAttributes(lastMainHero, newMainHero);

        newMainHero.HeroDeveloper.UnspentAttributePoints = unspentAttribuePointsBefore;
        newMainHero.HeroDeveloper.UnspentFocusPoints = unspentFocusPointBefore;

        var newMainHeroLvl = newMainHero.Level;
        var lastMainHeroLvl = lastMainHero.Level;

        var deltaLvl = newMainHeroLvl - lastMainHeroLvl;

        if (deltaLvl > 0)
        {
            newMainHero.HeroDeveloper.UnspentFocusPoints += deltaLvl;
            newMainHero.HeroDeveloper.UnspentAttributePoints += deltaLvl / 4;
        }
    }
}