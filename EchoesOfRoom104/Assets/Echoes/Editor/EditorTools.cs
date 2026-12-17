using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Echoes.EditorTools
{
    /// <summary>Мелкие помощники для editor-скриптов: запись приватных [SerializeField] полей и папки.</summary>
    public static class EditorTools
    {
        /// <summary>Записать значение в [SerializeField]-поле компонента (как если бы его ввели в Inspector).</summary>
        public static T With<T>(this T target, string field, object value) where T : Object
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"[Builder] Field '{field}' not found on {target.GetType().Name}");
                return target;
            }

            if (value == null)
            {
                if (property.propertyType == SerializedPropertyType.ObjectReference) property.objectReferenceValue = null;
                else property.stringValue = "";
            }
            else if (value is string) property.stringValue = (string)value;
            else if (value is string[])
            {
                var texts = (string[])value;
                property.arraySize = texts.Length;
                for (int i = 0; i < texts.Length; i++) property.GetArrayElementAtIndex(i).stringValue = texts[i];
            }
            else if (value is Object[])
            {
                var objects = (Object[])value;
                property.arraySize = objects.Length;
                for (int i = 0; i < objects.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = objects[i];
            }
            else if (value is Object) property.objectReferenceValue = (Object)value;
            else if (value is Enum) property.enumValueIndex = Convert.ToInt32(value);
            else if (value is float) property.floatValue = (float)value;
            else if (value is int) property.intValue = (int)value;
            else if (value is bool) property.boolValue = (bool)value;
            else if (value is Vector2) property.vector2Value = (Vector2)value;
            else Debug.LogError($"[Builder] Unsupported value for '{field}'");

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return target;
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }
    }
}
