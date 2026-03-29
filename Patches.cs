using HarmonyLib;
using System;

namespace EconomyAdjustment
{
    internal class Patches
    {
        static bool directoryReady;
        [HarmonyPatch(typeof(PrefabsDirectory), "PopulateShipItems")]
        public static class DirectoryEvent
        {
            public static void Postfix()
            {
                directoryReady = true;
            }
        }

        [HarmonyPatch(typeof(IslandMarket), "Awake")]
        public static class MarketPatch
        {
            public static void Prefix(ref float[] ___production)
            {
                for (int i = 0; i < ___production.Length; i++)
                {
                    //float value = GetValue(i) / Plugin.valueDivisor.Value;

                    float num = ___production[i] * Plugin.supplyMult.Value;// / value;

                    ___production[i] += num;
                }

            }


            private static float GetValue(int goodIndex)
            {
                if (goodIndex == 0)
                {
                    return 0;
                }

                int itemIndex = PrefabsDirectory.GoodToItemIndex(goodIndex);
                ShipItem item = PrefabsDirectory.instance.GetItem(itemIndex);
                if (item == null)
                {
                    return 0;
                }

                float num = item.value;
                if (item.GetType() == typeof(ShipItemCrate))
                {
                    ShipItemCrate shipItemCrate = (ShipItemCrate)item;
                    ShipItem component = shipItemCrate.GetContainedPrefab().GetComponent<ShipItem>();
                    if (component.GetType() == typeof(ShipItemFood))
                    {
                        num = (float)component.value * shipItemCrate.amount + 20f;
                        num *= 2f;
                    }
                }
                return num;
            }
        }
    }
}
