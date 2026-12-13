using UnityEditor;
using UnityEngine;

namespace BlendIn.Editor
{
    /// <summary>
    /// Batch-mode preparation for CI builds and test runs: applies player settings,
    /// generates scenes, Build Settings and config assets. No dialogs — safe under
    /// -batchmode. Idempotent; safe to run before every build.
    /// </summary>
    public static class CiPipeline
    {
        /// <summary>executeMethod: BlendIn.Editor.CiPipeline.Prepare.</summary>
        public static void Prepare()
        {
            BlendInProjectSetup.ApplySettingsSilent();
            Debug.Log("[BLEND IN] CI prepare complete.");
        }
    }
}
