using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
using V=UnityEngine.Vector3;
public class Entrance{
 const string dir="Assets/Entrance/";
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
 static void shot(Camera cam,string name,V pos,V target,float angle){
 cam.orthographic=false;cam.fieldOfView=angle;cam.transform.position=root.position+pos;cam.transform.LookAt(root.position+target);cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.59f,.78f,.92f);
 var rt=new RenderTexture(1800,1050,24);rt.antiAliasing=4;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;var tex=new Texture2D(1800,1050,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1800,1050),0,0);tex.Apply();File.WriteAllBytes("../"+name+".png",tex.EncodeToPNG());cam.targetTexture=null;RenderTexture.active=null;}

 const string stone="755247",dark="493939",cream="F1EEE7",glass="294152",blue="527FA3",brick="C97364";
 static void sign(string t,float x,float y,float z,float w,float h){
 var o=GameObject.CreatePrimitive(PrimitiveType.Quad);o.name=t;o.transform.SetParent(root,false);o.transform.localPosition=new V(x,y,z);o.transform.localScale=new V(w,h,1);
 Object.DestroyImmediate(o.GetComponent<MeshCollider>());
 var m=new Material(Shader.Find("Unlit/Transparent"));m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(dir+t+".png");AssetDatabase.CreateAsset(m,dir+t+".mat");o.GetComponent<Renderer>().sharedMaterial=m;}
 static void gate(){
 flush("Court");
 box("B8B2A7",0,.09f,12,164,.05f,55);box("77777A",0,.06f,-26,222,.06f,22);
 for(int i=-22;i<=22;i++)box("9F9992",i*2,.118f,5,.022f,.006f,38);
 for(int i=-7;i<=12;i++)box("9F9992",0,.118f,i*2,44,.006f,.022f);
 flush("Lodge",true);
 foreach(int k in new[]{-1,1}){
 float x=k*16;
 box(stone,x,2,0,14,4,7);box(dark,x,4,0,14.6f,.23f,7.6f);
 box(blue,x,4.23f,0,14.9f,.25f,7.8f);
 box(glass,x,2.2f,-3.54f,12.3f,1.86f,.14f);
 for(int j=-6;j<=6;j++)box(dark,x+j,2.2f,-3.65f,.09f,1.9f,.14f);
 box(dark,x,2.6f,-3.68f,12.4f,.085f,.12f);
 box(stone,x,2,-3.72f,.48f,4,.44f);
 box(glass,k*8.95f,1.9f,0,.15f,3.4f,5);
 for(int j=0;j<3;j++)box(blue,x+4*j-4,4.55f,0,1.55f,.38f,1.4f);
 for(int i=0;i<24;i++){box(S,k*(23+i*2),1.12f,0,.13f,2.24f,.13f);
 for(int j=1;j<=8;j++)box(S,k*(23+i*2+j*.25f),1,0,.046f,2,.046f);}
 box(S,k*47,1.84f,0,48,.09f,.1f);
 box("A6322F",k*9,.84f,-7,10,1.4f,.25f);
 for(int j=0;j<3;j++)box(S,k*(6.3f+4.6f*j),.42f,-7,.09f,.84f,1);
 for(int j=0;j<5;j++){float a=k*(6.2f+j*5);
 box(T,a,.92f,-14,4.6f,.07f,.07f);
 for(int i=-7;i<=7;i++)box(T,a+i*.3f,.51f,-14,.035f,.9f,.035f);}
 }
 box(dark,-18,1.35f,-4.6f,12,2.55f,.85f);sign("丹东市第二中学",-18,1.5f,-5.05f,11,1.15f);
 sign("树立文明风",-9,.85f,-7.15f,8.2f,1);sign("共建美好校园",9,.85f,-7.15f,8.8f,1);
 for(int i=0;i<22;i++){float x=-8.8f+i*.8f;box(S,x,1,2,.095f,2,.16f);
 foreach(int k in new[]{1,-1})bar(T,new V(x,1+k*.72f,2),new V(x+.8f,1-k*.72f,2),.046f);}
 box(S,0,1.92f,2,18,.12f,.18f);
 }
 static void main(){
 flush("Portico",true);
 box(cream,0,10.5f,59,40,21,20);
 box(glass,0,3.1f,48.86f,18,6,.3f);
 for(int j=-8;j<=8;j++)box(S,j,3,48.62f,.09f,6,.1f);
 for(int j=0;j<5;j++)box(T,0,.17f+j*.12f,43+j*.54f,19,.14f,1.1f);
 box(S,0,6.48f,46,19,.65f,7);box(T,0,6.88f,46,19.5f,.18f,7.5f);
 for(int i=0;i<4;i++){
 float y=8.36f+i*3.43f;
 for(int j=-3;j<=3;j++){float x=j*2.55f;box(glass,x,y,48.86f,2.05f,2.65f,.27f);
 box(S,x,y,48.66f,.07f,2.65f,.14f);box(S,x,y+.55f,48.62f,2.07f,.09f,.12f);
 box("526978",x,y-.99f,48.65f,2.08f,.6f,.14f);}
 box(dark,0,y,48.95f,7.7f,2.76f,.12f);}
 foreach(int k in new[]{1,-1}){
 float x=k*12;
 box(stone,x,12.95f,49,5.9f,25.9f,6);
 for(int i=1;i<26;i++)box(dark,x,i,45.98f,5.9f,.025f,.05f);
 for(int j=-2;j<=2;j++)box(dark,x+j,13,45.96f,.023f,26,.07f);
 for(int i=0;i<4;i++)for(int j=-1;j<=1;j++)box(dark,x+j,18.4f+i*1.1f,45.9f,.48f,.5f,.22f);
 box(glass,x,23,45.9f,3.7f,1.38f,.24f);
 for(int j=-1;j<=1;j++)box(T,x+j,23,45.75f,.07f,1.4f,.08f);
 box(stone,k*17.5f,10.5f,48.96f,5,21,.27f);
 for(int i=0;i<6;i++)for(int j=0;j<2;j++)box(glass,k*(16.1f+j*2.6f),2+i*3.37f,48.72f,1.85f,2.1f,.23f);
 box(S,x,25.1f,50,8,.61f,12);
 for(int i=0;i<7;i++)box(T,k*19,21+i*.46f,48,8,.15f,.18f);
 }
 box(S,0,25.1f,44,32,.62f,1);box(S,0,25.1f,54,32,.62f,3);
 for(int j=-5;j<=5;j++)box(S,j*1.56f,25,49,.58f,.49f,10);
 box(glass,0,22.5f,49,16,3.1f,.21f);
 for(int j=-8;j<=8;j++)box(T,j,22.55f,47,.055f,3.1f,.06f);
 for(int i=0;i<6;i++)box(T,0,21+i*.6f,47,16,.048f,.08f);
 sign("丹东二中",0,22.55f,46.8f,14.9f,2.85f);
 }
 static void wing(int k,bool angled){
 flush((angled?"Bend":"Wing")+(k+2),true);
 float len=angled?30:39;
 var rot=Quaternion.Euler(0,angled?k*39:0,0);
 V origin=new V(k*(angled?19:42),0,angled?49:30.15f);
 void part(string c,float x,float y,float z,float w,float h,float d){
 add(c,cube,origin+rot*new V(k*x,y,z),new V(w,h,d),rot);}
 part(cream,len/2,10,8,len,20,16);
 part(stone,len/2,10,-.13f,len-4,12,.32f);
 for(int i=0;i<5;i++){
 float y=2.1f+i*3.7f;
 for(int j=0;j<(angled?8:10);j++){
 float x=(j+.5f)*len/(angled?8:10);
 part(glass,x,y,-.36f,2.94f,2.36f,.19f);
 part(S,x,y+.54f,-.51f,3,.11f,.1f);
 part(S,x,y,-.5f,.085f,2.36f,.12f);
 part(T,x,y-1.21f,-.51f,3.1f,.12f,.35f);
 if(j%2==0&&i>0&&i<4)part(T,x+.95f,y-1.48f,-.62f,.88f,.52f,.52f);
 part(T,x,20.62f,0,.12f,1.3f,.14f);}
 if(i<4)part(stone,len/2,y+1.73f,-.54f,len-4,.82f,.29f);}
 part(T,len/2,21.26f,0,len,.17f,.48f);
 part(S,len/2,20,8,len,.22f,15);
 }
 static void block(int id,float px,float py,float w,float d,int n,bool solar=false,bool low=false){
 flush("Block"+id,true);
 float x=(px-322)*.389f,z=(768-py)*.389f,h=n*3.45f;
 box(cream,x,h/2,z,w,h,d);box(S,x,h+.13f,z,w+.45f,.26f,d+.45f);
 foreach(int k in new[]{-1,1}){
 float f=z+k*d/2;
 box(low?cream:solar?"DFC6B4":brick,x+k*w/2,h/2,z,.26f,h,d);
 for(int j=0;j<n;j++){
 float y=1.86f+j*3.45f;
 if(!solar&&!low)box(brick,x,y-1.34f,f,w-12,.76f,.36f);
 for(float i=-w/2+2;i<w/2-1;i+=3.3f){
 box(glass,x+i,y,f,2,2,.29f);box(T,x+i,y,f+k*.17f,.078f,2,.08f);}
 for(float i=-d/2+3;i<d/2-1;i+=4.6f)box(glass,x+k*w/2,y,z+i,.4f,1.85f,1.32f);}
 if(!low&&!solar)box(brick,x+k*(w/2-6),h/2,f,2.23f,h,.54f);
 if(solar&&k==1)for(float i=-w/2+2;i<w/2-1;i+=2.5f)for(int j=0;j<3;j++){
 box("31536A",x+i,h+1,z+j*4-5,2.4f,.16f,3.6f,-20);
 box(T,x+i,h+.6f,z+j*4-4,2.3f,1.14f,.08f);}
 }
 box(cream,x+w*.36f,h+.86f,z,5,1.8f,5);
 }
 public static void Build(){
 var scene=EditorSceneManager.OpenScene("Assets/CampusSports.unity");
 foreach(var go in scene.GetRootGameObjects())if("ABCDE".Contains(go.name.Substring(0,1))&&go.name[1]==' ')Object.DestroyImmediate(go);
 var tmp=GameObject.CreatePrimitive(PrimitiveType.Cube);cube=tmp.GetComponent<MeshFilter>().sharedMesh;Object.DestroyImmediate(tmp);
 root=new GameObject("A B 正门与主楼").transform;root.position=new V(-119.812f,0,-127.592f);
 gate();main();foreach(int k in new[]{1,-1}){wing(k,true);wing(k,false);}flush("Back",true); for(int i=0;i<5;i++)for(int j=-5;j<=5;j++){
 box(glass,j*3.45f,2+i*4,69,2.4f,2.6f,.32f);
 box(T,j*3.45f,2+i*4,69.2f,.1f,2.6f,.12f);}
 flush("Trees",true);
 var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);var mesh=sphere.GetComponent<MeshFilter>().sharedMesh;
 Random.InitState(82);
 foreach(int z in new[]{89,126,181,220,253,273})for(int x=-88;x<=89;x+=7){
 if(Mathf.Abs(x)<7||x>81&&z>180)continue;
 float h=Random.Range(5f,9f);
 box("624B36",x,h*.36f,z,.33f,h*.72f,.33f);
 for(int k=-1;k<=1;k++)add(k==0?"397052":k==1?"4C8054":"56895B",mesh,new V(x+k*1.35f,h*.76f-Mathf.Abs(k),z+Random.Range(-1f,1f)),new V(4,h*.75f,4),Quaternion.identity);}
 Object.DestroyImmediate(sphere);flush("Final");
 PrefabUtility.SaveAsPrefabAssetAndConnect(root.gameObject,dir+"Front.prefab",InteractionMode.AutomatedAction);
 var front=root;root=new GameObject("后排楼群 · 位置及用途待核实").transform;root.position=front.position;
 block(1,191,490,60,20,5);block(2,454,504,64,17,5);block(3,182,366,62,19,3,false,true);block(4,455,376,49,20,5);
 block(5,202,119,66,18,6,true);block(6,446,131,68,19,6,true);block(7,203,235,70,19,6,true);block(8,420,246,54,18,6,true);block(9,579,222,30,50,4,false,true);flush("End",true);
 PrefabUtility.SaveAsPrefabAssetAndConnect(root.gameObject,dir+"Blocks.prefab",InteractionMode.AutomatedAction);
 var cam=GameObject.Find("Main Camera").GetComponent<Camera>();QualitySettings.shadowDistance=220;
 var sun=GameObject.Find("Sun").GetComponent<Light>();sun.transform.rotation=Quaternion.Euler(38,-28,0);sun.intensity=.68f;
 shot(cam,"CampusView",new V(-138,144,-144),new V(68,0,141),52);
 shot(cam,"Rear",new V(-135,72,326),new V(33,7,174),42);
 shot(cam,"Entrance",new V(0,2.5f,-43),new V(0,12,42),45);
 EditorSceneManager.SaveScene(scene,"Assets/CampusEntrance.unity");AssetDatabase.SaveAssets();}
}

