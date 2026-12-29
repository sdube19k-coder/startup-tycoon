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
  for(int i=0;i<2;i++){s.Apply(10);s.FillAll();s.Apply(2);while(s.Forecast>0)s.Checkout();s.Apply(7);}
  if(s.cash!=168||s.stock!=0||s.sales!=10)throw new Exception("Sales");
  s.Apply(9);s.Apply(9);s.Apply(8);
  if(s.cash!=78||s.level!=1||s.debt!=0)throw new Exception("Upgrade");
  for(int route=0;route<2;route++){
   var w=new RunState();
   for(int i=0;i<4;i++)if(route==0){for(int j=0;j<=4;j++)w.Apply(j);}else{w.route=true;w.Apply(14);}
   w.Apply(5);w.Apply(6);
   for(int i=0;i<2;i++){w.Apply(10);w.FillAll();w.Apply(2);while(w.Forecast>0)w.Checkout();w.Apply(7);}
   if(w.sales!=10||w.total!=68||w.day!=7)throw new Exception("Week "+w.sales+" "+w.total);
   for(int j=0;j<=4;j++)w.Apply(j);
   if(!w.won)throw new Exception("Week objective");
   w.Apply(11);w.Apply(16);
   w.lastUtc=DateTime.UtcNow.AddHours(-12).Ticks;
   long now=DateTime.UtcNow.Ticks;
   if(w.Offline(now)==""||w.Offline(now)!="")throw new Exception("Offline settlement");
  }
  var loss=new RunState(){leased=true,cash=100};loss.Apply(6);
  loss.Apply(10);loss.Apply(2);while(loss.Forecast>0)loss.Checkout();loss.Apply(7);
  if(loss.cash!=-6||loss.profit!=-6||loss.stock!=10||loss.gross!=0)throw new Exception("Empty shelves");
  loss.Apply(10);loss.FillAll();for(int i=0;i<5;i++)loss.tags[i]=100;
  loss.Apply(2);while(loss.Forecast>0)loss.Checkout();loss.Apply(7);
  if(loss.stock!=10||loss.cash!=-12||loss.missed!=5)throw new Exception("Overpricing");
  for(int i=0;i<5;i++)loss.tags[i]=RunState.Cost[i]-1;
  loss.Apply(10);loss.Apply(2);while(loss.Forecast>0)loss.Checkout();loss.Apply(7);
  if(loss.profit!=-11||loss.stock!=5||loss.cogs!=50)throw new Exception("Clearance");
  Debug.Log("Retail tests passed: empty shelves, excessive prices, below-cost sales");
  for(int id=30;id<=32;id++){
   var worker=new RunState(){activity=id,jobCount=3,jobErrors=1,leased=true};
   worker.Apply(id);worker.Apply(id);
   if(worker.cash!=100+new[]{60,65,75}[id-30]-5-6||worker.day!=2||worker.profit!=-6)throw new Exception("Contract pay");
  }
  var v=new RunState(){cash=500};
  v.Venture(0);v.Venture(9,5);v.Venture(2,0);v.Venture(3);
  if(v.delivered!=1||v.cash!=488||v.softwareNet!=73||v.spent[5]!=91)throw new Exception("Studio");
  v.Venture(1);v.Venture(4,1);v.Venture(5,1);
  if(v.tradeNet!=-2||v.lots[1]!=0||v.cash!=436||v.CustomerCount!=2)throw new Exception("Trade");
  v.Venture(7);for(int i=0;i<3;i++)v.Venture(6);
  if(v.cash!=444||v.historyCount!=5||v.returns!=8)throw new Exception("Investment");
  Debug.Log("Studio, trading, CRM and investment tests passed");
  RunState.testPath=System.IO.Path.Combine(System.IO.Path.GetTempPath(),Guid.NewGuid()+".json");
  try{
   var q=new RunState(){cash=137};q.Save();q.cash=200;q.Save();
   if(RunState.Load().cash!=200)throw new Exception("Save mismatch");
   System.IO.File.WriteAllText(RunState.PathName,"{}");
   if(RunState.Load().cash!=137)throw new Exception("Backup");
   var mid=new RunState(){leased=true};mid.Apply(6);mid.Apply(10);mid.FillAll();mid.Apply(2);mid.Checkout();mid.Save();
   var resumed=RunState.Load();
   if(resumed.ShelfCount!=9||resumed.served!=1||resumed.stock!=9)throw new Exception("Checkout recovery");
   while(resumed.Forecast>0)resumed.Checkout();resumed.Apply(7);
   if(resumed.total!=34||resumed.stock!=5||resumed.cash!=84)throw new Exception("Duplicate checkout");
   Debug.Log("Checkout restore and job pay tests passed");
  }finally{System.IO.File.Delete(RunState.PathName);System.IO.File.Delete(RunState.PathName+".bak");RunState.testPath=null;}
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
  PlayerSettings.companyName="TownStudio";PlayerSettings.productName="Startup Tycoon Week";
  PlayerSettings.defaultScreenWidth=504;PlayerSettings.defaultScreenHeight=896;
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
  PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
  PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,android?"com.townstudio.startuptycoon.weektest":"com.townstudio.startuptycoon");
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Neighborhood.unity",true)};
  AssetDatabase.SaveAssets();
  var result=BuildPipeline.BuildPlayer(new[]{"Assets/Neighborhood.unity"},android?"Build/StudioWeek/StartupTycoon.apk":"Build/StudioWeek/Windows/Startup Tycoon.exe",android?BuildTarget.Android:BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(result.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed");
 }
}






