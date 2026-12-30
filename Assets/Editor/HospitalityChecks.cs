using System;
using UnityEngine;
public static class HospitalityChecks{
 static void Test(bool ok,string msg){if(!ok)throw new Exception("Hospitality "+msg);}
 public static void Run(){
  bool cafe=false,hotel=false,route=false;
  for(int seed=1;seed<=32;seed++){
   var a=new RunState{cash=6000,seed=seed};a.Init();a.Launch(1);a.Launch(10);a.Launch(2);
   a.Advance(720-a.sim.minute);
   var c=a.outlets[0];var h=a.outlets[1];var van=a.outlets[2];
   a.Operate(1,0);a.Operate(1,1);Test(c.resource==2&&c.work==2,"cooking");
   a.AtStation(1,2,0,0,3);
   if(c.used==1){
    Test(c.tableGuest[0]==3&&c.work==1&&a.orders[3]==1,"seat");
    a.Advance(59);Test(c.used==1,"occupied");a.Advance(1);Test(c.used==0,"turnover");cafe=true;
   }
   c.quality=10;int sales=c.sold;a.Operate(1,2);Test(c.sold==sales,"hygiene");
   a.Operate(1,3);Test(c.quality==100,"sanitize");
   a.Operate(10,0);a.Operate(10,0);int price=h.price;
   a.AtStation(10,1,1,0,0);a.Operate(10,4);a.AtStation(10,1,1,0,1);
   a.AtStation(2,1,2,0,8);int distance=van.contract;
   a.Rest();Test(c.work==0&&c.resource==0,"night waste");
   if(h.stays.Count==2){
    Test(h.stays[0].room!=h.stays[1].room&&a.spent[0]==0&&a.spent[1]==0,"rooms");
    a.AtStation(10,2,1,0,4);a.Operate(10,2);
    Test(a.spent[0]==price&&a.spent[1]==h.price&&h.clients==0&&h.stays.Count==0&&h.sold==2,"settlement");hotel=true;
   }
   if(distance>0){
    int expected=van.clients/2+van.work*3;
    a.Operate(2,0);a.AtStation(2,2,2,0,9);
    Test(van.resource==6-distance&&a.spent[8]==expected&&a.spent[9]==0&&van.quality<80,"late route");
    a.Operate(2,3);Test(van.quality==100,"service");route=true;
   }
   Test(a.Balanced(),"books");
  }
  Test(cafe&&hotel&&route,"coverage");
  Debug.Log("Dining, individual stays and route ownership passed");
 }
}
