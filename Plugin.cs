using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace industries._5505.tesinormed.HideUsernames;

[BepInAutoPlugin]
public partial class HideUsernames : BaseUnityPlugin
{
	private void Awake()
	{
		Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
	}
}
