using HarmonyLib;
using UnityEngine;
using System.Runtime.CompilerServices;
using System;
using VGFunctions;
using System.Collections.Generic;
using System.Linq;
using SimpleJSON;

namespace TheyAreManyColors
{
	//TASK: INCREASE AMOUNT OF COLOR SLOTS UP TO 18, AND MAKE THEM STAY WITHOUT MOD (FAIL!!!!!!!!!!!!!!!!!! FUKK U!!!!!!!!!!!!!!!!!!!!!!!!)

	public class Patcher
	{
        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.inst.Start))]

		//EXPAND LIVETHEME
        static void ExpandLiveTheme()
        {
			for (int i = 0; i < Plugin.MAX_COUNT - 9; i++)
				GameManager.inst.LiveTheme.objectColors.Add(Color.white);
        }

		//REPLACE NINES WITH COUNT IN LOOPS 
		[HarmonyPrefix]
		[HarmonyPatch(typeof(DataManager.BeatmapTheme), nameof(DataManager.BeatmapTheme.Lerp))]
		static bool Lerp(ref DataManager.BeatmapTheme __instance, ref DataManager.BeatmapTheme _start, ref DataManager.BeatmapTheme _end, float _val)
		{
			__instance.guiAccent = Color.Lerp(_start.guiAccent, _end.guiAccent, _val);
			__instance.guiColor = Color.Lerp(_start.guiColor, _end.guiColor, _val);
			__instance.backgroundColor = Color.Lerp(_start.backgroundColor, _end.backgroundColor, _val);
			for (int i = 0; i < __instance.playerColors.Count; i++)
				__instance.playerColors[i] = Color.Lerp(_start.GetPlayerColor(i), _end.GetPlayerColor(i), _val);
			for (int j = 0; j < __instance.objectColors.Count; j++)
				__instance.objectColors[j] = Color.Lerp(_start.GetObjColor(j), _end.GetObjColor(j), _val);
			for (int k = 0; k < __instance.parallaxColors.Count; k++)
				__instance.parallaxColors[k] = Color.Lerp(_start.GetParallaxColor(k), _end.GetParallaxColor(k), _val);
			for (int l = 0; l < __instance.effectColors.Count; l++)
				__instance.effectColors[l] = Color.Lerp(_start.GetEffectColor(l), _end.GetEffectColor(l), _val);

			//Plugin.Logger.LogInfo(GameManager.inst.LiveTheme.objectColors.Count);
			//foreach(var i in DataManager.inst.CustomBeatmapThemes)
            //{
				//Plugin.Logger.LogInfo(i.name + " - " +i.objectColors.Count);
			//}

			return false;
		}

        [HarmonyPrefix]
        [HarmonyPatch(typeof(DataManager.BeatmapTheme), nameof(DataManager.BeatmapTheme.DeepCopy))]
        static bool DeepCopy(ref DataManager.BeatmapTheme __result, DataManager.BeatmapTheme orig, bool _copyID = false)
        {
            DataManager.BeatmapTheme beatmapTheme = new()
            {
                name = orig.name,
                guiColor = orig.guiColor,
                guiAccent = orig.guiAccent,
                backgroundColor = orig.backgroundColor
            };
            if (_copyID)
                beatmapTheme.id = orig.id;

            foreach (var i in orig.playerColors)
                beatmapTheme.playerColors.Add(i);

            foreach (var i in orig.objectColors)
                beatmapTheme.objectColors.Add(i);

            if (beatmapTheme.objectColors.Count < Plugin.MAX_COUNT)
                //for (int i = 0; i < Plugin.MAX_COUNT - beatmapTheme.objectColors.Count; i++)
                while (beatmapTheme.objectColors.Count < Plugin.MAX_COUNT)
                    beatmapTheme.objectColors.Add(LSColors.pink500);


            foreach (var i in orig.parallaxColors)
                beatmapTheme.parallaxColors.Add(i);

            foreach (var i in orig.effectColors)
                beatmapTheme.effectColors.Add(i);
            __result = beatmapTheme;

            return false;
        }
    }
}