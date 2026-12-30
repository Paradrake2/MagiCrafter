using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

// Temporary test launcher; removed after this verification run.
public static class RunStatValueTestsOnce
{
    [InitializeOnLoadMethod]
    private static void Schedule()
    {
        EditorApplication.delayCall += Run;
    }

    private static void Run()
    {
        const string requestPath = "Temp/StatValueTests.request";
        if (!File.Exists(requestPath) || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }
        File.Delete(requestPath);
        var api = ScriptableObject.CreateInstance<TestRunnerApi>();
        api.RegisterCallbacks(new Results());
        api.Execute(new ExecutionSettings(new Filter
        {
            testMode = TestMode.EditMode,
            groupNames = new[] { "^StatCollectionTests\\." }
        }) { runSynchronously = true });
        Object.DestroyImmediate(api);
    }

    private sealed class Results : ICallbacks
    {
        public void RunStarted(ITestAdaptor tests) { }
        public void TestStarted(ITestAdaptor test) { }
        public void TestFinished(ITestResultAdaptor result) { }
        public void RunFinished(ITestResultAdaptor result)
        {
            TestRunnerApi.SaveResultToFile(result, "Temp/StatValueTests.xml");
            File.WriteAllText("Temp/StatValueTests.summary",
                $"Passed: {result.PassCount}; Failed: {result.FailCount}; Skipped: {result.SkipCount}");
        }
    }
}
