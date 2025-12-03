#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

// Batch updates prefab assets containing B_TowerExpression components to set
// the `towerInformationDisplayScale` serialized field to (0.5, 0.5, 0.5).
public static class SetTowerInfoScaleOnPrefabs
{
    [MenuItem("Tools/Set Tower Info Display Scale On Prefabs")]
    public static void SetScaleOnPrefabs()
    {
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        int updated = 0;

        for (int i = 0; i < prefabGuids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(prefabGuids[i]);
            if (string.IsNullOrEmpty(path))
                continue;

            // Load prefab for editing in isolation
            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(path);
            if (prefabRoot == null)
                continue;

            var comps = prefabRoot.GetComponentsInChildren<MonoBehaviour>(true);
            bool changed = false;

            foreach (var mb in comps)
            {
                if (mb == null)
                    continue;

                // Compare type name instead of direct type to avoid compile-time dependency issues
                if (mb.GetType().Name == "B_TowerExpression")
                {
                    SerializedObject so = new SerializedObject(mb);
                    var prop = so.FindProperty("towerInformationDisplayScale");
                    if (prop != null)
                    {
                        prop.vector3Value = new Vector3(0.5f, 0.5f, 0.5f);
                        so.ApplyModifiedProperties();
                        changed = true;
                    }
                }
            }

            if (changed)
            {
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
                updated++;
            }

            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        Debug.Log($"Set tower information display scale on {updated} prefabs.");
    }
}
#endif
