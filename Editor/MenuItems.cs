using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;


#if UNITY_EDITOR
using UnityEditor;

namespace Z21.CustomEditor
{
    internal static class MenuItems
    {
        private const int PRIORITY = 100_000;
        private const int PRIORITY_SEPARATOR = 11;

        [MenuItem("Assets/z21/Blue", false, PRIORITY)]
        private static void Blue()
        {
            ColoredFoldersEditor.SetIconName("Blue");
            Debug.Log("Blue folder");
        }

        
        [MenuItem("Assets/z21/Red", false, PRIORITY)]
        private static void Red()
        {
            ColoredFoldersEditor.SetIconName("Red");
            Debug.Log("Red folder");
        }

        [MenuItem("Assets/z21/Green", false, PRIORITY)]
        private static void Green()
        {
            ColoredFoldersEditor.SetIconName("Green");
            Debug.Log("Green folder");
        }

        [MenuItem("Assets/z21/Custom Icon", false, PRIORITY + PRIORITY_SEPARATOR)]
        private static void CustomIcon()
        {
            Debug.Log("Custom Icon");
            IconFoldersEditor.ChooseCustomIcon();
        }

        [MenuItem("Assets/z21/Reset Icon", false, PRIORITY + PRIORITY_SEPARATOR)]
        private static void ResetIcon()
        {
            Debug.Log("Reset Icon");
            ColoredFoldersEditor.ResetFolderText();
        }

        [MenuItem("Assets/z21/Red", true)]
        [MenuItem("Assets/z21/Blue", true)]
        [MenuItem("Assets/z21/Green", true)]
        [MenuItem("Assets/z21/Custom Icon", true)]
        [MenuItem("Assets/z21/Reset Icon", true)]
        private static bool ValidateFolder()
        {
            if (Selection.activeObject == null) return false;

            Object objectSelected = Selection.activeObject;

            string objectPath = AssetDatabase.GetAssetPath(objectSelected);
            return AssetDatabase.IsValidFolder(objectPath);
        }
    }
}


#endif