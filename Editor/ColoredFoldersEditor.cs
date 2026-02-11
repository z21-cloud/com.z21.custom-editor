using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;


#if UNITY_EDITOR
using UnityEditor;

namespace Z21.CustomEditor
{
    [InitializeOnLoad]
    internal static class ColoredFoldersEditor
    {
        // var
        private static string iconName;
        
        // consts
        private const float BACKGROUND_COLOR_BIGFOLDER = 0.2f; // background color in editor
        private const float BACKGROUND_COLOR_SMALLFOLDER = 0.2196079f; // background color in small editor columns
        private const int COLUMN_SIZE_X = 15; // column threshold by x
        private const int COLUMN_SIZE_HEIGHT = 30; // column threshold by height
        private const int HANDLE_OFFSET = 3; // value to increase padding
        
        static ColoredFoldersEditor()
        {
            EditorApplication.projectWindowItemOnGUI -= OnGUI;
            EditorApplication.projectWindowItemOnGUI += OnGUI;
        }

        private static void OnGUI(string guid, Rect selectionRect)
        {
            Color backgroundColor;
            Rect folderRect = GetFolderRect(selectionRect, out backgroundColor);

            string iconGUID = CustomEditorPrefs.GetString(guid, "");
            if (iconGUID == "" ||
                 iconGUID == "00000000000000000000000000000000") return;

            //if (Selection.activeObject == null) return;

            //string activeObjectPath = AssetDatabase.GetAssetPath(Selection.activeObject);
            //string activeObjectGUID = AssetDatabase.GUIDFromAssetPath(activeObjectPath).ToString();

            //if (activeObjectGUID != guid) return;



            EditorGUI.DrawRect(folderRect, backgroundColor);
            string folderTextPath = AssetDatabase.GUIDToAssetPath(iconGUID);
            Texture2D folderText = AssetDatabase.LoadAssetAtPath<Texture2D>(folderTextPath);
            GUI.DrawTexture(folderRect, folderText);
        }

        private static Rect GetFolderRect(Rect selectionRect, out Color backgroundColor)
        {
            Rect folderRect;
            backgroundColor = new Color(BACKGROUND_COLOR_BIGFOLDER, BACKGROUND_COLOR_BIGFOLDER, BACKGROUND_COLOR_BIGFOLDER);

            // second col, small scale
            if (selectionRect.x < COLUMN_SIZE_X)
            {
                folderRect = new Rect(selectionRect.x + HANDLE_OFFSET, selectionRect.y, selectionRect.height, selectionRect.height);
            }

            // First col
            else if (selectionRect.x >= COLUMN_SIZE_X && selectionRect.height < COLUMN_SIZE_HEIGHT)
            {
                folderRect = new Rect(selectionRect.x, selectionRect.y, selectionRect.height, selectionRect.height);
                backgroundColor = new Color(BACKGROUND_COLOR_SMALLFOLDER, BACKGROUND_COLOR_SMALLFOLDER, BACKGROUND_COLOR_SMALLFOLDER);
            }

            // second col, big scale
            else
            {
                folderRect = new Rect(selectionRect.x, selectionRect.y, selectionRect.width, selectionRect.width);
            }

            return folderRect;
        }

        public static void SetIconName(string m_iconName)
        {
            string folderPath = AssetDatabase.GetAssetPath(Selection.activeObject);
            string folderGUID = AssetDatabase.GUIDFromAssetPath(folderPath).ToString();

            string iconPath = "Packages/com.z21.custom-editor/Editor/Icons/" + m_iconName + ".png";
            string iconGUID = AssetDatabase.GUIDFromAssetPath(iconPath).ToString();

            CustomEditorPrefs.SetString(folderGUID, iconGUID);

            //iconName = m_iconName;
        }

        public static void ResetFolderText()
        {
            string folderPath = AssetDatabase.GetAssetPath(Selection.activeObject);
            string folderGUID = AssetDatabase.GUIDFromAssetPath(folderPath).ToString();
            CustomEditorPrefs.DeleteKey(folderGUID);
        }
    }
}

#endif
