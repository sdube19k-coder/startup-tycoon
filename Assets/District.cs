using UnityEngine;
using static Model;
using static UnityEngine.Mathf;
public sealed partial class District {
 public Transform town=Node(null,"Market Street"),market=Node(null,"SuperMart interior"),goods,stall;
 public Transform[] upgrades=new Transform[3];
 string[] colors={"E73530","F6B420","417DB9","70AD35","F88223","F6E2AD"};
 void Tree(Transform p,float x,float z,float h){
  B(p,x,.205f,z,1.31f,.41f,1.31f,"AE7760");B(p,x,.426f,z,1.39f,.11f,1.39f,"FFE0A8");
  B(p,x,h*.43f,z,.194f,h*.85f,.194f,"754220");
  for(int j=0;j<10;j++){
   float a=j*2.4f,r=.53f;
   O(p,x+Cos(a)*r,.52f,z+Sin(a)*r,.4f,.34f,.39f,"458028");
   O(p,x+Cos(a)*r,.69f,z+Sin(a)*r,.136f,.145f,.15f,j%2==0?"FFB316":"EF4C65");
   if(j<7)O(p,x+Cos(a)*r,h-.56f+j*.143f,z+Sin(a)*r,1.41f,1.36f,1.28f,j>4?"9ABB29":j>2?"68A41C":"418424");
  }
  O(p,x,h+.4f,z,1.53f,1.22f,1.54f,"8EBB21");
  Crown(p,new(x,h-.036f,z),new(1.27f,1.158f,1.271f),1480,.258f);
 }
 void FinishFront(Transform p,float w,string trim,int index){
  string iron=index==2?"987452":"3F3029";
  for(int i=-1;i<=1;i+=2){
   for(int j=0;j<2;j++){
    float post=i*w*(j==0?.134f:.372f);
    B(p,post,1.12f,-.054f,.069f,2.24f,.105f,iron);
    B(p,post-.012f,1.12f,-.109f,.014f,2.24f,.009f,"BC9671");
   }
   B(p,i*w*.298f,.093f,-.069f,w*.343f,.186f,.159f,iron);
   B(p,i*w*.299f,.195f,-.09f,w*.35f,.048f,.196f,"DFB17F");
   B(p,i*.102f,1.012f,-.115f,.033f,.446f,.037f,"DBAD63");
   for(int j=0;j<2;j++)B(p,i*.102f,.823f+.369f*j,-.062f,.041f,.032f,.109f,"C69958");
   if(index<2){
    B(p,i*w*.302f,.243f,-.39f,.992f,.468f,.525f,"774728");
    for(int j=0;j<4;j++)B(p,i*w*.302f,.081f+j*.112f,-.67f,1.041f,.085f,.056f,j%2==0?"C67B3D":"AB612F");
    for(int j=0;j<8;j++){
     float xx=i*w*.302f+(j%4-1.5f)*.226f;
     O(p,xx,.49f,-.299f-j/4*.21f,.234f,.241f,.217f,index==1?(j%2==0?"599025":"76A62E"):colors[(j*3+1)%5]);
    }
   }
  }
  B(p,0,1.996f,-.044f,w-.33f,.064f,.09f,iron);
  B(p,0,1.02f,-.062f,.042f,2.04f,.063f,iron);
  B(p,0,.031f,-.201f,w*.276f,.063f,.425f,"DEC09A");
  if(index<2){
   B(p,0,3.997f,-.086f,w-.12f,.085f,.194f,trim);
   B(p,0,2.862f,-.114f,w-.23f,.056f,.22f,"FFDB86");
   for(int k=0;k<16;k++){
    float xx=w*((k+.5f)/16-.5f);
    O(p,xx,2.116f,-.89f,w/16,.132f,.093f,k%2==0?trim:"FFEDCC");
   }
  }
 }

 void Facade(float x,float w,int index,float left,float right){
  Transform p=Node(town,"Shop",x,0,-6.29f);
  string trim=index switch{0=>"DC2527",1=>"D66213",2=>"DDC2A0",_=>"246EBC"};
  B(p,0,3,2.57f,w,6,4.87f,index==3?"457590":"F7C998");
  B(p,0,4.31f,0,w+.16f,.19f,.67f,"FFF0C6");
  B(p,0,6.01f,2.4f,w+.28f,.21f,5.3f,trim);
  for(int k=-2;k<=2;k++){
   B(p,k*w*.19f,5.23f,.04f,w*.15f,1.28f,.22f,"FEF0D5");
   B(p,k*w*.19f,5.24f,-.08f,w*.12f,1.076f,.08f,"406583");
   B(p,k*w*.19f,5.24f,-.13f,.046f,1.1f,.048f,"EAD4BB");
  }
  FinishFront(p,w,trim,index);
  Print(p,0,2.02f,0,w,4.04f,"city",left,71,right-left,195);
  for(int i=-1;i<=1;i+=2){
   B(p,i*(w*.5f-.125f),2,-.12f,.25f,4,.34f,trim);
   B(p,i*(w*.5f-.18f),.215f,-.14f,.39f,.43f,.44f,"FFF3CA");
  }
  if(index<2)for(int a=0;a<16;a++){
   string c=a%2==0?trim:"FFEDCC";float xx=w*((a+.5f)/16-.5f);
   B(p,xx,2.47f,-.435f,w/16+.004f,.093f,.97f,c).localEulerAngles=new(-19,0,0);
   B(p,xx,2.214f,-.887f,w/16,.225f,.091f,c);
  }
  else for(int i=-1;i<=1;i+=2)B(p,i*w*.325f,1.46f,-.287f,.32f,2.92f,.39f,"F7E0BD");
 }
 void Rack(float x,float z,float yaw){
  var p=Node(market,"Grocery shelves",x,0,z);p.localEulerAngles=new(0,yaw,0);
  B(p,0,1.32f,.21f,2.28f,2.64f,.13f,"94502C");
  for(int j=0;j<5;j++){
   B(p,0,j*.53f+.21f,0,2.32f,.097f,.59f,"EEA658");
   Print(p,0,j*.53f+.472f,-.224f,2.25f,.434f,"shop",205,179+(j%3)*71,231,53);
   B(p,0,j*.53f+.482f,-.003f,2.25f,.401f,.434f,colors[j]);
  }
  foreach(int i in new[]{-1,1})B(p,i*1.16f,1.376f,0,.091f,2.75f,.64f,"B96931");
 }
 public District(){
  var p=town;
  B(p,15,-.139f,-10,74,.25f,42,"ECC9A7");
  for(int i=-15;i<47;i++)B(p,i,-.009f,-10,.014f,.01f,24,"CDAB92");
  for(int i=0;i<23;i++)B(p,15,-.009f,-i,62,.01f,.014f,"CDAB92");
  B(p,16,.001f,-13.95f,64,.02f,3.88f,"545669");
  B(p,16,.025f,-11.999f,64,.06f,.146f,"FBE0B6");
  for(int i=-8;i<25;i++)B(p,i*2,.015f,-14,1,.007f,.063f,"FFE39A");
  B(p,16,.003f,-6,3.84f,.022f,16,"545669");
  for(int i=0;i<7;i++)B(p,14.5f+i*.5f,.02f,-8.75f,.296f,.009f,1.53f,"FFEDD3");
  Facade(4.35f,7.75f,0,86,407);Facade(11.13f,5.75f,1,460,748);
  Facade(21.5f,7.02f,2,948,1306);Facade(28.33f,6.5f,3,1350,1644);
  foreach(float x in new[]{.87f,8.33f,13.65f,18.41f,25.52f,31.41f})Tree(p,x,-6.36f,3.12f);
  foreach(float x in new[]{2.5f,6.45f,13.46f,18.55f,23.54f,29.6f})Tree(p,x,-16.86f,2.6f);
  for(int j=0;j<11;j++){
   float x=j*3+.9f;if(j==3||j==5)continue;
   B(p,x,.212f,-11.69f,2.37f,.422f,.54f,"C98558");B(p,x,.441f,-11.69f,2.46f,.081f,.6f,"FFE6B6");
   for(int k=0;k<5;k++)Crown(p,new(x-.92f+k*.457f,.572f,-11.69f),new(.245f,.165f,.25f),82,.119f);
   for(int i=0;i<8;i++){float xx=x-1+i*.285f;
    O(p,xx,.543f,-11.68f,.457f,.438f,.516f,i%2==0?"679721":"45851C");
    O(p,xx,.746f,-11.67f,.169f,.127f,.159f,i%3==0?"FFD021":"FF4961");
   }
  }
  for(int i=0;i<5;i++){
   float x=3+i*6;if(i==1)continue;
   B(p,x,1.39f,-11.78f,.081f,2.78f,.081f,"203049");B(p,x,.22f,-11.78f,.23f,.44f,.23f,"253551");
   for(int dx=-1;dx<=1;dx+=2)for(int dz=-1;dz<=1;dz+=2)B(p,x+dx*.158f,2.8f,-11.78f+dz*.158f,.036f,.474f,.036f,"1A2740");
   B(p,x,2.562f,-11.78f,.367f,.058f,.367f,"23344A");
   O(p,x,3.13f,-11.78f,.37f,.211f,.37f,"20314B");
   O(p,x,3.265f,-11.78f,.082f,.151f,.082f,"D49A46");
   B(p,x,2.8f,-11.78f,.31f,.42f,.31f,"FFF6BE");B(p,x,3.05f,-11.78f,.46f,.1f,.46f,"23344A");
  }
  stall=Node(p,"Stall",8.37f,0,-12.18f);
  B(stall,0,.54f,0,2.16f,.99f,.88f,"9D4B21");
  for(int j=0;j<10;j++){
   B(stall,-.99f+j*.22f,.52f,.458f,.19f,.93f,.065f,"CF7325");
   B(stall,-.99f+j*.22f,2.14f,0,.22f,.145f,1.26f,j%2==0?"D82827":"FFF3DB");
   O(stall,-.99f+j*.22f,1.113f,0,.215f,.219f,.217f,colors[j%5]);
  }
  for(int j=-1;j<=1;j+=2)B(stall,j,.99f,0,.08f,2.16f,.08f,"683519");
  for(int j=0;j<3;j++)upgrades[j]=B(null,7.77f+j*.6f,2.34f,-12.18f,.44f,.29f,.48f,colors[j]);
  for(int i=-1;i<=1;i+=2){
   O(stall,i*.834f,.225f,-.504f,.479f,.479f,.075f,"282D37");O(stall,i*.834f,.225f,-.55f,.275f,.275f,.059f,"F4A71F");
  }
  for(int i=0;i<10;i++){
   B(stall,-.99f+i*.22f,.651f,-.461f,.19f,.679f,.06f,"CD6D28");
   O(stall,-.99f+i*.22f,2.064f,-.607f,.23f,.248f,.143f,i%2==0?"D82827":"FFF3DB");
  }
  Avenue();Batch(town);Furnish();FitShop();
  p=market;
  B(p,5,-.111f,-8,30,.21f,40,"FCE3BC");
  for(int i=0;i<18;i++){B(p,i,0,-8,.017f,.008f,18,"DEBA94");B(p,5,0,-i,17,.008f,.017f,"DEBA94");}
  B(p,5,2.71f,-3.79f,15,5.42f,.3f,"EDBD87");
  for(int j=0;j<5;j++)Rack(.47f+j*2.37f,-4.26f,0);
  Print(p,5.1f,3.72f,-3.96f,4.39f,1.065f,"shop",275,34,383,98);
  Rack(1.91f,-6.06f,-90);Rack(1.91f,-10.93f,-90);Rack(1.91f,-15.13f,-90);Rack(9.16f,-11.61f,90);Rack(9.16f,-14.02f,90);
  B(p,1.83f,1,-8.3f,.31f,2,2.22f,"A85D35");
  goods=Node(null,"Cereal");
  for(int i=0;i<3;i++){
   B(p,2.19f,.27f+i*.6f,-8.3f,.72f,.081f,2.36f,"F2A758");
   for(int j=0;j<7;j++)B(goods,2.39f,.56f+i*.6f,-9.21f+j*.3f,.395f,.488f,.27f,colors[(i+j)%6]);
  }
  for(int j=0;j<3;j++){B(p,1.95f, .281f+j*.56f,-13.11f,.72f,.55f,.73f,"D58A42");B(p,1.95f,.281f+j*.56f,-13.11f,.122f,.561f,.745f,"F9CA7D");}
  B(p,8.04f,.531f,-9.1f,1.13f,1.06f,4.1f,"AE5224");B(p,8.04f,1.11f,-9.1f,1.24f,.134f,4.26f,"F1AB5D");
  B(p,8,1.23f,-9,.654f,.109f,.53f,"192946");B(p,8,1.51f,-9,.736f,.532f,.094f,"20324B");B(p,8,1.51f,-9.059f,.64f,.446f,.02f,"5DBCE8");
  Rack(9.16f,-6.51f,90);Rack(9.16f,-9,90);Batch(market);
 }
 public void Show(RunState s){
  water.gameObject.SetActive(!s.Inside);
  water.localScale=new(1,1+.047f*Sin(Time.time*3.6f),1);
  town.gameObject.SetActive(!s.Inside);SyncShelves(s);market.gameObject.SetActive(s.Inside&&!s.Home&&!s.Own);flat.gameObject.SetActive(s.Home);ownerSign.gameObject.SetActive(s.Own);goods.gameObject.SetActive(s.Inside&&(s.phase==3||s.phase==4));
  for(int i=0;i<3;i++)upgrades[i].gameObject.SetActive(!s.Inside&&s.level>i);
 }
}




