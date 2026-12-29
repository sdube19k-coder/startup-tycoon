using UnityEngine;
using static Model;
public sealed partial class District {
 Transform boutique=Node(null,"Corner grocer");
 Transform[,] products=new Transform[5,7];
 void FitShop(){
  Transform p=boutique;
  B(p,5,-.14f,-9,24,.26f,34,"CFAF95");
  for(int i=-3;i<14;i++)for(int j=2;j<19;j++)B(p,i,0,-j,.984f,.015f,.984f,(i+j)%2==0?"F5E6D4":"F2DCC4");
  B(p,5,2.6f,-3.84f,22,5.2f,.34f,"226665");
  for(int i=0;i<18;i++)B(p,-3+i,2.3f,-4.03f,.04f,4.6f,.05f,"438886");
  for(int j=0;j<4;j++){
   B(p,1.2f+2.6f*j,2,-4.19f,2.45f,2.8f,.14f,"FFE6BA");
   B(p,1.2f+2.6f*j,2,-4.31f,2.22f,2.55f,.12f,"A5DAE9");
   B(p,1.2f+2.6f*j,2,-4.39f,.078f,2.55f,.11f,"FFF4D5");
  }
  for(int i=0;i<5;i++){
   bool side=i<3;
   var bay=Node(p,RunState.Products[i],side?1.86f:3.77f+2.43f*(i-3),0,side?-6.27f-2.45f*i:-4.84f);
   if(side)bay.localEulerAngles=new(0,-90,0);
   B(bay,0,1.19f,.31f,2.39f,2.38f,.14f,"693E32");
   for(int j=-1;j<=1;j+=2)B(bay,1.165f*j,1.19f,0,.09f,2.38f,.78f,"A45B33");
   for(int j=0;j<3;j++)B(bay,0,.34f+j*.89f,0,2.32f,.11f,.81f,"D89C57");
   B(bay,0,2.31f,0,2.31f,.31f,.76f,new[]{"EBAD44","65BCEB","E95045","AF75D8","B48155"}[i]);
   for(int j=0;j<7;j++){
    var a=Node(null,"Unit "+i+"-"+j);a.position=bay.TransformPoint(new Vector3((j%4-1.5f)*.53f+(j>=4?.25f:0),.4f+j/4*.89f,-.055f));a.rotation=bay.rotation;
    if(i==0){O(a,0,.17f,0,.47f,.34f,.5f,"D78B38");for(int v=-1;v<=1;v++)B(a,.1f*v,.313f,0,.035f,.04f,.22f,"FFE4A6");}
    if(i==1){B(a,0,.31f,0,.32f,.62f,.33f,"FFF3D8");B(a,0,.28f,0,.33f,.24f,.34f,"4AA4DE");B(a,0,.66f,0,.13f,.09f,.13f,"1266BB");}
    if(i==2){O(a,0,.22f,0,.44f,.43f,.45f,"DC3228");O(a,.07f,.44f,0,.19f,.084f,.11f,"86BF30");}
    if(i>=3){B(a,0,.32f,0,.42f,.64f,.29f,i==3?"7F46AC":"643829");B(a,0,.37f,-.15f,.32f,.29f,.03f,"FFEAC0");O(a,0,.36f,-.175f,.2f,.2f,.04f,i==3?"F3B02A":"9A522F");}
    Batch(a);products[i,j]=a;
   }
  }
  B(p,8.03f,.55f,-9,1.22f,1.1f,4.2f,"287375");
  for(int j=0;j<15;j++)B(p,7.4f,.52f,-7.12f-j*.27f,.05f,1.01f,.06f,"45A89C");
  B(p,8.03f,1.14f,-9,1.38f,.14f,4.34f,"F0B66D");
  B(p,7.93f,1.56f,-9,.17f,.73f,.92f,"13253C");
  B(p,7.83f,1.58f,-9,.06f,.56f,.78f,"6CD6C2");
  B(p,5,.04f,-13,3.5f,.04f,1.66f,"187573");
  Batch(p);
 }
 void SyncShelves(RunState state){
  boutique.gameObject.SetActive(state.Own);
  for(int i=0;i<5;i++)for(int j=0;j<7;j++){
   bool show=state.Own&&j<state.rack[i];
   if(products[i,j].gameObject.activeSelf!=show)products[i,j].gameObject.SetActive(show);
  }
 }
}
