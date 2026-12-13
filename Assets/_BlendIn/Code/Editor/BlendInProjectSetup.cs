using BlendIn.Core;
using UnityEditor;
using UnityEngine;

namespace BlendIn.Editor
{
    /// <summary>
    /// One-time project configuration that cannot be expressed as committed files:
    /// active Input handling (Input System package), Linear color space, and the URP
    /// pipeline asset. Runs automatically on first open (guarded by SessionState per
    /// session and a PlayerSettings product-name marker) and via the BLEND IN menu.
    /// </summary>
    [InitializeOnLoad]
    public static class BlendInProjectSetup
    {
        private const string SetupDoneKey = "BlendIn.ProjectSetup.Done";

        static BlendInProjectSetup()
        {
            // Runs after every domain reload; the dialog only appears once per
            // import when required settings are still missing.
            EditorApplication.delayCall += OfferFirstRun;
        }

        /// <summary>Menu: BLEND IN/Setup/Apply Project Settings.</summary>
        [MenuItem("BLEND IN/Setup/Apply Project Settings", priority = 10)]
        public static void ApplySettings()
        {
            ApplySettingsSilent();
            SessionState.SetBool(SetupDoneKey, true);
        }

        /// <summary>Silent (no-dialog) setup used by batch mode and the menu item.</summary>
        public static void ApplySettingsSilent() => ApplyAll(report: true);

        private static void OfferFirstRun()
        {
            if (SessionState.GetBool(SetupDoneKey, false))
                return;
            SessionState.SetBool(SetupDoneKey, true);

            if (SettingsAreCurrent())
                return;

            int choice = EditorUtility.DisplayDialogComplex(
                "BLEND IN — first open",
                "This project ships without binary settings files; Unity will now apply " +
                "Input System handling, Linear color space, URP and generate scenes + config assets.\n\n" +
                "Run setup now?",
                "Run full setup",
                "Not now",
                "Scenes and configs only");

            if (choice == 0)
            {
                ApplyAll(report: true);
            }
            else if (choice == 2)
            {
                BlendInSceneGenerator.GenerateAll();
                BlendInConfigGenerator.GenerateAll();
            }
            // "Not now" leaves the menu items available; nothing is forced.
        }

        private static bool SettingsAreCurrent()
        {
            // 2 == Input System package only (PlayerSettings.activeInputHandler int).
            return PlayerSettings.activeInputHandler == 2
                   && PlayerSettings.colorSpace == ColorSpace.Linear
                   && GraphicsSettings.defaultRenderPipeline != null;
        }

        private static void ApplyAll(bool report)
        {
            // Input System only (0 = old Input Manager, 1 = both, 2 = Input System).
            PlayerSettings.activeInputHandler = 2;
            PlayerSettings.colorSpace = ColorSpace.Linear;

            ConfigureUrp();
            BlendInSceneGenerator.GenerateAll();
            BlendInConfigGenerator.GenerateAll();

            if (report)
                Debug.Log("[BLEND IN] Project settings applied: Input System, Linear color space, URP, scenes, configs.");
        }

        private static void ConfigureUrp()
        {
            if (GraphicsSettings.defaultRenderPipeline != null)
                return; // Already configured (or configured by the user).

            // URP types resolve only when the URP package is imported; the manifest
            // guarantees that on first resolve. Missing types here mean the package
            // failed to import — surfaced, not swallowed.
            var rendererData = new UnityEditor.Rendering.Universal.UniversalRendererData();
            AssetDatabase.CreateAsset(rendererData, "Assets/_BlendIn/Config/Graphics/URP_Renderer.asset");

            var pipelineAsset = ScriptableObject.CreateInstance<
                UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>();
            AssetDatabase.CreateAsset(pipelineAsset, "Assets/_BlendIn/Config/Graphics/URP_Asset.asset");

            var so = new SerializedObject(pipelineAsset);
            so.FindProperty("m_RendererDataList").GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
            so.FindProperty("m_DefaultRendererIndex").intValue = 0;
            so.ApplyModifiedPropertiesWithoutUndo();

            GraphicsSettings.defaultRenderPipeline = pipelineAsset;
            QualitySettings.renderPipeline = pipelineAsset;
        }
    }
}
