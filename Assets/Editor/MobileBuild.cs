using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LongReign.EditorTools
{
    public static class MobileBuild
    {
        const string Scene = "Assets/Scenes/Spring1035.unity";
        [MenuItem("Long Reign/Build iOS Xcode project")]
        public static void BuildIOS()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS, BuildTarget.iOS))
                throw new InvalidOperationException("Install iOS Build Support for this Unity editor.");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.companyName = "Elvin Mammadov";
            PlayerSettings.productName = "The Long Reign";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS, "com.elvinmammadov.thelongreign");
            const string path = "Builds/iOS";
            Directory.CreateDirectory(path);
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, locationPathName = path, target = BuildTarget.iOS });
            if (result.summary.result != BuildResult.Succeeded) throw new Exception($"iOS export: {result.summary.result} ({result.summary.totalErrors} errors)");
        }
    }
}
