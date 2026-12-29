using UnityEngine;
using static Model;
public sealed partial class District{
 Transform flat=Node(null,"Founder apartment"),ownerSign;
 void Furnish(){
  Transform p=flat;
  B(p,5,-.09f,-9,18,.16f,19,"A76C47");
  for(int j=0;j<45;j++)B(p,5,0,-.3f-j*.4f,18,.018f,.38f,j%3==0?"D79963":"C88956");
  B(p,5,2.4f,-4,18,4.8f,.2f,"50847C");
  B(p,3,2.65f,-4.13f,3.2f,2.72f,.1f,"FCF0D8");
  for(int x=0;x<2;x++)for(int y=0;y<2;y++)B(p,2.26f+x*1.48f,2.04f+1.22f*y,-4.21f,1.35f,1.14f,.1f,y==0?"B8DEDE":"76BADB");
  B(p,1.6f,.3f,-8,3,.58f,4.7f,"744323");
  B(p,1.6f,.7f,-8,3,.4f,4.6f,"FFF1D2",true);
  B(p,1.6f,.91f,-8.73f,3.04f,.28f,3.19f,"287095",true);
  for(int i=0;i<2;i++)B(p,.91f+i*1.38f,1,-6.33f,1.2f,.27f,.72f,"FFFFED",true);
  B(p,7.6f,1,-5.2f,3.98f,.14f,1.38f,"693D24");
  for(int i=0;i<2;i++)B(p,6+i*3.2f,.5f,-5.2f,.21f,1,1.16f,"875232");
  B(p,7.66f,1.52f,-5,1.44f,.96f,.09f,"212839");
  B(p,7.66f,1.52f,-5.07f,1.34f,.85f,.05f,"469DD1");
  B(p,7.66f,1.12f,-5.58f,1.42f,.07f,.84f,"404B5D");
  B(p,5.9f,.033f,-10,4.44f,.043f,4.49f,"F3CC86");
  B(p,5.9f,.06f,-10,4.12f,.025f,4.17f,"C65E3A");
  Batch(flat);
  ownerSign=Node(null,"Independent shop");
  B(ownerSign,5,3.7f,-4.18f,5.1f,1.24f,.19f,"14335C");
  for(int i=0;i<9;i++)B(ownerSign,3+i*.5f,3.06f,-4.4f,.5f,.31f,.68f,i%2==0?"E95327":"FFF8DC");
  Batch(ownerSign);
 }
}
public partial class Town{
 void Customers(){
  if(!s.Own||Talking)return;
  for(int j=0;j<3;j++){
   var other=locals[new[]{7,9,8}[j]];
   bool visible=j==2?s.staff>0:s.Forecast>j+1&&s.phase==6;
   other.root.gameObject.SetActive(visible);
   if(!visible)continue;
   other.root.position=j==2?new Vector3(8.72f,0,-8.5f):new Vector3(6.86f,0,-10.39f-j*1.16f);
   other.root.rotation=Quaternion.Euler(0,j==2?90:180,0);
   other.Pose(0,false,false,clock+j);other.Expression(clock+j,false);
  }
 }
}
