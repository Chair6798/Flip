using BepInEx.Configuration;
using BepInEx;
using HarmonyLib;
using Unity.VisualScripting.FullSerializer;

namespace Flip
{
    [BepInPlugin(Data.GUID, Data.Name, Data.Version)]
    internal class Loader : BaseUnityPlugin
    {
        internal static ConfigEntry<bool> en;
        void Awake()
        {
            var h = new Harmony(Data.GUID);
            h.PatchAll();
            en = Config.Bind<bool>("General", "Enabled", true);
        }
    }
    internal static class Data
    {
        internal const string GUID = "com.coolchair.flip";
        internal const string Name = "Flip";
        internal const string Version = "1.0.0";
    }

}
