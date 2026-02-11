using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;


#if UNITY_EDITOR
using UnityEditor;

namespace Z21.CustomEditor
{
    [InitializeOnLoad]
    internal static class IconFoldersEditor
    {
        private static string selectedFolderGUID;
        private static int controlID;

        static IconFoldersEditor()
        {
            EditorApplication.projectWindowItemOnGUI -= OnGUI;
            EditorApplication.projectWindowItemOnGUI += OnGUI;
        }

        private static void OnGUI(string guid, Rect selectionRect)
        {
            if (guid != selectedFolderGUID) return;

            if(Event.current.commandName == "ObjectSelectorUpdated" 
                && EditorGUIUtility.GetObjectPickerControlID() == controlID)
            {
                UnityEngine.Object selectedObject = EditorGUIUtility.GetObjectPickerObject();

                Debug.Log(selectedObject.name);
                string foldetTextPath = AssetDatabase.GetAssetPath(selectedObject);
                string foldetTextGUID = AssetDatabase.GUIDFromAssetPath(foldetTextPath).ToString();

                Debug.Log(foldetTextGUID); 

                CustomEditorPrefs.SetString(selectedFolderGUID, foldetTextGUID);
            }
        }

        public static void ChooseCustomIcon()
        {
            selectedFolderGUID = Selection.assetGUIDs[0];

            controlID = EditorGUIUtility.GetControlID(FocusType.Passive);
            EditorGUIUtility.ShowObjectPicker<Sprite>(null, false, "", controlID);
        }
    }
}

#endif
