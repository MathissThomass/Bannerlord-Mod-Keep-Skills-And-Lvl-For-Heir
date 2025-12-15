using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace KeepSkillsAndLvlForHeir.Behavior;

public class TransferSkillBehavior : CampaignBehaviorBase
{
    public override void RegisterEvents()
    {
        CampaignEvents.OnPlayerCharacterChangedEvent.AddNonSerializedListener(this, OnPlayerCharacterChanged);
    }

    public override void SyncData(IDataStore dataStore)
    {
    }
    
    private void OnPlayerCharacterChanged(Hero lastMainHero, Hero newMainHero, MobileParty oldParty, bool isMainHeroChanged)
    {
        
    }
}