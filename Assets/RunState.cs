using System;
using System.IO;
using UnityEngine;

[Serializable]
public partial class RunState {
 public static void LoadRules(){
  var file=Resources.Load<TextAsset>("Economy");
  if(file)rules=JsonUtility.FromJson<Rules>(file.text);
 }
 public int version=1,cash=100,day=1,phase,stock,level,debt,due,sales,shifts;
 public bool leased;
 public float x=512,y=675;
 public bool Inside=>phase>=1&&phase<=7;
 string Legacy(int action){
  switch(action){
   case 0:
    if(Inside)return "";
    phase=1;x=360;y=905;break;
   case 1:case 2:case 3:
    if(phase!=action)return "";
    phase++;break;
  }
  return "";
 }
 public static string testPath;
 public static string PathName=>testPath??Path.Combine(Application.persistentDataPath,"town-v2.json");
 [Serializable] class Envelope {public string data,check;}
 static T WithFileRetry<T>(Func<T> action){
  for(int attempt=0;;attempt++){
   try{return action();}
   catch(IOException e) when(attempt<5&&((e.HResult&65535)==32||(e.HResult&65535)==33)){
    System.Threading.Thread.Sleep(10<<attempt);
   }
  }
 }
 static RunState Read(string path){
  if(!File.Exists(path))return null;
  var raw=WithFileRetry(()=>File.ReadAllText(path));
  try{
   var e=JsonUtility.FromJson<Envelope>(raw);
   if(Hash128.Compute(e.data).ToString()!=e.check)return null;
   var s=new RunState();JsonUtility.FromJsonOverwrite(e.data,s);
   if(s.version==1)s.sim=null;
   if(s.sim!=null&&s.sim.buildStage==7&&s.backlog.Count==0&&s.activeInvoice==0)s.activeInvoice=s.sim.ar[2];
   if((s.version==1||s.version==2)&&s.stock<=10000&&s.day>=1&&s.level>=0&&s.level<=3&&s.debt>=0&&s.stock>=0&&s.phase>=0&&s.phase<=7){if(s.version==2&&s.sim==null)return null;s.Init();if(s.Balanced()&&s.sim.minute>=rules.dayStart&&s.sim.minute<rules.dayEnd)return s;}
  }catch(Exception){}
  return null;
 }
 public static RunState Load(){
  var p=PathName;
  var state=Read(p+".tmp")??Read(p)??Read(p+".bak");
  if(state==null&&testPath==null){
   string legacy=Path.Combine(Application.persistentDataPath,"town-v1.json");
   state=Read(legacy)??Read(legacy+".bak");
  }
  state??=new RunState();state.Init();return state;
 }
 public void Save(){ if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-townTest")>=0)return;
  Init();if(!Balanced())throw new IOException("Account imbalance");
  if(testPath==null)lastUtc=Math.Max(lastUtc,DateTime.UtcNow.Ticks);
  string p=PathName,d=JsonUtility.ToJson(this);
  File.WriteAllText(p+".tmp",JsonUtility.ToJson(new Envelope{data=d,check=Hash128.Compute(d).ToString()}));
  if(Read(p+".tmp")==null)throw new IOException("Invalid save");
  if(File.Exists(p)){
   if(Read(p)!=null)WithFileRetry(()=>{File.Replace(p+".tmp",p,p+".bak");return true;});
   else {File.Move(p,p+".invalid-"+Guid.NewGuid().ToString("N"));File.Move(p+".tmp",p);}
  }else File.Move(p+".tmp",p);
 }
}
