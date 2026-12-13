using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlendIn.Core
{
    /// <summary>
    /// Loads scenes asynchronously with real progress (spec section 29: "Не используй
    /// фиктивную загрузку"). Wraps <see cref="SceneManager"/>; the only place in the game
    /// that touches scene management directly.
    /// </summary>
    public sealed class SceneLoadingService : ISceneLoadingService, IInitializableService
    {
        /// <summary>Scene names are validated against this catalog by MapService/EditorBuildSettings.</summary>
        public string Name => nameof(SceneLoadingService);

        /// <inheritdoc />
        public void Initialize()
        {
            // Scene catalogs are validated lazily on load; nothing to prime here yet.
        }

        /// <inheritdoc />
        public async Task<SceneLoadResult> LoadAsync(
            string sceneName,
            IProgress<float> onProgress,
            CancellationToken cancellation)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
                return SceneLoadResult.Fail(sceneName, "Scene name is empty.");
            if (!IsSceneKnown(sceneName))
                return SceneLoadResult.Fail(sceneName, $"Scene '{sceneName}' is not in Build Settings.");

            try
            {
                AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                if (operation == null)
                    return SceneLoadResult.Fail(sceneName, $"Scene '{sceneName}' failed to start loading.");

                while (!operation.isDone)
                {
                    if (cancellation.IsCancellationRequested)
                        return SceneLoadResult.Fail(sceneName, "Load cancelled.");
                    onProgress?.Report(operation.progress);
                    await Task.Yield();
                }

                onProgress?.Report(1f);
                return SceneLoadResult.Ok(sceneName);
            }
            catch (Exception exception)
            {
                // Surfaced, never swallowed: caller decides how to recover.
                return SceneLoadResult.Fail(sceneName, exception.Message);
            }
        }

        /// <summary>True when a scene with this name exists in Build Settings.</summary>
        public bool IsSceneKnown(string sceneName)
        {
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string path = SceneUtility.GetScenePathByBuildIndex(i);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == sceneName)
                    return true;
            }
            return false;
        }
    }
}
