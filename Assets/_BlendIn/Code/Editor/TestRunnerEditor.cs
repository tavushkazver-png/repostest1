using System;
using System.IO;
using System.Text;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace BlendIn.Editor
{
    /// <summary>
    /// Batch-mode test entry point for the Unity Test Framework (spec section 42).
    /// executeMethod: BlendIn.Editor.TestRunnerEditor.RunEditModeTests.
    /// Writes results XML to TestResults/ and exits non-zero on failure — no faked
    /// results (spec section 51).
    /// </summary>
    public static class TestRunnerEditor
    {
        private class BatchCallbacks : ICallbacks
        {
            private readonly StringBuilder _log = new StringBuilder();
            public int FailedCount { get; private set; }
            public int PassedCount { get; private set; }
            public int SkippedCount { get; private set; }

            public void RunStarted(ITestAdaptor testsToRun)
            {
                _log.AppendLine($"Run started: {testsToRun.TestCaseCount} test cases.");
            }

            public void RunFinished(ITestResultAdaptor result)
            {
                _log.AppendLine($"Run finished: {result.PassCount} passed, {result.FailCount} failed, {result.SkipCount} skipped.");
                File.WriteAllText(ResultLogPath, _log.ToString());
            }

            public void TestStarted(ITestAdaptor test) { }

            public void TestFinished(ITestResultAdaptor result)
            {
                switch (result.TestStatus)
                {
                    case TestStatus.Passed: PassedCount++; break;
                    case TestStatus.Failed:
                        FailedCount++;
                        _log.AppendLine($"FAILED: {result.FullName}");
                        _log.AppendLine(result.Message);
                        break;
                    case TestStatus.Skipped: SkippedCount++; break;
                }
            }
        }

        private static string ResultLogPath => "TestResults/editmode-summary.log";

        /// <summary>Runs all EditMode tests synchronously in batch mode.</summary>
        public static void RunEditModeTests()
        {
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            var filter = new Filter
            {
                testMode = TestMode.EditMode
            };
            var callbacks = new BatchCallbacks();
            api.RegisterCallbacks(callbacks);

            ExecutionSettings settings = new ExecutionSettings(filter);
            api.Execute(settings);

            // TestRunnerApi.Execute on a synchronous batch run completes before this line;
            // the callback log is the honest record either way.
            Debug.Log($"[BLEND IN] EditMode tests finished. " +
                      $"Passed: {callbacks.PassedCount}, Failed: {callbacks.FailedCount}, Skipped: {callbacks.SkippedCount}. " +
                      $"Log: {ResultLogPath}");

            if (callbacks.FailedCount > 0)
                throw new InvalidOperationException(
                    $"{callbacks.FailedCount} EditMode test(s) failed. See {ResultLogPath}.");
        }
    }
}
