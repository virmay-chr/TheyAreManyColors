using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;

namespace TheyAreManyColors
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    [BepInProcess("Project Arrhythmia.exe")]
    public class Plugin : BaseUnityPlugin
    {
        internal static new ManualLogSource Logger;
        internal const int MAX_COUNT = 18;

        private void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;

            HarmonyLib.Harmony.CreateAndPatchAll(typeof(Patcher));
            HarmonyLib.Harmony.CreateAndPatchAll(typeof(EditorPatcher));

            Logger.LogInfo("Plugin is loaded!");
        }
    }
}