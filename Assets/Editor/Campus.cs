using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
public static class Campus {
 const float s=.389f;
 static Transform group;
 static Material white,trim,glass,pave,grass,line;
 static Material Mat(string name,string hex){
 ColorUtility.TryParseHtmlString("#"+hex,out var c);
 var m=new Material(Shader.Find("Standard")); m.color=c;m.SetFloat("_Glossiness",.06f);
 AssetDatabase.CreateAsset(m,"Assets/"+name+".mat");return m;}
 static void Group(string name){group=new GameObject(name).transform;}
 static GameObject Box(float x,float y,float w,float d,float bottom,float h,Material m,float angle=0,bool round=false){
 var o=GameObject.CreatePrimitive(round?PrimitiveType.Cylinder:PrimitiveType.Cube);
 o.name=m.name;o.transform.parent=group;o.transform.position=new Vector3((x-630)*s,bottom+h/2,(440-y)*s);
 o.transform.localScale=new Vector3(w*s,round?h/2:h,d*s);o.transform.rotation=Quaternion.Euler(0,angle,0);
 o.GetComponent<Renderer>().sharedMaterial=m;return o;}
 static void Hall(float x,float y,float w,float d,int floors,float a=0){
 float h=floors*3.6f;
 Box(x,y,w,d,0,h,white,a);Box(x,y,w+3,d+3,h,.48f,trim,a);
 Box(x,y,w-3,d-3,h+.48f,.12f,white,a);
 for(int i=0;i<floors;i++)Box(x,y,w+.45f,d+.45f,i*3.6f+1.3f,1.42f,glass,a);}
 static void Oval(float r,float b,Material m){
 Box(880,630,200,2*r,b,.009f,m);
 foreach(int x in new[]{780,980})Box(x,630,2*r,2*r,b,.009f,m,0,true);}
 [MenuItem("Campus/Generate new scene")]
 public static void Build(){
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 white=Mat("Facade","FFF7E7");trim=Mat("Roof","738990");glass=Mat("Windows","557483");pave=Mat("Plaza","DCCFB9");grass=Mat("Lawn","87AF80");line=Mat("Lines","FFFFFF");
 Group("00 地面与道路");
 var ground=Box(632.5f,440,1265,880,-1,1,grass);
 var photo=Mat("Satellite","FFFFFF");photo.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Satellite.jpg");
 var plane=GameObject.CreatePrimitive(PrimitiveType.Plane);plane.name="卫星底图 · 勾选显示";plane.transform.localScale=new Vector3(126.5f*s,1,88*s);plane.transform.position=Vector3.up*.27f;plane.transform.rotation=Quaternion.Euler(0,180,0);plane.GetComponent<Renderer>().sharedMaterial=photo;plane.SetActive(false);
 Box(324,425,36,748,0,.05f,pave);Box(610,549,32,493,0,.05f,pave);
 Box(340,325,566,28,0,.06f,pave);Box(322,700,473,104,0,.07f,pave);
 Box(322,439,87,87,0,.08f,pave,0,true);Box(322,439,31,31,.08f,.4f,grass,0,true);
 Box(325,185,474,30,0,.08f,pave);Box(320,440,495,16,0,.05f,pave);
 Box(832,411,387,175,0,.06f,pave);
 Group("A 校门");foreach(int x in new[]{269,375}){Box(x,768,42,25,0,4,white);Box(x,768,46,29,4,.45f,trim);}
 foreach(int x in new[]{296,348})Box(x,768,6,9,0,6,white);
 Box(322,768,63,10,6,1,trim);
 Group("B 教学楼");Hall(191,490,155,51,5);Hall(454,504,165,39,5);Hall(401,479,61,22,5);Hall(510,484,58,15,5);
 Hall(319,609,105,58,5);Hall(172,650,97,44,5);Hall(458,654,103,43,5);Hall(242,632,84,37,5,-39);Hall(392,634,83,37,5,39);
 Group("C 教学楼");Hall(182,366,161,50,5);Hall(455,376,126,53,5);
 Group("D 男女寝室");Hall(202,119,170,47,6);Hall(446,131,175,49,6);Hall(203,235,180,48,6);Hall(420,246,138,46,6);
 Group("E 食堂");Hall(579,222,78,129,3);
 Group("F 体育馆");Hall(769,428,158,117,4);Hall(878,432,54,109,2);
 Group("G 操场");var red=Mat("Track","BF624C");var turf=Mat("Turf","458559");
 Oval(125,.01f,red);for(int i=0;i<7;i++){Oval(124-i*3,.04f+.02f*i,line);Oval(123.3f-i*3,.05f+.02f*i,red);}Oval(103,.19f,turf);
 foreach(int x in new[]{750,880,1010})Box(x,630,1,166,.22f,.02f,line);
 foreach(int y in new[]{547,713})Box(880,y,261,1,.22f,.02f,line);
 Box(880,630,50,50,.22f,.01f,line,0,true);Box(880,630,48,48,.23f,.01f,turf,0,true);
 foreach(int x in new[]{773,987}){Box(x,630,1,91,.22f,.02f,line);foreach(int y in new[]{585,675})Box((x+(x<880?-11:11)),y,23,1,.22f,.02f,line);}
 var sun=new GameObject("Sun").AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(52,-35,0);sun.shadows=LightShadows.Soft;sun.intensity=.76f;
 RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.38f,.4f,.44f);
 var cam=new GameObject("Main Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.orthographic=true;cam.orthographicSize=197;cam.transform.position=new Vector3(-60,420,-280);cam.transform.LookAt(Vector3.zero);cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.15f,.23f,.26f);
 AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,AssetDatabase.GenerateUniqueAssetPath("Assets/Campus.unity"));
 var rt=new RenderTexture(1500,1050,24);cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;var tex=new Texture2D(1500,1050,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1500,1050),0,0);tex.Apply();File.WriteAllBytes("../Campus.png",tex.EncodeToPNG());cam.targetTexture=null;RenderTexture.active=null;
 }}

