using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace WarsOfTheNomads.EditorTools
{
    public static class MobileBuild
    {
        const string Scene = "Assets/WarsOfTheNomads/Campaign/Scenes/Spring1035.unity";
        [MenuItem("Wars of the Nomads/Build iOS Xcode project")]
        public static void BuildIOS() => Build(BuildTarget.iOS, "Builds/iOS");

        [MenuItem("Wars of the Nomads/Build Android test APK")]
        public static void BuildAndroid()
        {
            var previous = EditorUserBuildSettings.buildAppBundle;
            try
            {
                EditorUserBuildSettings.buildAppBundle = false;
                Build(BuildTarget.Android, "Builds/Android/WarsOfTheNomadsSeljuks.apk");
            }
            finally { EditorUserBuildSettings.buildAppBundle = previous; }
        }

        static void Build(BuildTarget target, string output)
        {
            var group = BuildPipeline.GetBuildTargetGroup(target);
            if (!BuildPipeline.IsBuildTargetSupported(group, target))
                throw new InvalidOperationException($"Install {target} Build Support for this editor.");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.companyName = "Elvin Mammadov";
            PlayerSettings.productName = "Wars of the Nomads: Seljuks";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.FromBuildTargetGroup(group), "com.elvinmammadov.warsofthenomads");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, locationPathName = output, target = target });
            if (result.summary.result != BuildResult.Succeeded) throw new Exception($"{target} build: {result.summary.result} ({result.summary.totalErrors} errors)");
        }
    }
}
