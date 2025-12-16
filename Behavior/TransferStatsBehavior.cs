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

    private static void OnPlayerCharacterChanged(Hero lastMainHero, Hero newMainHero, MobileParty oldParty,
        bool isMainHeroChanged)
    {
        TransferStatsUtils.TransferAttributes(lastMainHero, newMainHero);
        TransferStatsUtils.TransferFocusAndSkills(lastMainHero, newMainHero);
        
        var lastMainHeroLvl = lastMainHero.Level;
        var newMainHeroLvl = newMainHero.Level;
        var lvlDelta = lastMainHeroLvl - newMainHeroLvl;

        if (lvlDelta > 0)
        {
            newMainHero.Level += lvlDelta;
        }
        
        // PerkUtils.CopyPerks(lastMainHero, newMainHero);
    }
}