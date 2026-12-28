using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System;
public static class BuildTown{
 public static void Test(){
  var s=new RunState();
  for(int i=0;i<4;i++)for(int j=0;j<=4;j++)s.Apply(j);
  if(s.cash!=300||s.day!=5||s.Inside)throw new Exception("Wages");
  s.Apply(4);s.Apply(5);s.Apply(6);
  if(s.cash!=0||s.stock!=10)throw new Exception("Inventory");
  for(int i=0;i<5;i++)s.Apply(7);
  if(s.cash!=180||s.stock!=0||s.sales!=10)throw new Exception("Sales");
  s.Apply(9);s.Apply(9);s.Apply(8);
  if(s.cash!=90||s.level!=1||s.debt!=0)throw new Exception("Upgrade");
  Debug.Log("Town tests passed");
 }
 [MenuItem("Town/Windows")]
 public static void Windows()=>Make(false);
 [MenuItem("Town/Android")]
 public static void Android()=>Make(true);
 static void Make(bool android){
  Test();
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var cam=new GameObject("Neighborhood").AddComponent<Camera>();
  cam.orthographic=true;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;
  cam.gameObject.AddComponent<Town>();
  EditorSceneManager.SaveScene(scene,"Assets/Neighborhood.unity");
  PlayerSettings.companyName="TownStudio";PlayerSettings.productName="Startup Tycoon";
  PlayerSettings.defaultScreenWidth=504;PlayerSettings.defaultScreenHeight=896;
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
  PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
  PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.townstudio.startuptycoon");
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Neighborhood.unity",true)};
  AssetDatabase.SaveAssets();
  var result=BuildPipeline.BuildPlayer(new[]{"Assets/Neighborhood.unity"},android?"Build/Quarter/StartupTycoon.apk":"Build/Quarter/Windows/Startup Tycoon.exe",android?BuildTarget.Android:BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(result.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed");
 }
}
