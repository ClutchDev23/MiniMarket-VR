using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class BuildQuest
{
    [MenuItem("Tools/Minimarket/Build Quest APK")]
    public static void BuildFromMenu()
    {
        Build();
    }

    /// <summary>El mismo APK, pero mide los FPS solo (ver docs/MEDIR_FPS.md).</summary>
    [MenuItem("Tools/Minimarket/Build Quest APK (medir FPS)")]
    public static void BuildMedirFPS()
    {
        Build("MEDIR_FPS");
    }

    /// <summary>Version de PC para la exposicion: se juega con teclado y mouse, sin visor.</summary>
    [MenuItem("Tools/Minimarket/Build PC")]
    public static void BuildPC()
    {
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Escenas,
            locationPathName = "Builds/PC/CajeroXR.exe",
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
        });
        bool ok = report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded;
        Debug.Log("[BuildPC] " + report.summary.result + " errores=" + report.summary.totalErrors);
        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
    }

    static readonly string[] Escenas =
    {
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/MinimarketXR_Full.unity",
        "Assets/Scenes/MinimarketXR_Night.unity",
    };

    static void Build(params string[] defines)
    {
        string outputPath = "Builds/Quest/MiniMarketVR.apk";

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        var options = new BuildPlayerOptions
        {
            scenes = Escenas,
            extraScriptingDefines = defines,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None,
        };

        // Asegurar IL2CPP + ARM64 para Quest.
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        var report = BuildPipeline.BuildPlayer(options);

        // Unity a veces falla la primera vez tras cambiar settings de OpenXR
        // ("Settings found in project but not yet loaded. Please build again").
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.LogWarning("[BuildQuest] Primer intento falló, reintentando...");
            report = BuildPipeline.BuildPlayer(options);
        }

        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.LogError("[BuildQuest] FALLÓ: " + report.summary.result +
                " errores=" + report.summary.totalErrors);
            if (Application.isBatchMode)
                EditorApplication.Exit(1);
            return;
        }

        Debug.Log("[BuildQuest] OK: " + outputPath +
            " tamaño=" + (report.summary.totalSize / (1024 * 1024)) + " MB");
        if (Application.isBatchMode)
            EditorApplication.Exit(0);
    }
}
