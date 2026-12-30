using UnityEngine;
public partial class Town {
 District city;
 Citizen player;
 Citizen[] locals=new Citizen[10];
 Camera eye;
 Vector2 travel;
 int handling;float started;
 float yaw;
 Citizen courier,commuter;
 float elapsed;
 readonly float[] sidewalk=new float[2],streetSpeed=new float[2],pauseUntil=new float[2];
 readonly int[] nextStop=new int[2];
 bool Talking=>panel>=0&&panel<10;
 Vector3 World(Vector2 v)=>new(v.x/70,0,-v.y/70);
 Light sun;
 void LightStreet(){
  QualitySettings.shadows=ShadowQuality.All;
  QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
  QualitySettings.shadowDistance=48;
  QualitySettings.shadowCascades=2;
  QualitySettings.antiAliasing=4;
  sun=new GameObject("Afternoon sun").AddComponent<Light>();
  sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;
  sun.color=new Color(1,.88f,.71f);sun.intensity=1.1f;
  sun.shadowBias=.026f;sun.shadowNormalBias=.22f;
  sun.transform.rotation=Quaternion.Euler(48,54,0);
  RenderSettings.sun=sun;
 }
 void CreateWorld(){
  eye=GetComponent<Camera>();yaw=180;eye.backgroundColor=new Color(.55f,.79f,.98f);
  eye.nearClipPlane=.05f;eye.farClipPlane=70;
  LightStreet();
  city=new District();player=new Citizen(-1);courier=new Citizen(0);commuter=new Citizen(12);
  for(int i=0;i<10;i++)if(ids[i]>=0)locals[i]=new Citizen(ids[i]);
 }
 Vector2 Ground(Vector2 p){
  var ray=eye.ScreenPointToRay(new Vector3(p.x*Scale+Offset.x,Screen.height-p.y*Scale-Offset.y));
  var v=ray.GetPoint(-ray.origin.y/ray.direction.y);return new(v.x*70,-v.z*70);
 }
 Vector2 ScreenAt(Vector3 w){
  var p=eye.WorldToScreenPoint(w);return (new Vector2(p.x,Screen.height-p.y)-Offset)/Scale;
 }
 bool Hit(int i,Vector2 p){
  var top=ScreenAt(World(stops[i])+Vector3.up*2.06f);
  var feet=ScreenAt(World(stops[i]));
  return Mathf.Abs(p.x-feet.x)<73&&p.y>top.y-56&&p.y<feet.y+33;
 }
 int ClosestDoor(){
  float min=72;int index=0;
  for(int k=1;k<=15;k++){float d=Vector2.Distance(Pos,Door(k));if(d<min){min=d;index=k;}}
  return index;
 }
 void Labels(){
  if(handling!=0)return;
  if(!s.Inside&&panel<0&&destination==0&&ClosestDoor()>0){int k=ClosestDoor();Box(412,894,284,57,"0B203BEF");Txt("Enter "+RoomName(k),412,894,284,57,22,"FFDA5D");}
  if(destination>0){var q=ScreenAt(World(Door(destination))+Vector3.up*1.8f);Marker(Mathf.Clamp(q.x,130,590),Mathf.Clamp(q.y,227,860),"Enter "+RoomName(destination),true);}
  for(int i=0;i<10;i++)if(Visible(i)){
   var point=ScreenAt(World(stops[i])+Vector3.up*(ids[i]<0?1.47f:1.99f));
   string label=i==5&&s.leased?"My stall Lv. "+(s.level+1):names[i];
   if(ids[i]<0&&Vector2.Distance(Pos,stops[i])<100)point.y-=80;
   if(point.x>48&&point.x<672&&point.y>246&&point.y<1040)Marker(Mathf.Clamp(point.x,104,616),point.y-49,(Objective==i?"!  ":"")+label,Objective==i);
  }
 }
 void StreetWalker(Citizen actor,float speed,float start,float lane){
  int i=speed>0?0:1;
  float dt=panel<0?Time.deltaTime:0;
  // Stop for a handoff or a window display, then ease back into a walk.
  float remaining=(i==0?4:7)+nextStop[i]*11-sidewalk[i];
  if(remaining<.02f){pauseUntil[i]=elapsed+(i==0?2.6f:4.1f);nextStop[i]++;remaining=11;}
  bool stopped=elapsed<pauseUntil[i];
  streetSpeed[i]=Mathf.MoveTowards(streetSpeed[i],stopped?0:Mathf.Min(Mathf.Abs(speed),Mathf.Sqrt(5*remaining)),dt*3);
  float step=streetSpeed[i]*dt;
  sidewalk[i]+=step;
  float x=Mathf.Repeat(start+sidewalk[i]*Mathf.Sign(speed),33);
  actor.root.gameObject.SetActive(!Talking&&!s.Inside&&Mathf.Abs(s.x/70-x)<8);
  if(!actor.root.gameObject.activeSelf)return;
  actor.root.position=new(x,0,lane);
  actor.root.rotation=Quaternion.RotateTowards(actor.root.rotation,Quaternion.Euler(0,stopped?180:speed>0?-90:90,0),dt*245);
  actor.Pose(step,i==0,false,elapsed+i);
  if(stopped&&i==0)actor.Place(Mathf.Clamp01((2.1f-pauseUntil[i]+elapsed)/1.6f));
  actor.Expression(elapsed+i,false);
 }

 void LateUpdate(){
  player.Style(panel==92?preview:s.jacket);
  if(room!=null){RoomScene();return;}
  city.Show(s);sun.intensity=s.Inside?1.1f:Mathf.Lerp(.28f,1.15f,Mathf.Clamp01(Mathf.Sin((s.Hour-6)*Mathf.PI/15f)));sun.transform.rotation=Quaternion.Euler(Mathf.Clamp(70-Mathf.Abs(s.Hour-13)*7,10,70),48+s.day%7*4,0);
  sun.shadowStrength=Talking?.28f:s.Inside?.36f:.72f;
  Shader.SetGlobalFloat("_CloseUp",Talking?1:0);
  Shader.SetGlobalVector("_Hero",World(Pos));
  Shader.SetGlobalFloat("_Inside",s.Inside?1:0);
  float ratio=Screen.height/(1280*Scale);
  Vector3 pos=World(Pos);
  Vector3 focus=pos+Vector3.up*.65f;
  bool dialog=Talking;
  if(travel.sqrMagnitude>.0001f)yaw=Mathf.Atan2(-travel.x,travel.y)*Mathf.Rad2Deg;
  var hero=player.root;
  hero.position=pos;
  hero.rotation=Quaternion.RotateTowards(hero.rotation,Quaternion.Euler(0,yaw,0),Time.deltaTime*840);
  player.Expression(dialog?clock-opened+1.4f:clock,false);
  player.Pose(travel.magnitude/70,s.phase==2||s.phase==5||handling==1,false,clock);
  if(handling!=0){
   float t=Mathf.Clamp01((clock-started)/.72f);
   yaw=90;
   player.Place(t);player.parcel.gameObject.SetActive(handling==1?t>.47f:t<.57f);
  }
  if(panel<0)elapsed+=Time.deltaTime;
  StreetWalker(courier,1.32f,16,-9.2f);StreetWalker(commuter,-1.15f,25,-8.7f);
  if(dialog){
   var mid=World(stops[panel]);mid.x=Mathf.Clamp(mid.x,s.Inside?3.27f:2,s.Inside?6.72f:30);
   mid.z=Mathf.Max(mid.z,-8.29f);
   if(s.Inside)mid.z=World(stops[panel]).z;
   focus=mid+Vector3.up*.779f;
   hero.position=mid+Vector3.left*.417f;hero.rotation=Quaternion.Euler(0,-35,0);
  }
  for(int i=0;i<10;i++){
   var c=locals[i];if(c==null)continue;
   bool show=dialog?i==panel:Visible(i)||(i==4&&s.Inside&&!s.Own&&!s.Home);
   c.root.gameObject.SetActive(show);if(!show)continue;
   c.root.position=World(stops[i]);c.root.rotation=Quaternion.Euler(0,Mathf.Clamp((c.root.position.x-pos.x)*10,-28,28),0);
   if(dialog){
    float t=s.reduce?1:Mathf.Clamp01((clock-opened)*4);
    c.root.position=focus+new Vector3(.407f+.25f*(1-t),-.779f+.082f*Mathf.Sin(t*Mathf.PI),0);
    c.root.rotation=Quaternion.Euler(0,45,0);

   }
   c.Expression(dialog?clock-opened+1.31f:clock+i,dialog&&clock-opened<4.8f);
   c.Pose(0,false,dialog,clock+i);
   if(dialog)c.head.localRotation*=Quaternion.Euler(0,-14,0);
  }
  Customers();float zoom=dialog?1.48f:s.Inside?6.42f:7.22f;
  eye.orthographicSize=zoom*ratio;
  eye.transform.rotation=Quaternion.Euler(dialog?8:42,dialog?0:s.Inside?-18:13,0);
  eye.transform.position=focus-eye.transform.forward*(dialog?2.91f:23);
  if(panel==92)ShowStyle(ratio);
 }
}
