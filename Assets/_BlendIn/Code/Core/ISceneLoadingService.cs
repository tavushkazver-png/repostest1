using System;
using System.Threading;

namespace BlendIn.Core
{
    /// <summary>Result of an asynchronous scene load.</summary>
    public readonly struct SceneLoadResult
    {
        public SceneLoadResult(bool success, string sceneName, string error)
        {
            Success = success;
            SceneName = sceneName;
            Error = error;
        }

        public bool Success { get; }
        public string SceneName { get; }
        public string Error { get; }

        public static SceneLoadResult Ok(string sceneName) => new SceneLoadResult(true, sceneName, string.Empty);
        public static SceneLoadResult Fail(string sceneName, string error) => new SceneLoadResult(false, sceneName, error);
    }

    /// <summary>
    /// Contract for loading scenes with progress reporting (spec section 40:
    /// SceneLoadingService; spec section 29 forbids fake loading screens).
    /// </summary>
    public interface ISceneLoadingService : IService
    {
        /// <summary>
        /// Loads <paramref name="sceneName"/> in single mode, reporting 0–1 progress through
        /// <paramref name="onProgress"/> on the main thread.
        /// </summary>
        System.Threading.Tasks.Task<SceneLoadResult> LoadAsync(
            string sceneName,
            IProgress<float> onProgress,
            CancellationToken cancellation);
    }
}
