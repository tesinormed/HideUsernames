using HarmonyLib;

namespace industries._5505.tesinormed.HideUsernames.Patches;

[HarmonyPatch(typeof(UIPlayerNames), nameof(UIPlayerNames.UpdateName))]
public class UIPlayerNames_UpdateName_Patch
{
	public static void Postfix(ref UIPlayerNames __instance, ref int index)
	{
		__instance.playerNameText[index].gameObject.SetActive(false);
	}
}
