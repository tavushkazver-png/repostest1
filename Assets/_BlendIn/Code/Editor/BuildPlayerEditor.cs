using UnityEditor;
using UnityEditor.Build.Reporting;

namespace BlendIn.Editor
{
    /// <summary>
    /// Batch-mode build entry points (spec section 44), invoked by the repo-root shell
    /// scripts with -executeMethod. Requires scenes in Build Settings — run the scene
    /// generator first (the setup flow does this automatically).
    /// </summary>
    public static class BuildPlayerEditor
    {
        private const string OutputRoot = "Builds";

        /// <summary>Builds the Linux x86_64 client. executeMethod: BlendIn.Editor.BuildPlayerEditor.BuildLinux.</summary>
        public static void BuildLinux() =>
            Build(BuildTarget.StandaloneLinux64, $"{OutputRoot}/Linux/BLEND_IN.x86_64");

        /// <summary>Builds the Windows x86_64 client. executeMethod: BlendIn.Editor.BuildPlayerEditor.BuildWindows.</summary>
        public static void BuildWindows() =>
            Build(BuildTarget.StandaloneWindows64, $"{OutputRoot}/Windows/BLEND_IN.exe");

        /// <summary>
        /// Builds the Linux dedicated server (server build target requires the
        /// "Linux Server" build module installed with Unity — the scripts fail honestly
        /// when the module is missing).
        /// </summary>
        public static void BuildDedicatedServer() =>
            Build(BuildTarget.StandaloneLinux64, $"{OutputRoot}/DedicatedServer/Linux/BLEND_IN_Server.x86_64",
                subtarget: Subtarget.Server);

        private static void Build(BuildTarget target, string outputPath, Subtarget subtarget = Subtarget.Player)
        {
            if (EditorBuildSettings.scenes.Length == 0)
                throw new System.InvalidOperationException(
                    "No scenes in Build Settings. Run BLEND IN/Setup/Apply Project Settings first.");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
                target = target,
                subtarget = subtarget,
                locationPathName = outputPath,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.InvalidOperationException(
                    $"Build failed: {report.summary.result}, errors: {report.summary.totalErrors}. " +
                    "Check Editor.log for details.");
            UnityEngine.Debug.Log($"[BLEND IN] Build succeeded: {report.summary.outputPath} " +
                                  $"({report.summary.totalSize / (1024 * 1024)} MB)");
        }
    }
}
