using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using System;
using System.Reflection;

namespace EconomyAdjustment
{
    [BepInPlugin(PLUGIN_ID, PLUGIN_NAME, PLUGIN_VERSION)]
    //[BepInDependency("com.app24.sailwindmoddinghelper", "2.0.3")]

    public class Plugin : BaseUnityPlugin
    {
        public const string PLUGIN_ID = "com.nandbrew.economyadjustment";
        public const string PLUGIN_NAME = "Economy Adjustment";
        public const string PLUGIN_VERSION = "0.0.1";

        //--settings--
        internal static ConfigEntry<float> supplyMult;
        internal static ConfigEntry<float> valueDivisor;
        internal static ConfigEntry<float> productionMult;


        private void Awake()
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PLUGIN_ID);

            supplyMult = Config.Bind("Settings", "Supply Multiplier", 1f, new ConfigDescription(""));
            //valueDivisor = Config.Bind("Settings", "Value Divisor", 1000f, new ConfigDescription(""));
            productionMult = Config.Bind("Settings", "Production Multiplier", 1.05f, new ConfigDescription(""));

            productionMult.SettingChanged += (sender, args) => SetProductionMult(productionMult.Value);
            supplyMult.SettingChanged += (sender, args) => SetSupplyMult(supplyMult.Value);
            SetProductionMult(productionMult.Value);
            SetSupplyMult(supplyMult.Value);
        }

        public void SetSupplyMult(float newValue)
        {
            DebugMarketTracker.goodsAmountSoftCap = newValue * 100;
        }

        public void SetProductionMult(float newValue)
        {
            DebugMarketTracker.marketProductionMult = newValue;
        }
    }
}
