using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using VGFunctions;
using System;

namespace TheyAreManyColors
{
    internal class EditorPatcher
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(EditorElement_ObjectPanel), nameof(EditorElement_ObjectPanel.OnAwake))]
        static void AddColorSlotsInObjectPanel()
        {
            Toggle origSlot;
            Transform transform = EditorElement_ObjectPanel.inst.KeyframeDialogs[3].transform;
            ToggleGroup content;
            GridLayoutGroup layout;
            int rows = Mathf.CeilToInt(Plugin.MAX_COUNT / 9);

            //COLOR
            AddSlots("Normal Values/color");
            AddSlots("Gradient Values/start_color");
            AddSlots("Gradient Values/end_color");

            void AddSlots(string path)
            {
                content = transform.Find(path).GetComponent<ToggleGroup>();
                origSlot = transform.GetComponentInChildren<Toggle>();
                UnityEngine.Object.DestroyImmediate(content.GetComponent<HorizontalLayoutGroup>());
                layout = content.gameObject.AddComponent<GridLayoutGroup>();
                layout.cellSize = Vector2.one * 32;
                layout.spacing = Vector2.one * 8;
                layout.GetComponent<RectTransform>().sizeDelta = new(layout.GetComponent<RectTransform>().sizeDelta.x, layout.cellSize.y * rows + layout.spacing.y * (rows - 1));
                for (int i = 0; i < Plugin.MAX_COUNT - 9; i++)
                {
                    var newSlot = UnityEngine.Object.Instantiate(origSlot, content.transform, false);
                    content.RegisterToggle(newSlot);
                }
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(EditorElement_ThemePanel), nameof(EditorElement_ThemePanel.OnAwake))]
        static void AddColorSlotsInThemeEditor()
        {
            ColorBlockUI origSlot = EditorElement_ThemePanel.inst.ObjectColorBlocks[0];
            RectTransform content = origSlot.transform.parent as RectTransform;


            for (int i = 0; i < Plugin.MAX_COUNT - 9; i++)
                EditorElement_ThemePanel.inst.ObjectColorBlocks = EditorElement_ThemePanel.inst.ObjectColorBlocks.AddToArray(UnityEngine.Object.Instantiate(origSlot, content, false));
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(EditorElement_ThemePanel), nameof(EditorElement_ThemePanel.OnRender))]
        static void OnRender()
        {
            for (int j = 0; j < EditorElement_ThemePanel.inst.ObjectColorBlocks.Length; j++)
            {
                int internalIndex = j;
                EditorElement_ThemePanel.inst.ObjectColorBlocks[internalIndex].UpdateColor(EditorElement_ThemePanel.inst.CurrentTheme.GetObjColor(internalIndex));
                Action<Color> action = null;
                CompLib.InitButton(EditorElement_ThemePanel.inst.ObjectColorBlocks[internalIndex].transform, delegate ()
                {
                    EditorElement_ThemePanel src = EditorElement_ThemePanel.inst;
                    string name = string.Format("Object {0}", internalIndex + 1);
                    ColorBlockUI colorBlock = src.ObjectColorBlocks[internalIndex];
                    Color objColor = src.CurrentTheme.GetObjColor(internalIndex);
                    Action<Color> setFunc;
                    if ((setFunc = action) == null)
                    {
                        setFunc = (action = delegate (Color col)
                        {
                            src.CurrentTheme.objectColors[internalIndex] = col;
                        });
                    }

                    src.SelectColor(name, colorBlock, objColor, setFunc);
                }, null, "Update theme color");
            }
        }


    }
}