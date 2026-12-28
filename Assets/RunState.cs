using System;
using System.IO;
using UnityEngine;

[Serializable]
public class RunState {
 public int version=1,cash=100,day=1,phase,stock,level,debt,due,sales,shifts;
 public bool leased;
 public float x=512,y=675;
 public bool Inside=>phase>=1&&phase<=4;
 public string Apply(int action){
  switch(action){
   case 0:
    if(Inside)return "";
    phase=1;x=360;y=905;break;
   case 1:case 2:case 3:
    if(phase!=action)return "";
    phase++;break;
   case 4:
    if(phase!=4)return "";
    phase=0;cash+=50;shifts++;day++;x=340;y=570;return "+50   •   Shift complete";
   case 5:
    if(leased||cash<200)return "Save 200 to rent your stall";
    leased=true;cash-=200;return "Stall leased!";
   case 6:
    if(!leased||cash<100)return "Lease a stall and bring 100";
    cash-=100;stock+=10;return "10 items added";
   case 7:
    if(!leased||stock==0)return "Visit Arjun for supplies";
    int n=Math.Min(stock,5+level+(day%3==0?-1:0));
    int income=n*(18+level*2);
    stock-=n;cash+=income;sales+=n;day++;return n+" sold   •   +"+income;
   case 8:
    if(!leased||level>=3||cash<80*(level+1))return "Upgrade unavailable";
    cash-=80*(++level);return "Stall upgraded!";
   case 9:
    if(debt==0){cash+=100;debt=110;due=day+3;return "Loan received   +100";}
    if(cash<debt)return "You need 110 to repay";
    cash-=debt;debt=due=0;return "Loan repaid";
  }
  return "";
 }
 public static string PathName=>Path.Combine(Application.persistentDataPath,"town-v1.json");
 [Serializable] class Envelope {public string data,check;}
 static RunState Read(string path){
  try{
   var e=JsonUtility.FromJson<Envelope>(File.ReadAllText(path));
   if(Hash128.Compute(e.data).ToString()!=e.check)return null;
   var s=JsonUtility.FromJson<RunState>(e.data);
   if(s.version==1&&s.cash>=0&&s.stock>=0&&s.phase>=0&&s.phase<=4)return s;
  }catch(Exception){}
  return null;
 }
 public static RunState Load()=>Read(PathName)??Read(PathName+".bak")??new RunState();
 public void Save(){ if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-townTest")>=0)return;
  string p=PathName,d=JsonUtility.ToJson(this);
  File.WriteAllText(p+".tmp",JsonUtility.ToJson(new Envelope{data=d,check=Hash128.Compute(d).ToString()}));
  if(Read(p+".tmp")==null)throw new IOException("Invalid save");
  if(File.Exists(p)){
   if(Read(p)!=null)File.Replace(p+".tmp",p,p+".bak");
   else {File.Delete(p);File.Move(p+".tmp",p);}
  }else File.Move(p+".tmp",p);
 }
}


