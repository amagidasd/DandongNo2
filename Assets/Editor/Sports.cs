using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
using V=UnityEngine.Vector3;
public class Sports{
 const string dir="Assets/Sports/";
 static Transform root;
 static Mesh cube;
 static Dictionary<string,List<CombineInstance>> parts=new Dictionary<string,List<CombineInstance>>();
 static Dictionary<string,Material> mats=new Dictionary<string,Material>();
 static string label;
 const string W="FFF6E4",S="445461",T="B3C1C6",B="385563",O="E57B4D",R="B54B42",P="BF766A";
 static void flush(string next,bool solid=false){
 foreach(var kv in parts){
 var mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.CombineMeshes(kv.Value.ToArray());
 AssetDatabase.CreateAsset(mesh,dir+label+kv.Key+".asset");
 var go=new GameObject(label+" "+kv.Key);go.transform.SetParent(root,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;
 if(!mats.ContainsKey(kv.Key)){var m=new Material(Shader.Find("Standard"));ColorUtility.TryParseHtmlString("#"+kv.Key,out var c);m.color=c;m.SetFloat("_Glossiness",kv.Key==B?.65f:.16f);AssetDatabase.CreateAsset(m,dir+kv.Key+".mat");mats.Add(kv.Key,m);}
 go.AddComponent<MeshRenderer>().sharedMaterial=mats[kv.Key];if(solid)go.AddComponent<MeshCollider>().sharedMesh=mesh;
 }parts.Clear();label=next;}
 static void add(string c,Mesh m,V p,V size,Quaternion q){
 if(!parts.ContainsKey(c))parts[c]=new List<CombineInstance>();parts[c].Add(new CombineInstance{mesh=m,transform=Matrix4x4.TRS(p,q,size)});}
 static void box(string c,float x,float y,float z,float w,float h,float d,float tilt=0){
 add(c,cube,new V(x,y,z),new V(w,h,d),Quaternion.Euler(tilt,0,0));}
 static void bar(string c,V a,V b,float r,float height=0){
 add(c,cube,(a+b)/2,new V(r,height==0?r:height,V.Distance(a,b)+.01f),Quaternion.LookRotation(b-a,Mathf.Abs((b-a).normalized.y)>.99f?V.forward:V.up));}
 static void arc(string c,float x,float z,float r,float start,float end,float y,float width){
 V last=default;for(int i=0;i<=96;i++){float t;
 t=(start+(end-start)*i/96)*Mathf.Deg2Rad;var v=new V(x+r*Mathf.Cos(t),y,z+r*Mathf.Sin(t));if(i>0)bar(c,last,v,width,.014f);last=v;}}
 static void field(){
 flush("Track");box("668168",0,.045f,0,181,.09f,98);var floor=root.gameObject.AddComponent<BoxCollider>();floor.center=new V(0,.065f,0);floor.size=new V(181,.13f,98);
 const float a=42.195f;
 box(R,0,.1f,0,a*2,.02f,93);
 foreach(int k in new[]{-1,1}){
 var vs=new List<V>{V.zero};var ids=new List<int>();
 for(int i=0;i<=128;i++){float t=(i/128f-.5f)*Mathf.PI;vs.Add(new V(k*46.5f*Mathf.Cos(t),0,46.5f*Mathf.Sin(t)));if(i>0)ids.AddRange(new[]{0,k>0?i+1:i,k>0?i:i+1});}
 var fan=new Mesh();fan.vertices=vs.ToArray();fan.triangles=ids.ToArray();fan.RecalculateNormals();add(R,fan,new V(k*a,.11f,0),V.one,Quaternion.identity);
 for(int i=0;i<=8;i++){float r=36.5f+i*1.22f;box(W,0,.127f,k*r,2*a,.014f,.065f);arc(W,k*a,0,r,k>0?-90:90,k>0?90:270,.127f,.065f);}
 box(W,a,.13f,k*41.38f,.09f,.014f,9.76f);
 }
 for(int i=0;i<20;i++)box(i%2==0?"629A48":"89B750",-49.875f+i*5.25f,.13f,0,5.25f,.032f,68);
 arc(W,0,0,9.15f,0,360,.16f,.13f);box(W,0,.16f,0,.13f,.018f,67);
 foreach(int k in new[]{-1,1}){
 box(W,0,.16f,k*33.5f,104,.02f,.13f);box(W,k*52,.16f,0,.13f,.02f,67);
 foreach(float d in new[]{5.5f,16.5f}){float w=d+3.66f;box(W,k*(52-d),.16f,0,.13f,.02f,2*w);
 foreach(int j in new[]{1,-1})box(W,k*(52-d/2),.16f,j*w,d,.02f,.13f);}
 arc(W,k*41,0,9.15f,k>0?127:-53,k>0?233:53,.16f,.13f);box(W,k*41,.16f,0,.32f,.02f,.32f);}
 flush("Goals",true);
 foreach(int k in new[]{1,-1}){
 foreach(float z in new[]{-3.66f,3.66f}){box(W,k*52,1.38f,z,.12f,2.44f,.12f);bar(W,new V(k*52,2.6f,z),new V(k*54,.16f,z),.075f);}
 box(W,k*52,2.6f,0,.12f,.12f,7.44f);
 for(int j=-20;j<=20;j++)bar(W,new V(k*52,2.6f,j*.18f),new V(k*54,.16f,j*.18f),.016f);
 for(int i=0;i<15;i++)box(W,k*(52+i/7f),2.6f-i*.174f,0,.018f,.018f,7.3f);}
 }
 static void seats(){
 flush("Terrace");box("D5CEBC",0,1.5f,-56,122,3,14);box(O,0,1.55f,-48.8f,32,3.1f,1);
 for(int i=0;i<14;i++){
 float z=-51-i*.83f,h=3.35f+i*.4f;
 foreach(int j in new[]{-1,0,1}){
 float x=j*40,w=j==0?36:39;
 box(j==0?O:j<0?"539A90":"778EAB",x,(3+h)/2,z,w,h-3,.83f);
 box("EADBC4",x,h,z+.38f,w,.04f,.055f);}
 foreach(int k in new[]{1,-1})for(int n=0;n<2;n++)box(T,k*19.25f,(3+h-n*.2f)/2,z-.2f+n*.41f,2.5f,h-3-n*.2f,.41f);}
 flush("Railings",true);
 for(int i=-58;i<=58;i+=4){box(B,i,1.95f,-48.98f,2.7f,1.48f,.09f);box(T,i,1.95f,-48.9f,.09f,1.48f,.09f);}
 foreach(int k in new[]{1,-1}){
 box(B,k*3,1.3f,-48.26f,4,2.6f,.13f);box(T,k*3,1.3f,-48.16f,.1f,2.6f,.1f);
 box("B3392A",k*40,3.45f,-49,41,.86f,.12f);
 for(int i=0;i<14;i++)box(S,k*18,4+i*.4f,-51-i*.83f,.06f,1.23f,.06f);
 bar(S,new V(k*18,4.6f,-51),new V(k*18,9.8f,-61.79f),.085f);}
 box(S,0,3.45f,-48.2f,31,1,.18f);
 flush("Canopy");
 for(int x=-20;x<=20;x+=8){box(S,x,10,-61,.6f,6,.65f);bar(S,new V(x,9,-61),new V(x,12.6f,-55),.24f);}
 for(int i=0;i<16;i++){
 float z=-64+i;
 float h=14.7f-.019f*(i-8)*(i-8),b=14.7f-.019f*(i-7)*(i-7);
 bar("70818C",new V(0,h,z),new V(0,b,z+1),45,.16f);
 for(int x=-22;x<=22;x+=4){
 bar(T,new V(x,h-1,z),new V(x,b-1,z+1),.09f);
 bar(W,new V(x,h-1,z),new V(x,b,z+1),.07f);}
 if(i%4==0||i==15){float f=i==15?z+1:z,y=i==15?b:h;
 box(T,0,y-1,f,44,.1f,.1f);for(int j=-22;j<22;j+=2){bar(W,new V(j,y-1,f),new V(j+1,y,f),.075f);bar(W,new V(j+1,y,f),new V(j+2,y-1,f),.075f);}}}
 }
 static void gym(){
 flush("Gym");
 box(P,-44,8,76,62,16,46);box(P,-6,9,75,14,18,45);
 box(B,-44,7.8f,52.87f,59,15,.32f);
 box(B,-6,8.5f,52.4f,1.25f,8,.23f);
 box(T,-6,16.6f,52.34f,13.4f,2.5f,.36f);
 for(int i=0;i<8;i++)box(S,-6,15.5f+i*.3f,52.12f,13.5f,.065f,.1f);
 for(int i=0;i<23;i++){
 float z=53+i*2,h=16.45f-.0034f*(z-75)*(z-75)+1.5f;
 box("97ABB5",-44,h,z,64,.31f,2.08f,Mathf.Atan(.0068f*(z-75))*Mathf.Rad2Deg);
 box(S,-44,(h+15)/2,z,61,h-15,2);}
 box(T,-44,16.1f,51.92f,64,1.12f,.32f);
 box(S,-44,4.65f,51.5f,62,.8f,3.5f);
 flush("CurtainWall",true);
 for(int i=0;i<=48;i++){float x=-74+i*1.25f;
 box(i%6==0?T:S,x,7.9f,52.55f,i%6==0?.32f:.064f,15.6f,.22f);
 box(T,x,5.55f,49.8f,.045f,1,.045f);}
 for(int i=1;i<12;i++)box(S,-44,i*1.3f,52.48f,60,.085f,.085f);
 box(T,-44,6,49.8f,62,.072f,.07f);
 foreach(int j in new[]{-1,1}){
 box(P,-44+j*23,8,52,1,16,1);
 bar(P,new V(-44+j*23,10,52),new V(-44+j*16,6,52),.85f,1.6f);
 box(P,-44+j*16,5.55f,52,1,1.6f,.8f);}
 string[] colors={"F7CB51","62AECB","D84A52","EC91AC","8D94DE"};
 for(int i=0;i<37;i++){float x=-72+i*1.55f;box(W,x,6,49.82f,.038f,2,.04f);box(colors[i%5],x+.22f,6.55f,49.8f,.43f,.82f,.04f);}
 for(int i=0;i<=36;i++)box(T,-62+i,10.9f,51.46f,.05f,3,.08f);
 foreach(float y in new[]{9.4f,12.4f})box(T,-44,y,51.46f,36,.085f,.1f);
 flush("End");
 var sign=GameObject.CreatePrimitive(PrimitiveType.Quad);sign.transform.SetParent(root,false);sign.transform.localPosition=new V(-44,10.9f,51.32f);sign.transform.localScale=new V(36,3,1);
 var mat=new Material(Shader.Find("Unlit/Transparent"));mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(dir+"Motto.png");AssetDatabase.CreateAsset(mat,dir+"Sign.mat");sign.GetComponent<Renderer>().sharedMaterial=mat;
 }
 static void shot(Camera cam,string name,V pos,V target,float angle){
 cam.orthographic=false;cam.fieldOfView=angle;cam.transform.position=root.position+pos;cam.transform.LookAt(root.position+target);cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.59f,.78f,.92f);
 var rt=new RenderTexture(1800,1050,24);rt.antiAliasing=4;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;var tex=new Texture2D(1800,1050,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1800,1050),0,0);tex.Apply();File.WriteAllBytes("../"+name+".png",tex.EncodeToPNG());cam.targetTexture=null;RenderTexture.active=null;}
 public static void Build(){
 var scene=EditorSceneManager.OpenScene("Assets/Campus.unity");
 foreach(var go in scene.GetRootGameObjects())if(go.name.StartsWith("G ")||go.name.StartsWith("F "))Object.DestroyImmediate(go);
 var tmp=GameObject.CreatePrimitive(PrimitiveType.Cube);cube=tmp.GetComponent<MeshFilter>().sharedMesh;Object.DestroyImmediate(tmp);
 root=new GameObject("FG 体育馆与操场").transform;root.position=new V(97.25f,0,-73.91f);
 field();seats();gym();PrefabUtility.SaveAsPrefabAssetAndConnect(root.gameObject,dir+"Stadium.prefab",InteractionMode.AutomatedAction);
 var cam=GameObject.Find("Main Camera").GetComponent<Camera>();QualitySettings.shadowDistance=230;QualitySettings.shadows=ShadowQuality.All;
 RenderSettings.ambientLight=new Color(.49f,.51f,.54f);GameObject.Find("Sun").GetComponent<Light>().intensity=.48f;
 shot(cam,"Gym",new V(-67,2.3f,-14),new V(-37,6,52),46);
 shot(cam,"Stand",new V(38,2.6f,5),new V(0,5,-55),38);
 shot(cam,"Stadium",new V(55,118,-147),new V(0,0,5),44);
 EditorSceneManager.SaveScene(scene,"Assets/CampusSports.unity");AssetDatabase.SaveAssets();}
}

