using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Editor utility to copy the protected serialized field `towerRemoveProgressBarPrefab`
// from a selected B_TowerMaterialExpression instance to all other instances in
// open scenes and to prefab assets in the project.
public static class CopyTowerRemoveProgressBarPrefab
{
    [MenuItem("Tools/Copy TowerRemoveProgressBarPrefab/Copy From Selected To All...")]
    public static void CopyFromSelectedToAllMenu()
    {
        GameObject sel = Selection.activeGameObject;
        if (sel == null)
        {
            EditorUtility.DisplayDialog("Copy TowerRemoveProgressBarPrefab", "Please select a GameObject in the Hierarchy that has a B_TowerMaterialExpression component.", "OK");
            return;
        }

        var sourceComp = sel.GetComponent<B_TowerMaterialExpression>();
        if (sourceComp == null)
        {
            EditorUtility.DisplayDialog("Copy TowerRemoveProgressBarPrefab", "Selected GameObject does not have a B_TowerMaterialExpression component.", "OK");
            return;
        }

        GameObject sourceRef = sourceComp.TowerRemoveProgressBarPrefab;

        if (sourceRef == null)
        {
            bool cont = EditorUtility.DisplayDialog("Source reference is null", "The selected component's `towerRemoveProgressBarPrefab` is null. Do you want to continue and set targets to null?","Continue","Cancel");
            if (!cont) return;
        }

        int choice = EditorUtility.DisplayDialogComplex("Copy Mode",
            "Choose how to apply the source reference to targets:\n\nOverwrite All: replace existing references.\nSkip Existing: only set when target is empty/null.\nCancel: abort.",
            "Overwrite All",
            "Skip Existing",
            "Cancel");

        if (choice == 2) // Cancel
            return;

        bool overwrite = (choice == 0);

        int changedCount = 0;

        // Update scene instances in all open scenes
        for (int si = 0; si < SceneManager.sceneCount; si++)
        {
            Scene scene = SceneManager.GetSceneAt(si);
            if (!scene.isLoaded) continue;

            var roots = scene.GetRootGameObjects();
            foreach (var root in roots)
            {
                var comps = root.GetComponentsInChildren<B_TowerMaterialExpression>(true);
                foreach (var comp in comps)
                {
                    if (comp == sourceComp) continue; // skip source

                    SerializedObject so = new SerializedObject(comp);
                    var prop = so.FindProperty("towerRemoveProgressBarPrefab");
                    if (prop == null) continue;

                    if (!overwrite && prop.objectReferenceValue != null)
                        continue;

                    Undo.RecordObject(comp, "Copy towerRemoveProgressBarPrefab");
                    prop.objectReferenceValue = sourceRef;
                    so.ApplyModifiedProperties();
                    EditorUtility.SetDirty(comp);
                    changedCount++;
                    EditorSceneManager.MarkSceneDirty(scene);
                }
            }
        }

        // Update prefab assets across project
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
        int prefabChanges = 0;
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            GameObject root = null;
            try
            {
                root = PrefabUtility.LoadPrefabContents(path);
            }
            catch
            {
                continue;
            }

            bool assetModified = false;
            var comps = root.GetComponentsInChildren<B_TowerMaterialExpression>(true);
            foreach (var comp in comps)
            {
                SerializedObject so = new SerializedObject(comp);
                var prop = so.FindProperty("towerRemoveProgressBarPrefab");
                if (prop == null) continue;

                if (!overwrite && prop.objectReferenceValue != null)
                    continue;

                prop.objectReferenceValue = sourceRef;
                so.ApplyModifiedProperties();
                assetModified = true;
            }

            if (assetModified)
            {
                PrefabUtility.SaveAsPrefabAsset(root, path);
                prefabChanges++;
            }

            PrefabUtility.UnloadPrefabContents(root);
        }

        changedCount += prefabChanges;

        EditorUtility.DisplayDialog("Copy Complete", $"Updated {changedCount} B_TowerMaterialExpression targets ({prefabChanges} prefab assets modified).", "OK");
    }
}
