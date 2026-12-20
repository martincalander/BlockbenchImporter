using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace MartinCalander.BlockbenchImporter
{
    /// <summary>
    /// Registers a custom asset dependency on the active render pipeline type, so models
    /// reimport with matching shaders after the pipeline or quality level pipeline changes.
    /// </summary>
    [InitializeOnLoad]
#if UNITY_6000_5_OR_NEWER
    // Editor-session state: the registered value, pending refresh and callback outlive Play mode.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class BlockbenchRenderPipelineDependency
    {
        internal const string Name = "MartinCalander.BlockbenchImporter/RenderPipeline";
        private static string registered;
        private static bool refreshPending;

        static BlockbenchRenderPipelineDependency()
        {
            // The static constructor runs once per domain, so this stays single when domain reload is disabled.
            EditorApplication.update -= Poll;
            EditorApplication.update += Poll;
            Register();
        }

        private static void Poll()
        {
            if (Register())
                refreshPending = true;
            // A changed value takes effect on the next refresh. Wait for Play mode, imports and compiles to finish.
            if (!refreshPending || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isUpdating ||
                EditorApplication.isCompiling)
                return;
            refreshPending = false;
            AssetDatabase.Refresh();
        }

        private static bool Register()
        {
            // Hash the same input MaterialBuilder uses to choose shaders, including quality level overrides.
            RenderPipelineAsset asset = GraphicsSettings.currentRenderPipeline;
            string key = asset != null ? asset.GetType().FullName : "BuiltIn";
            if (key == registered)
                return false;
            registered = key;
            AssetDatabase.RegisterCustomDependency(Name, Hash128.Compute(key));
            return true;
        }
    }
}
