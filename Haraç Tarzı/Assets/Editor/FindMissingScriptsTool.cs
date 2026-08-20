#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IdleGame.Editor
{
    public static class FindMissingScriptsTool
    {
        [MenuItem("Idle Game/Find Missing Scripts In Scene")]
        public static void FindInOpenScene()
        {
            var roots = EditorSceneManager.GetActiveScene().GetRootGameObjects();
            var count = 0;

            foreach (var root in roots)
                count += ScanGameObject(root, root.name);

            if (count == 0)
                Debug.Log("Sahnede eksik script bulunamadı.");
            else
                Debug.LogWarning("Toplam " + count + " eksik script bulundu. Console'daki uyarıya tıklayıp objeyi seçin.");
        }

        static int ScanGameObject(GameObject go, string path)
        {
            var count = 0;
            var components = go.GetComponents<Component>();

            for (var i = 0; i < components.Length; i++)
            {
                if (components[i] != null)
                    continue;

                count++;
                Debug.LogWarning("Eksik script: " + path + " (component index " + i + ")", go);
            }

            for (var c = 0; c < go.transform.childCount; c++)
            {
                var child = go.transform.GetChild(c).gameObject;
                count += ScanGameObject(child, path + "/" + child.name);
            }

            return count;
        }
    }
}
#endif
