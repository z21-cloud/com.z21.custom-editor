using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Linq;



#if UNITY_EDITOR
using UnityEditor;

namespace Z21.CustomEditor
{
    [System.Serializable]
    public class Data
    {
        [SerializeField] private List<string> keys;
        [SerializeField] private List<string> values;
        public Data()
        {
            keys = new List<string>();
            values = new List<string>();
        }

        public string GetString(string key, string defaultValue)
        {
            for (int i = 0; i < keys.Count; i++)
            {
                if (keys[i] == key)
                {
                    return values[i];
                }
            }

            return defaultValue;
        }

        public void SetString(string key, string value)
        {
            for (int i = 0; i < keys.Count; i++)
            {
                if (keys[i] == key)
                {
                    values[i] = value;
                    return;
                }
            }

            keys.Add(key);
            values.Add(value);
        }

        public void DeleteKey(string key)
        {
            int indexToRemove = -1;

            for (int i = 0; i < keys.Count; i++)
            {
                if (keys[i] == key)
                {
                    indexToRemove = i;
                    break;
                }
            }

            if(indexToRemove < 0)
            {
                Debug.LogError("Key not found!");
                return;
            }
            else
            {
                keys.RemoveAt(indexToRemove);
                values.RemoveAt(indexToRemove);
            }
        }
    }

    [InitializeOnLoad]
    public static class CustomEditorPrefs
    {
        private const string DATA_PATH = "ProjectSettings/Z21_FolderColors.json";
        private static Data dataObj;

        private static Data DataInstance
        {
            get
            {
                if(dataObj == null)
                {
                    LoadData();
                }
                return dataObj;
            }
        }

        static CustomEditorPrefs()
        {
            LoadData();
        }

        private static void LoadData()
        {
            if (!File.Exists(DATA_PATH))
            {
                FileStream fs = new FileStream(DATA_PATH, FileMode.Create);

                dataObj = new Data();
                //dataObj.SetData("Hello world!");

                string data = JsonUtility.ToJson(dataObj, true);

                byte[] dataBytes = Encoding.UTF8.GetBytes(data);

                fs.Write(dataBytes);
                fs.Close();
            }
            else
            {
                string json = File.ReadAllText(DATA_PATH);
                dataObj = JsonUtility.FromJson<Data>(json);

                if (dataObj == null) dataObj = new Data();
            }
        }

        private static void SaveData()
        {
            string data = JsonUtility.ToJson(dataObj, true);
            File.WriteAllText(DATA_PATH, data);
        }

        public static string GetString(string key, string defaultValue)
        {
            return DataInstance.GetString(key, defaultValue);
        }

        public static void SetString(string key, string value)
        {
            DataInstance.SetString(key, value);

            SaveData();
        }

        public static void DeleteKey(string key)
        {
            DataInstance.DeleteKey(key);
            SaveData();
        }
    }
}

#endif