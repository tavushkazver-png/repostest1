using System;
using System.Collections.Generic;
using System.IO;
using BlendIn.Bootstrap;
using BlendIn.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BlendIn.Editor
{
    /// <summary>
    /// Generates every scene listed in <see cref="SceneNames"/> plus the Build Settings
    /// list. Scenes are created from code (no hand-authored YAML), so opening this
    /// project in Unity 6 and running the menu once yields a playable skeleton:
    /// Bootstrap holds the GameBootstrap wiring; all other scenes hold a scene marker
    /// camera + light placeholder replaced by real level work in Phases 2–4.
    /// </summary>
    public static class BlendInSceneGenerator
    {
        private const string ScenesFolder = "Assets/_BlendIn/Scenes";

        /// <summary>Menu: BLEND IN/Generate/Scenes and Build Settings.</summary>
        [MenuItem("BLEND IN/Generate/Scenes and Build Settings", priority = 0)]
        public static void GenerateAll()
        {
            EnsureFolder(ScenesFolder);

            foreach (string sceneName in SceneNames.All)
                GenerateScene(sceneName);

            SetBuildScenes();
            AssetDatabase.SaveAssets();
            Debug.Log($"[BLEND IN] Generated {SceneNames.All.Length} scenes in {ScenesFolder} and configured Build Settings.");
        }

        /// <summary>Creates one scene if missing, or regenerates it when forced.</summary>
        public static void GenerateScene(string sceneName)
        {
            string path = $"{ScenesFolder}/{sceneName}.unity";
            if (File.Exists(path))
            {
                // Idempotent: existing scenes are left alone so designer edits survive.
                return;
            }

            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Shared root keeps generated scenes tidy.
            GameObject root = new GameObject($"[{sceneName}]");
            root.isStatic = true;

            // Placeholder ground plane so scenes are not pitch black on play.
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground_Placeholder";
            ground.transform.localScale = new Vector3(10f, 1f, 10f);
            ground.transform.SetParent(root.transform, false);

            // Lighting + camera placeholders (replaced by real level work Phases 2–4).
            GameObject lightGo = new GameObject("Directional Light_Placeholder");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            lightGo.transform.SetParent(root.transform, false);

            GameObject cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.AddComponent<Camera>();
            cameraGo.AddComponent<AudioListener>();
            cameraGo.transform.position = new Vector3(0f, 8f, -12f);
            cameraGo.transform.rotation = Quaternion.Euler(30f, 0f, 0f);
            cameraGo.transform.SetParent(root.transform, false);

            if (sceneName == SceneNames.Bootstrap)
            {
                var bootstrap = new GameObject(nameof(GameBootstrap));
                bootstrap.AddComponent<GameBootstrap>();
            }

            EditorSceneManager.SaveScene(scene, path);
        }

        /// <summary>Writes the canonical scene order into EditorBuildSettings.</summary>
        public static void SetBuildScenes()
        {
            var buildScenes = new List<EditorBuildSettingsScene>();
            foreach (string sceneName in SceneNames.All)
                buildScenes.Add(new EditorBuildSettingsScene($"{ScenesFolder}/{sceneName}.unity", true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
