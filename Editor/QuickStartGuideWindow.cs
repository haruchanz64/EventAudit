using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace EventAudit.Editor
{
    /// <summary>
    /// Auto-opening Quick Start Guide shown once when the package is first added to a Unity project,
    /// and always accessible from <c>Tools/Event Auditor/Quick Start Guide</c>.
    /// </summary>
    [InitializeOnLoad]
    public sealed class QuickStartGuideWindow : EditorWindow
    {
        private const string PackageId = "com.haruchanz64.event-auditor";
        private const string PrimaryMenuPath = "Tools/Event Auditor/Unity Event Auditor";
        private static string ShownPrefKey => $"HaruChanZ64.QuickStartShown.{PackageId}.{Application.dataPath.GetHashCode()}";

        static QuickStartGuideWindow()
        {
            if (Application.isBatchMode)
            {
                return;
            }

            if (!EditorPrefs.GetBool(ShownPrefKey, false))
            {
                EditorApplication.delayCall += () =>
                {
                    if (!EditorPrefs.GetBool(ShownPrefKey, false))
                    {
                        EditorPrefs.SetBool(ShownPrefKey, true);
                        OpenWindow();
                    }
                };
            }
        }

        [MenuItem("Tools/Event Auditor/Quick Start Guide", false, 165)]
        public static void OpenWindow()
        {
            var window = GetWindow<QuickStartGuideWindow>(true, "Event Auditor — Quick Start");
            window.minSize = new Vector2(460f, 340f);
            window.maxSize = new Vector2(640f, 520f);
            window.Show();
        }

        private void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingTop = 14;
            root.style.paddingBottom = 14;
            root.style.paddingLeft = 16;
            root.style.paddingRight = 16;

            var title = new Label("Event Auditor — Quick Start Guide");
            title.style.fontSize = 16;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.marginBottom = 4;
            root.Add(title);

            var sub = new Label("Unity Editor scanner for finding, validating, reporting, and cleaning up broken or unused UnityEvent listeners.");
            sub.style.whiteSpace = WhiteSpace.Normal;
            sub.style.marginBottom = 12;
            sub.style.opacity = 0.8f;
            root.Add(sub);

            var scroll = new ScrollView { style = { flexGrow = 1 } };
            string[] steps =
            {
                "1. Open Tools > Event Auditor > Unity Event Auditor.",
                "2. Choose scan scope (Active Scene, All Scenes, Prefabs, or ScriptableObjects) and click Scan.",
                "3. Inspect missing targets, broken method references, and unused listeners.",
                "4. Clean up or navigate directly to offending GameObjects/assets from the audit table."
            };

            for (int i = 0; i < steps.Length; i++)
            {
                var lbl = new Label(steps[i]);
                lbl.style.whiteSpace = WhiteSpace.Normal;
                lbl.style.marginBottom = 8;
                scroll.Add(lbl);
            }

            root.Add(scroll);

            var actions = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 10 } };
            var openPrimary = new Button(() =>
            {
                EditorApplication.ExecuteMenuItem(PrimaryMenuPath);
                Close();
            })
            {
                text = "Open Unity Event Auditor",
                style = { flexGrow = 1, height = 28 }
            };

            var openReadme = new Button(() =>
            {
                TextAsset readme = AssetDatabase.LoadAssetAtPath<TextAsset>($"Packages/{PackageId}/README.md");
                if (readme != null)
                {
                    AssetDatabase.OpenAsset(readme);
                }
            })
            {
                text = "Open README",
                style = { width = 120, height = 28, marginLeft = 6 }
            };

            actions.Add(openPrimary);
            actions.Add(openReadme);
            root.Add(actions);

            var dontShow = new Toggle("Don't show automatically again for this project")
            {
                value = EditorPrefs.GetBool(ShownPrefKey, true),
                style = { marginTop = 8 }
            };
            dontShow.RegisterValueChangedCallback(evt => EditorPrefs.SetBool(ShownPrefKey, evt.newValue));
            root.Add(dontShow);
        }
    }
}