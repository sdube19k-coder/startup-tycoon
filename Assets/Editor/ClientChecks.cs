using System;
using UnityEngine;
public static class ClientChecks{
 static void Require(bool pass,string why){if(!pass)throw new Exception("Client book "+why);}
 public static void Run(){
  var a=new RunState{cash=6000,seed=23};a.Init();a.Apply(5);a.Expand(0,false);
  int u=a.outlets[0].id,b=a.sim.net[u],other=a.sim.net[1],rating=a.Relationship(1);
  a.OpenCase(1,u,"Queue timeout");Require(a.Relationship(1)<rating,"complaint");
  a.CRM(1,1);a.CRM(1,1);
  Require(a.cases[0].closed==a.day&&a.sim.net[u]==b-6&&a.sim.net[1]==other&&a.Relationship(1)>rating,"recovery");
  a.CRM(2,0);a.Rest();Require(a.DueCalls==0,"early");a.Rest();Require(a.DueCalls==1,"due");
  int cash=a.cash;a.CRM(2,3);Require(a.DueCalls==0&&a.cash==cash-5&&a.orders[2]==0,"call");
  a.Contact(0,0);Require(a.orders[0]==0,"zero receipt");
  a.Contact(0,18);a.Contact(0,9);a.sim.people[0].satisfaction=90;a.CRM(0,2);
  int id=Array.IndexOf(a.sponsor,1);Require(id>0&&a.introduced[0]==1&&a.spent[0]==27&&a.orders[0]==2,"repeat and referral");
  a.Contact(id,5);a.Contact(id,4);Require(a.converted[0]==1,"first conversion only");
  a.Venture(0);a.Venture(2);a.Venture(3);int quote=a.sim.priceOffer;
  a.SelectBrief(1);Require(a.DealValue(5)==quote&&a.DealValue(6)>0&&a.WeightedSales(5)==quote*a.WinChance(5)/100,"parallel quotes");
  a.Venture(1);a.Tender(0,1);a.Tender(2,1);
  Require(a.DealValue(8)==2*(a.deal[0]+a.deal[2])&&a.Balanced(),"aggregate buyer");
  for(int i=0;i<10;i++)Require(a.MailFor(i).EndsWith("@city.example")&&RunState.Sectors[i].Length>0&&a.CompanyFor(i).Length>0,"profile");
  Debug.Log("Client book checks passed");
 }
}
