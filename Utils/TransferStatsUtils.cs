using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace KeepSkillsAndLvlForHeir.Utils;

public static class TransferStatsUtils
{
    public static void TransferAttributes(Hero fromHero, Hero toHero)
    {
        var attributes = new[]
        {
            DefaultCharacterAttributes.Vigor,
            DefaultCharacterAttributes.Control,
            DefaultCharacterAttributes.Endurance,
            DefaultCharacterAttributes.Cunning,
            DefaultCharacterAttributes.Social,
            DefaultCharacterAttributes.Intelligence
        };

        foreach (var attr in attributes)
        {
            var fromVal = fromHero.GetAttributeValue(attr);
            var toVal = toHero.GetAttributeValue(attr);
            var delta = fromVal - toVal;
            
            if (delta > 0)
            {
                toHero.HeroDeveloper.AddAttribute(attr, delta, false);
            }
        }

    }

    public static void TransferFocusAndSkills(Hero fromHero, Hero toHero)
    {
        foreach (var skill in GetVanillaSkills())
        {
            SetSkillAndFocus(fromHero, toHero, skill);
        }

        foreach (var skill in GetWarSailsSkills())
        {
            SetSkillAndFocus(fromHero, toHero, skill);
        }
    }

    private static void SetSkillAndFocus(Hero fromHero, Hero toHero, SkillObject skill)
    {
        var fromSkillValue = fromHero.GetSkillValue(skill);
        var toSkillValue = toHero.GetSkillValue(skill);
        var skillDelta = fromSkillValue - toSkillValue;
        var fromFocusValue = fromHero.HeroDeveloper.GetFocus(skill);
        var toFocusValue = toHero.HeroDeveloper.GetFocus(skill);
        var focusDelta = fromFocusValue - toFocusValue;

        if (skillDelta > 0)
        {
            toHero.HeroDeveloper.ChangeSkillLevel(skill, skillDelta, false);
        }

        if (focusDelta > 0)
        {
            toHero.HeroDeveloper.AddFocus(skill, focusDelta, false);
        }
    }

    private static IReadOnlyList<SkillObject> GetVanillaSkills()
    {
        return new List<SkillObject>
        {
            DefaultSkills.OneHanded,
            DefaultSkills.TwoHanded,
            DefaultSkills.Polearm,
            DefaultSkills.Bow,
            DefaultSkills.Crossbow,
            DefaultSkills.Throwing,
            DefaultSkills.Riding,
            DefaultSkills.Athletics,
            DefaultSkills.Crafting,
            DefaultSkills.Scouting,
            DefaultSkills.Tactics,
            DefaultSkills.Roguery,
            DefaultSkills.Charm,
            DefaultSkills.Leadership,
            DefaultSkills.Trade,
            DefaultSkills.Steward,
            DefaultSkills.Medicine,
            DefaultSkills.Engineering,
        };
    }

    private static IReadOnlyList<SkillObject> GetWarSailsSkills()
    {
        string[] warSailSkillIds =
        {
            "Mariner",
            "Boatswain",
            "Shipmaster"
        };

        var warSailsSkills = new List<SkillObject>(warSailSkillIds.Length);

        foreach (var id in warSailSkillIds)
        {
            var skill = Game.Current.ObjectManager.GetObject<SkillObject>(id);
            if (skill != null)
            {
                warSailsSkills.Add(skill);
            }
        }
        return warSailsSkills;
    }
}