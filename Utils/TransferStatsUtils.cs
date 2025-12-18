using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;

namespace KeepSkillsAndLvlForHeir.Utils;

public static class TransferStatsUtils
{
    /// <summary>
    /// Copie les valeurs d’attributs (Vigueur, Contrôle, Endurance, etc.) d’un héros source
    /// vers un héros cible.
    /// </summary>
    /// <param name="fromHero">Héros source dont on lit les attributs.</param>
    /// <param name="toHero">Héros cible à qui on applique les mêmes attributs.</param>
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

            toHero.HeroDeveloper.AddAttribute(attr, fromVal, false);
        }
    }

    /// <summary>
    /// Transfère les compétences et les points de focus du héros source vers le héros cible
    /// pour les compétences vanilla et celles du mod WarSails (si présentes).
    /// </summary>
    /// <param name="fromHero">Héros source.</param>
    /// <param name="toHero">Héros cible.</param>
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

    /// <summary>
    /// Transfère les perks débloquées du héros source vers le héros cible.
    /// </summary>
    /// <param name="fromHero">Héros source dont on lit les perks actives.</param>
    /// <param name="toHero">Héros cible à qui on applique les mêmes perks.</param>
    private static void SetSkillAndFocus(Hero fromHero, Hero toHero, SkillObject skill)
    {
        var fromSkillXp = fromHero.HeroDeveloper.GetSkillXp(skill);
        var fromSkillLvl = fromHero.GetSkillValue(skill);
        var toSkillLvl = toHero.GetSkillValue(skill);
        var skillLvlDelta = fromSkillLvl - toSkillLvl;
        var toSkillXp = toHero.HeroDeveloper.GetSkillXp(skill);
        var skillXpDelta = fromSkillXp - toSkillXp;
        var fromFocusValue = fromHero.HeroDeveloper.GetFocus(skill);
        var toFocusValue = toHero.HeroDeveloper.GetFocus(skill);

        toHero.HeroDeveloper.RemoveFocus(skill, toFocusValue);
        toHero.HeroDeveloper.ChangeSkillLevel(skill, -skillLvlDelta);

        toHero.AddSkillXp(skill, skillXpDelta);
        var actualLvl = toHero.GetSkillValue(skill);
        toHero.HeroDeveloper.ChangeSkillLevel(skill, fromSkillLvl - actualLvl);

        KI_Log.Info($"skill : {skill} from skill focus value : {fromFocusValue}");

        toHero.HeroDeveloper.AddFocus(skill, fromFocusValue, false);
    }

    /// <summary>
    /// Applique au héros cible le même niveau de compétence, l’XP de compétence
    /// et les points de focus que le héros source pour une compétence donnée.
    /// </summary>
    /// <param name="fromHero">Héros source pour cette compétence.</param>
    /// <param name="toHero">Héros cible pour cette compétence.</param>
    /// <param name="skill">Compétence à synchroniser entre les deux héros.</param>
    public static void TransferPerk(Hero fromHero, Hero toHero)
    {
        var allPerks = Game.Current?.ObjectManager?.GetObjectTypeList<PerkObject>()?.ToList();
        if (allPerks == null || allPerks.Count == 0) return;

        foreach (var perk in allPerks)
        {
            if (fromHero.GetPerkValue(perk))
            {
                toHero.HeroDeveloper.AddPerk(perk);
            }
        }
    }

    /// <summary>
    /// Retourne la liste des compétences de base du jeu (vanilla) à transférer.
    /// </summary>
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

    /// <summary>
    /// Retourne la liste des compétences du mod WarSails (si disponibles) à transférer.
    /// </summary>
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