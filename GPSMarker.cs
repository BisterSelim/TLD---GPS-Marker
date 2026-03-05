using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(GPSMod.GPSMarker), "GPSMarker", "1.1.0", "BisterSelim")]
[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace GPSMod
{
    public class GPSMarker : MelonMod
    {
        private static bool isMapJustOpened = false;

        public override void OnInitializeMelon()
        {
            Settings.OnLoad();
            MelonLogger.Msg("GPS Marker loaded with ModSettings support.");
        }

        [HarmonyPatch(typeof(Panel_Map), "Enable", new System.Type[] { typeof(bool) })]
        public class Map_Open_Patch
        {
            public static void Postfix(bool enable)
            {
                if (enable && Settings.options.centerOnOpen)
                {
                    isMapJustOpened = true;
                }
            }
        }

        [HarmonyPatch(typeof(Panel_Map), "Update")]
        public class Panel_Map_Update_Patch
        {
            public static void Postfix(Panel_Map __instance)
            {
                if (!__instance.IsEnabled() || !Settings.options.enableGps) return;


                if (Settings.options.hideIndoors && GameManager.GetWeatherComponent().IsIndoorEnvironment())
                {
                    if (__instance.m_PlayerIcon != null) __instance.m_PlayerIcon.gameObject.SetActive(false);
                    return;
                }

                if (__instance.IsWorldMapActive())
                {
                    if (__instance.m_PlayerIcon != null) __instance.m_PlayerIcon.gameObject.SetActive(false);
                    return;
                }

                if (isMapJustOpened)
                {
                    __instance.CenterOnPoint(GameManager.GetPlayerTransform().position);
                    isMapJustOpened = false;
                }

                if (__instance.m_PlayerIcon != null)
                {
                    if (!__instance.m_PlayerIcon.gameObject.activeSelf) __instance.m_PlayerIcon.gameObject.SetActive(true);

                    UISprite playerSprite = __instance.m_PlayerIcon.GetComponent<UISprite>();
                    if (playerSprite != null) playerSprite.color = Settings.options.GetColor();

                    float scale = Settings.options.iconScale;
                    __instance.m_PlayerIcon.transform.localScale = new Vector3(scale, scale, scale);


                    string currentMapName = __instance.GetMapNameOfCurrentScene();
                    __instance.m_PlayerIcon.transform.localPosition = __instance.WorldPositionToMapPosition(currentMapName, GameManager.GetPlayerTransform().position);
                    __instance.m_PlayerIcon.transform.localRotation = __instance.WorldRotationToMapRotation(currentMapName, GameManager.GetPlayerTransform().rotation);
                }
            }
        }
    }
}