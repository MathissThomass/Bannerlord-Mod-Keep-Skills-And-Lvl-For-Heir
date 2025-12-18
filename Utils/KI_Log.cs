using TaleWorlds.Library;

namespace KeepSkillsAndLvlForHeir.Utils;

public class KI_Log
{
    public static void Info(string msg)
    {
        InformationManager.DisplayMessage(new InformationMessage($"[KeepSkillsAndLvlForHeir] {msg}"));
        Debug.Print($"[KeepSkillsAndLvlForHeir] {msg}");
    }

    public static void Error(string msg)
    {
        InformationManager.DisplayMessage(new InformationMessage($"[HiddenStash] {msg}", Colors.Red));
        Debug.Print($"[HiddenStash][ERROR] {msg}");
    }
}