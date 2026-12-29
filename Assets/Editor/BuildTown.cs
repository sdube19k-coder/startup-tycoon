using UnityEngine;
using UnityEditor;

using UnityEditor.Build.Reporting;
using System;
public static class BuildTown{
 public static void Test()=>SimulationTests.Run();
 [MenuItem("Town/Windows")]
 public static void Windows()=>Make(false);
 [MenuItem("Town/Android")]
 public static void Android()=>Make(true);
 static void Make(bool android){
  Test();
  PlayerSettings.companyName="TownStudio";PlayerSettings.productName="Startup Tycoon Week";
  PlayerSettings.defaultScreenWidth=504;PlayerSettings.defaultScreenHeight=896;
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
  PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
  PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.townstudio.startuptycoon.simulationtest");
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Neighborhood.unity",true)};
  AssetDatabase.SaveAssets();
  var result=BuildPipeline.BuildPlayer(new[]{"Assets/Neighborhood.unity"},android?"Build/Sim/StartupTycoon.apk":"Build/Sim/Windows/Startup Tycoon.exe",android?BuildTarget.Android:BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(result.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed");
 }
}
