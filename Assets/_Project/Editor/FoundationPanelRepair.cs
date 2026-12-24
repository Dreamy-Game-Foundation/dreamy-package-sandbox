using System;
using Dreamy.Template.Demo;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace Dreamy.Template.Editor
{
    /// <summary>Repairs only the Rate Us address and Foundation's feedback definition binding.</summary>
    public static class FoundationPanelRepair
    {
        public const string RateUsPath = "Assets/Samples/Dreamy Settings/0.2.0/Settings Feature/Prefabs/RateUsPanel.prefab";
        public const string DemoPath = "Assets/_Project/Prefabs/Demo/FoundationDemo.prefab";
        public const string FeedbackPath = "Assets/Samples/Dreamy Feedback/0.3.0/Basic Feedback/Generated/Definitions/UI/ButtonClick.asset";

        [MenuItem("Dreamy/Foundation/Repair Rate Us and Feedback Bindings")]
        public static void Repair()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null || settings.DefaultGroup == null) throw new InvalidOperationException("Addressables settings/default group missing.");
            if (AssetDatabase.LoadAssetAtPath<GameObject>(RateUsPath) == null) throw new InvalidOperationException("Rate Us sample prefab missing.");
            var definition = AssetDatabase.LoadMainAssetAtPath(FeedbackPath);
            if (definition == null) throw new InvalidOperationException("ButtonClick feedback definition missing.");
            foreach (var group in settings.groups)
                if (group != null)
                    foreach (var entry in group.entries)
                        if (entry.address == Address.RateUsPanel && entry.guid != AssetDatabase.AssetPathToGUID(RateUsPath))
                            throw new InvalidOperationException("Rate Us key is already assigned to another asset.");
            var rateEntry = settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(RateUsPath), settings.DefaultGroup);
            rateEntry.SetAddress(Address.RateUsPanel);
            EditorUtility.SetDirty(settings.DefaultGroup);
            EditorUtility.SetDirty(settings);
            var root = PrefabUtility.LoadPrefabContents(DemoPath);
            try
            {
                var demos = root.GetComponentInChildren<FoundationFeatureDemos>(true);
                if (demos == null) throw new InvalidOperationException("Foundation feature demo component missing.");
                var serialized = new SerializedObject(demos);
                serialized.FindProperty("buttonFeedback").objectReferenceValue = definition;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, DemoPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            AssetDatabase.SaveAssets();
            Debug.Log("Foundation repaired: Rate Us Addressables key and explicit ButtonClick feedback definition.");
        }
    }
}
