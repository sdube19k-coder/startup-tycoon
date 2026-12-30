using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public sealed class FloorPlan {
 // Centre in metres and heading of each fixture. Zero faces the entrance.
 static readonly int[][] layouts={
  null,
  new[]{0,31,-30,19,-90,30,19,90,-26,-15,-90,26,-15,90},
  new[]{-19,32,-30,8,-90,19,29,0,24,-9,90,-23,-26,-90},
  new[]{17,31,-23,29,0,32,6,90,-25,-5,-90,18,-25,180},
  new[]{0,33,-30,23,-90,30,23,90,-18,-9,-90,18,-9,90},
  new[]{-18,34,17,31,0,-30,10,-90,28,-7,90,-15,-24,180},
  new[]{0,33,-31,15,-90,31,15,90,-19,-17,180,19,-17,180},
  new[]{-13,33,25,28,0,-31,10,-90,-21,-21,-90,26,-14,90},
  new[]{0,34,-23,18,0,23,18,0,-26,-18,-90,26,-18,90},
  new[]{18,33,-30,23,-90,23,4,90,-24,-10,0,25,-27,180},
  new[]{0,33,-30,19,-90,30,19,90,-27,-15,-90,27,-15,90},
  new[]{-16,33,-29,7,-90,23,28,0,18,-3,90,-22,-27,180},
  new[]{19,33,-30,21,-90,-30,-9,-90,29,6,90,16,-25,180},
  new[]{0,32,-30,19,-90,30,19,90,-21,-22,180,21,-22,180},
  new[]{-18,33,-29,8,-90,27,25,90,27,-5,90,-24,-26,180},
  new[]{15,34,-22,30,0,-29,1,-90,22,0,90,0,-19,180}
 };
 readonly Vector3[] centres=new Vector3[5],stands=new Vector3[5],extent=new Vector3[5];
 readonly int[] turns=new int[5];
 public Vector3 Point(int i)=>centres[i];
 public Vector3 Stand(int i)=>stands[i];
 public int Heading(int i)=>turns[i];
 public Vector3 Host=>centres[4]+Vector3.forward*.85f;
 public Vector3 Queue=>stands[4]+Vector3.right*(centres[4].x>0?-.74f:.74f);
 public Vector3 SecondQueue=>Cell(Nearest(Queue+Vector3.back*.98f));
 const int W=39,H=46;
 readonly bool[] pass=new bool[W*H];
 readonly int[] parent=new int[W*H],open=new int[W*H];
 readonly int kind;
 public FloorPlan(int k){
  kind=k;int[] data=layouts[k];
  for(int i=0;i<5;i++){
   int q=i==4?0:2+i*3;
   centres[i]=new Vector3(data[q]*.1f,0,data[q+1]*.1f);
   int heading=turns[i]=i==4?0:data[q+2];
   float w=i==4?1.29f:1.07f,d=.53f;
   if(i<4&&i>=2&&(k is 7 or 8 or 10 or 1)){d=k==7?1.02f:.81f;w=1.21f;}
   if(k==2&&i==2){w=1.26f;d=.76f;}
   extent[i]=new((Abs(heading)==90?d:w)+.29f,0,(Abs(heading)==90?w:d)+.29f);
   stands[i]=centres[i]+Quaternion.Euler(0,heading,0)*Vector3.back*(d+.56f);
  }
  for(int i=0;i<pass.Length;i++)pass[i]=Clear(Cell(i));
 }
 public bool Clear(Vector3 v){
  if(Abs(v.x)>3.61f||v.z< -4.7f||v.z>3.75f)return false;
  if(v.z< -3.34f&&Abs(v.x)>2.92f)return false;
  if((kind==1||kind==6||kind==10)&&Abs(v.x)>1.39f&&v.z< -3.26f)return false;
  for(int j=0;j<5;j++){var d=v-centres[j];if(Abs(d.x)<extent[j].x&&Abs(d.z)<extent[j].z)return false;}
  return true;
 }
 static Vector3 Cell(int i)=>new((i%W-19)*.2f,0,(i/W-24)*.2f);
 int Nearest(Vector3 p){
  int best=0;float dist=float.PositiveInfinity;
  for(int i=0;i<pass.Length;i++)if(pass[i]){
   float d=(p-Cell(i)).sqrMagnitude;if(d<dist){dist=d;best=i;}
  }return best;
 }
 public bool Direct(Vector3 a,Vector3 b){
  int n=CeilToInt(Vector3.Distance(a,b)*16);
  for(int i=1;i<=n;i++)if(!Clear(Vector3.Lerp(a,b,i/(float)n)))return false;
  return true;
 }
 public bool Path(Vector3 a,Vector3 b,List<Vector3> way){
  way.Clear();
  if(!Clear(b))b=Cell(Nearest(b));
  if(Direct(a,b)){way.Add(b);return true;}
  int start=Nearest(a),end=Nearest(b),read=0,write=1;
  System.Array.Fill(parent,-1);open[0]=start;parent[start]=start;
  while(read<write&&parent[end]<0){
   int n=open[read++];
   for(int j=0;j<4;j++){
    int v=n+(j==0?-1:j==1?1:j==2?W:-W);
    if(v>=0&&v<pass.Length&&pass[v]&&parent[v]<0){open[write++]=v;parent[v]=n;}
   }
  }
  if(parent[end]<0)return false;
  way.Add(b);for(int i=end;i!=start;i=parent[i])way.Add(Cell(i));
  way.Reverse();int count=way.Count,at=0;
  for(int i=0;i<count;){
   int far=count-1;
   while(far>i&&!Direct(a,way[far]))far--;
   a=way[far];way[at++]=a;i=far+1;
  }
  way.RemoveRange(at,way.Count-at);return true;
 }
}
