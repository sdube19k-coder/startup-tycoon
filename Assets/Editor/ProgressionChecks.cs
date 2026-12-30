using System;
using UnityEngine;
public static class ProgressionChecks{
 static void Test(bool ok,string note){if(!ok)throw new Exception("Progression "+note);}
 static RunState New(){var a=new RunState{seed=522,cash=9000};a.Init();return a;}
 public static void Run(){
  for(int i=5;i<=8;i++){
   var a=New();int subject=RunState.Subjects[i];
   a.CareerWork(i,0);Test(a.experience[i]==0,"closed");
   a.Advance(60);a.CareerWork(i,1);Test(a.experience[i]==0&&a.cash==9000,"skill gate");
   a.Operation(3,subject);a.Operation(3,subject);
   int paid=0;
   for(int j=0;j<5;j++){
    if(j>0){a.Rest();a.Advance(60);}
    int before=a.cash,t=a.Now;
    a.CareerWork(i,a.Roll(909+i,3));int wage=a.cash-before;
    Test(a.Now==t+210&&a.experience[i]==j+1&&a.ratings[i]>=70&&wage>=68&&a.Balanced(),"assignment "+i);
    if(j==0)paid=wage;
    if(j==4)Test(a.Rank(i)==1&&wage>=paid+6,"promotion");
   }
   a.Rest();a.Advance(60);int wallet=a.cash;
   a.CareerWork(i,(a.Roll(909+i,3)+1)%3);
   Test(a.ratings[i]<70&&a.experience[i]==5&&a.cash-wallet<paid,"error penalty");
  }
  var student=New();
  for(int i=0;i<10;i++){
   if(i==5)student.Rest();
   int before=student.sim.skill[i],wallet=student.cash;
   student.Operation(3,i);
   Test(student.sim.skill[i]==before+2&&student.cash==wallet-10,"training "+i);
  }
  var s=New();s.Apply(5);s.Venture(0);s.Venture(1);s.Operation(3,5);
  int cap=s.Capacity,net=s.NetWorth;
  s.Operation(15);Test(s.Capacity==cap+2&&s.NetWorth==net-18,"internal POS");
  s.Expand(1,true);Test(s.outlets.Count==1&&s.outlets[0].franchise&&s.Balanced(),"franchise");
  var metrics=new RunState.Statement{sales=120,goods=60,spend=110,tax=5,interest=5};
  Test(metrics.Gross==60&&metrics.OperatingProfit==20&&metrics.BreakEven==80,"break even");
  metrics.goods=120;Test(metrics.BreakEven<0,"no contribution");
  var firm=New();firm.Apply(5);firm.Employ(0);firm.Rest();
  Test(firm.Report(7,1).investment==200&&firm.Report(7,1).pay>0,"payroll and capital");
  var rules=RunState.rules;int months=rules.depreciationMonths;
  try{
   rules.depreciationMonths=10;var asset=New();asset.Apply(5);
   for(int j=0;j<30;j++)asset.Rest();
   Test(asset.sim.plant[1]==180&&asset.Balanced(),"equipment depreciation");
  }finally{rules.depreciationMonths=months;}
  Debug.Log("Progression, internal services and reporting checks passed");
 }
}
