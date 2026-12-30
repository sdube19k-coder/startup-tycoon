using UnityEngine;
using static Model;
public partial class RunState {
 public int jacket,closet=1;
 public static readonly string[] Styles={"Vermilion","Ocean","Saffron","Pine","Graphite"};
 public static readonly string[] Swatches={"B62320","2660B7","EEA521","168368","33384F"};
 public bool HasStyle(int i)=>i==0||(closet&(1<<i))!=0;
 public string Wear(int i){
  if(Inside||i<0||i>=Styles.Length)return "Unavailable";
  if(!HasStyle(i)){
   if(sim.funds[0]<35)return "Need $35 in personal checking";
   Record(0,"Clothing "+Styles[i],-35,cost:35);closet|=1<<i;
  }
  jacket=i;return Styles[i]+" equipped";
 }
}
public sealed partial class Citizen{
 int applied=-1;
 Renderer[] garments;
 public void Style(int i){
  if(applied==i)return;
  applied=i;
  if(garments==null){
   var pieces=new System.Collections.Generic.List<Renderer>();
   foreach(var draw in root.GetComponentsInChildren<Renderer>(true)){
    var part=draw.transform;
    if(part.IsChildOf(head)||part.IsChildOf(parcel))continue;
    pieces.Add(draw);
   }
   garments=pieces.ToArray();
  }
  var block=new MaterialPropertyBlock();
  var tint=i==0?Color.clear:Tint(RunState.Swatches[i]);
  foreach(var draw in garments)if(draw){
   draw.GetPropertyBlock(block);block.SetColor("_JacketTint",tint);draw.SetPropertyBlock(block);
  }
 }
}
public partial class Town{
 int preview;
 float turn;
 Transform showroom;
 void ShowStyle(float ratio){
  if(!showroom){
   showroom=Node(null,"Wardrobe studio",-48,0,0);
   var p=showroom;
   B(p,0,1.1f,1.5f,9,6,.12f,"16263F");
   B(p,0,1.2f,1.4f,2.4f,5,.08f,"344F72");
   for(int d=-1;d<=1;d+=2){
    B(p,1.04f*d,1.2f,1.29f,.018f,4,.04f,"FFC561");
    for(int j=0;j<8;j++)B(p,(1.21f+.07f*j)*d,1.2f,1.33f,.032f,5,.045f,"243955");
    B(p,d*.88f,1.11f,1.19f,.025f,1.63f,.025f,"EEC280");
    O(p,d*.88f,1.91f,1.19f,.12f,.12f,.12f,"FFEAB1");
   }
   B(p,0,-.15f,0,8,.1f,8,"1B2A45");
   O(p,0,-.107f,0,2.14f,.163f,2.14f,"DA9E41");
   O(p,0,-.078f,0,2.09f,.154f,2.09f,"486081");

   Batch(p);
  }
  player.root.position=showroom.position-Vector3.up*.014f;
  player.root.rotation=Quaternion.Euler(0,turn,0);
  eye.orthographicSize=1.86f*ratio;
  eye.transform.rotation=Quaternion.Euler(6,0,0);
  eye.transform.position=showroom.position+Vector3.up*.66f-eye.transform.forward*3.2f;
  sun.intensity=.88f;sun.transform.rotation=Quaternion.Euler(42,29,0);
  Shader.SetGlobalFloat("_CloseUp",1);
 }
 void FittingRoom(){
  Card(32,40,656,113);Txt("Wardrobe",58,57,343,77,40,"FFCB37");
  Txt(Money(s.sim.funds[0])+" personal",399,59,256,73,26);
  if(Tap("‹",55,494,90))turn+=45;
  if(Tap("›",575,494,90))turn-=45;
  Card(32,901,656,341);
  Txt(RunState.Styles[preview],60,913,600,59,31,"FFCF48");
  for(int j=0;j<5;j++){
   int x=68+j*120;
   Box(x,979,102,72,preview==j?"FFD24F":"5F7698",15);
   Box(x+5,984,92,62,RunState.Swatches[j],11);
   if(GUI.Button(new Rect(x,979,102,72),"",GUIStyle.none)){preview=j;info="";}
  }
  if(Tap("Back",62,1071,208))Visit(64);
  if(Tap(s.jacket==preview?"Equipped":s.HasStyle(preview)?"Wear jacket":"Buy & wear   $35",284,1071,374,true))Managed(s.Wear(preview));
  Txt(info==""?"Use the arrows to turn. Tap a color to preview.":info,54,1161,610,65,21);
 }
}
