using UnityEngine;
using static UnityEngine.Mathf;
using static Model;

// Local metres. Furniture stays outside the two metre service lane.
public sealed partial class Workplace {
 public Transform root;
 public static Vector3 origin=new(110,0,0);
 public readonly FloorPlan plan;
 public Transform[] units=new Transform[8];
 const string oak="B96537",wood="693931",ivory="FFF0D2",gold="EAB04F",metal="27364A",glass="7ECBE5";
 string accent;
 int kind;
 public int Kind=>kind;
 Transform shell;
 public Workplace(int k,string title){
  plan=new FloorPlan(k);kind=k;accent=new[]{"266386","247266","CB5936","255984","357689","DB792F","B64A6C","166F72","BB3830","455794","8C485F","166891","C86230","22437B","34784F","294979"}[k];
  root=Node(null,title,origin.x);shell=Node(root,"Architecture");
  BuildShell();
  for(int i=0;i<4;i++){
   var t=Node(shell,"Station "+i);t.localPosition=plan.Point(i);
   t.localEulerAngles=new(0,plan.Heading(i),0);
   Equip(t,i);
  }
  FinishRoom();Batch(shell);
  var sign=Node(root,"Brand",0,2.68f,4.71f);
  var txt=sign.gameObject.AddComponent<TextMesh>();txt.text=title.ToUpperInvariant();txt.anchor=TextAnchor.MiddleCenter;txt.fontSize=72;txt.fontStyle=FontStyle.Bold;txt.characterSize=Min(.072f,.85f/title.Length);txt.color=Tint("FFF0BD");
  for(int i=0;i<8;i++){
   var t=units[i]=Node(root,"Inventory");
   int j=i/4;t.localRotation=Quaternion.Euler(0,plan.Heading(j),0);
   t.localPosition=plan.Point(j)+t.localRotation*new Vector3((i%4-1.5f)*.33f,1.04f,-.32f);
   if(k==1)Cup(t,0,0,0,i<4?ivory:"FFC262");
   else if(k==6)B(t,0,.055f,0,.46f,.11f,.24f,i<4?"FED578":"EB6B89");
   else if(k==12||k==14||k==2||k==4||k==5||k==8)Crate(t,0,0,0,.26f);
   else B(t,0,.024f,0,.28f,.048f,.205f,i%2==0?gold:ivory);
   Batch(t);t.gameObject.SetActive(false);
  }
 }
 public void Dispose(){
  root.gameObject.SetActive(false);
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(true))if(f.sharedMesh)Object.Destroy(f.sharedMesh);
  Object.Destroy(root.gameObject);
 }
 void Plant(Transform p,float x,float z){
  Form(p,x,0,z,.64f,.58f,.64f,ivory,new[]{.68f,.94f,1,.95f});
  for(int j=0;j<7;j++){
   float a=j*2.4f;
   var leaf=O(p,x+.15f*Sin(a),.79f+.04f*j,z+.15f*Cos(a),.19f,.72f,.11f,j%2==0?"58A644":"247655");
   leaf.localRotation=Quaternion.Euler(0,a*Rad2Deg,32);
  }
 }
 void BuildShell(){
  var p=shell;B(p,0,-.29f,0,35,.25f,32,"17263D");
  B(p,0,-.12f,0,8.95f,.24f,11.6f,wood);
  bool tile=kind is 2 or 4 or 5 or 8 or 12 or 13;
  for(int i=0;i<22;i++)for(int j=-3;j<=3;j++){
   float w=tile?1.3f:1.55f;
   float x=Clamp(j*w+(tile?0:(i%2)*.7f),-4.4f,4.4f);
   if(Abs(x)>4.28f)continue;
   B(p,x,.009f,5.35f-i*.51f,w-.01f,.016f,.499f,FloorColour(i,j));
  }
  B(p,0,1.94f,5.05f,8.92f,3.9f,.24f,accent);
  B(p,0,.54f,4.886f,8.85f,1.08f,.1f,wood);
  B(p,0,1.1f,4.8f,8.85f,.066f,.12f,gold);
  B(p,0,2.7f,4.83f,3.91f,.94f,.12f,gold);
  B(p,0,2.7f,4.757f,3.82f,.84f,.065f,"182F46");
  for(int side=-1;side<=1;side+=2){
   float x=side*3.09f;
   if(kind is 2 or 4 or 5 or 8 or 12){Shutter(p,x,side);}else{
   B(p,x,2.2f,4.77f,1.93f,2.34f,.14f,ivory);
   B(p,x,2.2f,4.68f,1.75f,2.18f,.04f,glass);
   for(int j=0;j<6;j++){
    float h=.45f+.15f*((j*3+4)%7);
    B(p,x-.72f+j*.289f,1.14f+h/2,4.63f,.273f,h,.045f,j%2==0?"6096B0":"88B5C9");
    for(int l=0;l<h*4-1;l++)B(p,x-.72f+j*.289f,1.28f+l*.23f,4.59f,.135f,.101f,.03f,ivory);
   }
   B(p,x,2.24f,4.54f,.07f,2.16f,.09f,ivory);B(p,x,2.52f,4.54f,1.78f,.06f,.09f,ivory);
   for(int j=0;j<8;j++)B(p,x-.854f+j*.244f,3.235f,4.51f,.246f,.38f,.46f,j%2==0?accent:ivory).localEulerAngles=new(-21,0,0);
   }
   B(p,side*4.18f,1.12f,0,.26f,2.24f,10.16f,accent);
   for(int j=-9;j<=9;j++)B(p,side*4.01f,.66f,j*.507f,.14f,1.32f,.486f,oak);
   B(p,side*4,1.34f,0,.24f,.09f,10.12f,gold);
   B(p,side*2.84f,.24f,-5.03f,3.29f,.48f,.25f,wood);
   B(p,side*2.84f,.5f,-5.03f,3.31f,.09f,.28f,gold);
   if(kind==1||kind==10)Plant(p,side*3.24f,3.68f);Plant(p,side*3.38f,-3.77f);
   for(int j=-1;j<=1;j++){
    float z=j*3.25f;
    B(p,side*3.78f,2.33f,z,.5f,.07f,.08f,metal);
    Form(p,side*3.55f,1.99f,z,.46f,.37f,.46f,gold,new[]{1,.97f,.72f,.43f,.25f});
    O(p,side*3.55f,1.98f,z,.36f,.12f,.36f,"FFFAC5");
   }
  }
  B(p,0,.026f,-3.77f,2.91f,.018f,1.49f,accent);B(p,0,.039f,-3.77f,2.73f,.013f,1.31f,gold);B(p,0,.048f,-3.77f,2.66f,.011f,1.24f,accent);
  for(int j=0;j<3;j++)B(p,0,.048f,-5.12f-j*.26f,2.38f,.085f,.21f,ivory);
  var desk=Node(p,"Welcome counter");desk.localPosition=plan.Point(4);Counter(desk,2.56f);
  Screen(desk,-.61f);Cup(desk,.81f,1.04f,0,accent);
 }
 void Counter(Transform p,float width=2.02f){
  B(p,0,.47f,0,width,.93f,.87f,accent);
  for(int j=0;j<14;j++)B(p,(j-6.5f)*width/14,.49f,-.448f,.045f,.78f,.04f,oak);
  B(p,0,.094f,-.46f,width,.067f,.043f,gold);
  B(p,0,.969f,0,width+.11f,.14f,1.01f,ivory);
 }
 void Cup(Transform p,float x,float y,float z,string color){
  Form(p,x,y,z,.19f,.21f,.19f,color,new[]{.77f,.98f,1,.96f});
  O(p,x,y+.208f,z,.16f,.013f,.16f,"5B2B1C");
  O(p,x+.102f,y+.118f,z,.098f,.112f,.035f,color);
 }
 void Screen(Transform t,float x=0){
  B(t,x,1.07f,0,.42f,.06f,.29f,metal);B(t,x,1.25f,0,.08f,.4f,.08f,metal);
  B(t,x,1.48f,0,.82f,.54f,.088f,metal);
  B(t,x,1.48f,-.05f,.749f,.472f,.012f,"204973");
  for(int j=0;j<7;j++){float h=.1f+j*.026f+.064f*Sin(j*2);B(t,x-.276f+.09f*j,1.3f+h*.5f,-.064f,.063f,h,.016f,j%3==0?gold:"48DDCD");}
  B(t,x,1.054f,-.32f,.64f,.028f,.18f,"39435A");
 }
 void Crate(Transform p,float x,float y,float z,float size){
  B(p,x,y+size/2,z,size,size,size,"CA813C");B(p,x,y+size/2,z,size*.215f,size+.008f,size+.01f,"FFE3A7");
  B(p,x+.107f*size,y+size*.42f,z-size*.51f,size*.51f,size*.26f,.018f,"FFF7D1");
 }
 void Equip(Transform t,int i){
  bool rear=i<2;
  if(kind==10&&!rear){
   B(t,0,.31f,.19f,2.23f,.62f,1.45f,wood);B(t,0,.66f,.2f,2.2f,.16f,1.41f,ivory);
   B(t,.25f,.76f,.2f,1.56f,.13f,1.41f,accent);O(t,-.79f,.81f,.2f,.49f,.23f,1.15f,"FFFBE8");return;
  }
  if(kind==7&&!rear){
   for(int j=-1;j<=1;j+=2){
    B(t,j*.61f,.18f,.15f,.87f,.24f,1.74f,metal);B(t,j*.61f,.309f,.15f,.68f,.045f,1.48f,"556473");
    B(t,j*.61f,.87f,.76f,.09f,1.26f,.09f,metal);B(t,j*.61f,1.46f,.7f,.71f,.42f,.16f,accent);
   }return;
  }
  if(kind==1&&!rear){
   Form(t,0,0,.04f,.64f,.79f,.64f,metal,new[]{1,.92f,.19f,.17f,.18f});
   Form(t,0,.78f,.04f,1.26f,.096f,1.26f,oak,new[]{.92f,1,.99f,.01f});Cup(t,.21f,.883f,.04f,ivory);
   for(int j=-1;j<=1;j+=2){
    float x=j*.86f;
    B(t,x,.51f,.08f,.49f,.14f,.54f,accent);B(t,j*1.1f,.77f,.08f,.08f,.66f,.54f,oak);
    for(int l=-1;l<=1;l+=2)B(t,x,.23f,.08f+l*.18f,.09f,.46f,.068f,wood);
   }return;
  }
  if(kind==8&&!rear){
   B(t,0,.33f,.15f,2.12f,.45f,1.08f,accent);B(t,0,.71f,.15f,1.3f,.38f,1.02f,glass);B(t,0,.93f,.15f,.91f,.09f,1.08f,accent);
   for(int j=-1;j<=1;j+=2){
    B(t,j*.95f,.557f,.15f,.18f,.06f,1.05f,metal);
    for(int l=-1;l<=1;l+=2)B(t,j*1.054f,.49f,.15f+l*.361f,.058f,.155f,.281f,j<0?"FCE58E":"FA7547");
    B(t,j*.55f,.84f,.15f,.29f,.04f,1.039f,"2F4759").localEulerAngles=new(0,0,-j*31);
   }
   for(int j=-1;j<=1;j+=2)for(int l=-1;l<=1;l+=2){
    O(t,j*.7f,.28f,.15f+l*.55f,.53f,.53f,.18f,metal);O(t,j*.7f,.28f,.15f+l*.61f,.29f,.29f,.11f,ivory);
   }return;
  }
  if(Special(t,i))return;
  Counter(t);
  if(kind==1&&i==1){
   B(t,0,1.4f,.19f,1.31f,.71f,.54f,"AC3524");B(t,0,1.59f,-.1f,1.13f,.23f,.07f,metal);
   for(int j=-1;j<=1;j++){B(t,j*.37f,1.4f,-.22f,.07f,.26f,.07f,gold);Cup(t,j*.37f,1.044f,-.22f,ivory);}
   return;
  }
  if(kind==6){
   B(t,0,1.93f,.21f,1.93f,.058f,.06f,gold);
   for(int j=-3;j<=3;j++){
    var shirt=Node(t,"Collection",j*.25f,1.52f,.19f);shirt.localEulerAngles=new(0,65,0);
    string col=new[]{"DC545B","FDBC4B","2B637D","FFDDAB"}[(j+4+i)%4];
    B(shirt,0,0,0,.39f,.54f,.11f,col);B(shirt,0,.17f,0,.59f,.18f,.12f,col);B(shirt,0,.33f,0,.025f,.25f,.026f,gold);
   }return;
  }
  if(kind is 2 or 4 or 8 or 12 or 14){
   if(i==3){Screen(t);return;}
   for(int l=0;l<2;l++){
    B(t,0,1.54f+l*.5f,.25f,1.99f,.065f,.46f,oak);
    for(int j=0;j<5;j++)Crate(t,j*.377f-.754f,1.58f+l*.5f,.24f,.34f);
   }
   for(int j=-1;j<=1;j+=2)B(t,j*.98f,1.56f,.41f,.065f,1.32f,.09f,metal);return;
  }
  if(kind==13&&i==1){
   B(t,0,1.61f,.18f,1.55f,1.1f,.59f,metal);B(t,0,1.6f,-.16f,1.33f,.91f,.13f,"617282");
   O(t,0,1.59f,-.28f,.52f,.52f,.12f,gold);B(t,0,1.6f,-.37f,.8f,.069f,.08f,metal);return;
  }
  if(kind==3||kind==5){
   for(int j=-2;j<=2;j++){float h=.29f+(j+2)*.14f;B(t,j*.31f,1.04f+h*.5f,0,.27f,h,.36f,ivory);B(t,j*.31f,1.04f+h,0,.298f,.054f,.39f,accent);}
  }else{Screen(t);Cup(t,.76f,1.04f,.15f,accent);}
 }
}
