#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using Dreamy.Feedback;
using Dreamy.Template.Demo;
using Dreamy.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Dreamy.Template.Tests
{
    public sealed class FoundationPanelRegressionTests
    {
        private const string RatePath = "Assets/Samples/Dreamy Settings/0.2.0/Settings Feature/Prefabs/RateUsPanel.prefab";
        private const string HostPath = "Assets/Samples/Dreamy Feedback/0.3.0/Basic Feedback/Generated/Rigs/GameFeedbackRig.prefab";

        [Test]
        public void RateUsKey_ResolvesToExistingPrefabWithValidControls()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            Assert.That(settings, Is.Not.Null);
            var entries = settings.groups.Where(g => g != null).SelectMany(g => g.entries)
                .Where(e => e.address == Address.RateUsPanel).ToArray();
            Assert.That(entries.Length, Is.EqualTo(1));
            Assert.That(entries[0].AssetPath, Is.EqualTo(RatePath));
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RatePath);
            var panel = prefab.GetComponent<UIPanel>();
            Assert.That(panel, Is.Not.Null);
            var serialized = new SerializedObject(panel);
            Assert.That(serialized.FindProperty("starButtons").arraySize, Is.EqualTo(5));
            for (int i = 0; i < 5; i++) Assert.That(serialized.FindProperty("starButtons").GetArrayElementAtIndex(i).objectReferenceValue, Is.Not.Null);
            Assert.That(serialized.FindProperty("rateButton").objectReferenceValue, Is.Not.Null);
            Assert.That(serialized.FindProperty("closeButton").objectReferenceValue, Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator RateUsLoadAndFeedbackButton_WorkWithProductionRig()
        {
            yield return new EnterPlayMode();
            AsyncOperationHandle<GameObject> handle = default;
            GameObject rating = null, rig = null, demo = null, panelObject = null;
            FeedbackHost previousHost = null;
            var hostField = typeof(GameInstaller).GetField("<Feedback>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic);
            try
            {
                handle = Addressables.LoadAssetAsync<GameObject>(Address.RateUsPanel);
                yield return handle;
                Assert.That(handle.Status, Is.EqualTo(AsyncOperationStatus.Succeeded));
                rating = Object.Instantiate(handle.Result);
                var ratingPanel = rating.GetComponent<UIPanel>();
                Assert.That(ratingPanel, Is.Not.Null);
                // Stars exercise Awake/OnEnable listener wiring without opening the platform store.
                var stars = (Button[])ratingPanel.GetType().GetField("starButtons", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(ratingPanel);
                stars[3].onClick.Invoke();
                rating.SetActive(false);
                rating.SetActive(true);
                stars[1].onClick.Invoke();

                rig = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(HostPath));
                var host = rig.GetComponent<FeedbackHost>();
                host.Initialize();
                Assert.That(host.IsInitialized, Is.True);
                Assert.That(rig.GetComponent("FeedbackSampleDefinitions"), Is.Null, "Production rig deliberately has no demo definitions component.");
                previousHost = (FeedbackHost)hostField.GetValue(null);
                hostField.SetValue(null, host);
                demo = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Demo/FoundationDemo.prefab"));
                var feature = demo.GetComponentInChildren<FoundationFeatureDemos>(true);
                // Avoid starting unrelated gameplay services: exercise the real Foundation button binding directly.
                demo.SetActive(false);
                panelObject = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Panel/FoundationDemoPanel.prefab"));
                var panel = panelObject.GetComponent<FoundationDemoPanel>();
                typeof(FoundationFeatureDemos).GetMethod("Bind", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(feature, new object[] { panel });
                var feedbackButton = (Button)typeof(FoundationDemoPanel).GetField("openFeedbackButton", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(panel);
                Assert.That(new SerializedObject(feature).FindProperty("buttonFeedback").objectReferenceValue, Is.Not.Null);
                feedbackButton.onClick.Invoke();
                feedbackButton.onClick.Invoke();
                yield return null;
                host.StopAll();
            }
            finally
            {
                hostField.SetValue(null, previousHost);
                if (demo != null) Object.DestroyImmediate(demo);
                if (panelObject != null) Object.DestroyImmediate(panelObject);
                if (rig != null) Object.DestroyImmediate(rig);
                if (rating != null) Object.DestroyImmediate(rating);
                if (handle.IsValid()) Addressables.Release(handle);
            }
            yield return new ExitPlayMode();
        }
    }
}
#endif
