using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public static class Model {
 static Dictionary<string,Material> mats=new();
 public static Transform Node(Transform parent,string name,float x=0,float y=0,float z=0){
  var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=new(x,y,z);return t;
 }
 public static Color Tint(string hex){Color c;ColorUtility.TryParseHtmlString("#"+hex,out c);return c;}
 public static Transform Shape(Transform p,string name,Vector3 pos,Vector3 size,string col,Vector3[] v,Vector3[] n,Vector2[] uv,int[] indices,string tex="",float[] weights=null){
  var t=Node(p,name);t.localPosition=pos;t.localScale=size;
  var m=new Mesh{name=name,vertices=v,normals=n,uv=uv,triangles=indices};
  var colors=new Color32[v.Length];System.Array.Fill(colors,(Color32)Tint(col));if(weights!=null)for(int i=0;i<colors.Length;i++)colors[i].a=(byte)(254*weights[i]);m.colors32=colors;
  t.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
  if(!mats.TryGetValue(tex,out var mat)||!mat){mat=new Material(Resources.Load<Shader>("Sun"));if(tex!="")mat.mainTexture=Resources.Load<Texture2D>(tex);mats[tex]=mat;}
  t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;return t;
 }
 static Mesh cube,sphere;
 static Mesh Get(bool ball){
  if(ball?sphere:cube)return ball?sphere:cube;
  var g=GameObject.CreatePrimitive(ball?PrimitiveType.Sphere:PrimitiveType.Cube);
  var m=g.GetComponent<MeshFilter>().sharedMesh;Object.Destroy(g);
  if(ball)sphere=m;else cube=m;return m;
 }
 public static Transform B(Transform p,float x,float y,float z,float w,float h,float d,string c,bool round=false){
  var m=Get(round);return Shape(p,round?"Round":"Block",new(x,y,z),new(w,h,d),c,m.vertices,m.normals,m.uv,m.triangles);
 }
 public static Transform O(Transform p,float x,float y,float z,float w,float h,float d,string c)=>B(p,x,y,z,w,h,d,c,true);
 public static Transform Print(Transform p,float x,float y,float z,float w,float h,string tex,float left,float top,float width,float height){
  var a=Resources.Load<Texture2D>(tex);float l=left/a.width,r=(left+width)/a.width,u=1-top/a.height,b=u-height/a.height;
  var n=Vector3.back;
  return Shape(p,tex,new(x,y,z),new(w,h,1),"FFFFFF",new Vector3[]{new(-.5f,-.5f,0),new(-.5f,.5f,0),new(.5f,.5f,0),new(.5f,-.5f,0)},new[]{n,n,n,n},new Vector2[]{new(l,b),new(l,u),new(r,u),new(r,b)},new[]{0,1,2,0,2,3},tex);
 }
 // Profile rings go from bottom to top, with the front along local -Z.
 public static Transform Form(Transform p,float x,float y,float z,float w,float h,float depth,string c,float[] profile,string tex="",Rect rect=default,float span=1,string baseTone=""){
  const int N=28;int rows=profile.Length;
  var weights=new List<float>();var v=new List<Vector3>();var normals=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
  for(int j=0;j<rows;j++)for(int i=0;i<=N;i++){
   float a=2*PI*(i/(float)N-.5f),f=j/(rows-1f),r=profile[j]*.5f;
   float slope=(profile[Max(0,j-1)]-profile[Min(rows-1,j+1)])*(rows-1)*.25f;
   float nose=span>1?.085f*Exp(-a*a*51-(f-.48f)*(f-.48f)*106):0;
   v.Add(new(Sin(a)*r,f,-Cos(a)*r-nose));normals.Add(new Vector3(Sin(a),slope,-Cos(a)).normalized);
   float facing=Cos(a);float mask=baseTone==""?1:SmoothStep(0,1,InverseLerp(.04f,.57f,facing));if(span>1){mask*=SmoothStep(0,1,InverseLerp(.24f,.7f,facing+f*.31f));if(f<.49f)mask*=SmoothStep(0,1,InverseLerp(.59f,.84f,facing));}
   weights.Add(mask);
   
   uv.Add(new(rect.x+rect.width*(.5f+.5f*Clamp(Sin(a)*span*(span>1 && f<.49f?.83f:1),-1,1)),1-rect.y-rect.height*(1-f)));
   int k=v.Count-1;if(i>0&&j>0)tris.AddRange(new[]{k-N-2,k-1,k,k-N-2,k,k-N-1});
  }
  return Shape(p,"Profile",new(x,y,z),new(w,h,depth),baseTone==""?c:baseTone,v.ToArray(),normals.ToArray(),uv.ToArray(),tris.ToArray(),tex,baseTone==""?null:weights.ToArray());
 }
 public static void Batch(Transform root){
  var groups=new Dictionary<Material,List<CombineInstance>>();
  foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
   var mat=f.GetComponent<MeshRenderer>().sharedMaterial;
   if(!groups.ContainsKey(mat))groups[mat]=new();
   groups[mat].Add(new CombineInstance{mesh=f.sharedMesh,transform=root.worldToLocalMatrix*f.transform.localToWorldMatrix});
   f.GetComponent<MeshRenderer>().enabled=false;
  }
  foreach(var g in groups){
   var t=Node(root,"Combined");var mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
   mesh.CombineMeshes(g.Value.ToArray());t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=g.Key;
  }
 }
}




