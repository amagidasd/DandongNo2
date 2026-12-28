using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
public class Day {
 const string d="Assets/Day/";
 static Transform root;
 static Dictionary<string,Material> library=new Dictionary<string,Material>();
 static Texture2D tex(string file)=>AssetDatabase.LoadAssetAtPath<Texture2D>(d+file);
 static void surface(Renderer r,string type,float size,Color tint,float rough=.18f){
 string key=r.sharedMaterial.name+type;
 if(!library.TryGetValue(key,out var mat)){
 mat=new Material(Shader.Find("Standard"));mat.color=tint;
 mat.mainTexture=tex(type+"Diffuse.jpg");mat.SetTexture("_BumpMap",tex(type+"nor_gl.jpg"));mat.EnableKeyword("_NORMALMAP");mat.SetFloat("_BumpScale",.62f);mat.SetFloat("_Glossiness",rough);
 AssetDatabase.CreateAsset(mat,d+key+".mat");library[key]=mat;}
 r.sharedMaterial=mat;
 var f=r.GetComponent<MeshFilter>();var mesh=Object.Instantiate(f.sharedMesh);var verts=mesh.vertices;var norm=mesh.normals;var uv=new Vector2[verts.Length];
 for(int i=0;i<verts.Length;i++){
 V p=f.transform.TransformPoint(verts[i]),n=f.transform.TransformDirection(norm[i]);
 if(Mathf.Abs(n.y)>.72f)uv[i]=new Vector2(p.x,p.z)/size;
 else uv[i]=new Vector2(V.Dot(p,V.Cross(n,V.up).normalized),p.y)/size;}
 mesh.uv=uv;mesh.RecalculateTangents();AssetDatabase.CreateAsset(mesh,d+"UV"+counter+++".asset");f.sharedMesh=mesh;
 }
 static int counter;
 public static void Build(){
 var scene=EditorSceneManager.OpenScene("Assets/CampusEntrance.unity");
 foreach(var file in Directory.GetFiles(d,"*nor_gl.jpg")){
 var imp=(TextureImporter)AssetImporter.GetAtPath(file.Replace((char)92,'/'));if(imp.textureType!=TextureImporterType.NormalMap){imp.textureType=TextureImporterType.NormalMap;imp.SaveAndReimport();}}
 var hdr=tex("kloppenheim_06hdri.hdr");
 var sky=new Material(Shader.Find("Skybox/Panoramic"));sky.SetTexture("_MainTex",hdr);sky.SetFloat("_Exposure",.83f);AssetDatabase.CreateAsset(sky,d+"Sky.mat");RenderSettings.skybox=sky;
 var window=new Material(Shader.Find("Dandong/Window"));window.SetTexture("_Sky",hdr);AssetDatabase.CreateAsset(window,d+"Glass.mat");
 foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
 var m=r.sharedMaterial;if(!m||m.shader.name!="Standard")continue;
 string s=m.name;var c=m.color;
 switch(s){
 case "294152":case "385563":r.sharedMaterial=window;break;
 case "755247":case "493939":surface(r,"granite_tile",3.6f,c*2.85f,.36f);break;
 case "77777A":surface(r,"clean_asphalt",3,new Color(1.44f,1.41f,1.4f));break;
 case "B8B2A7":case "Plaza":case "D5CEBC":surface(r,"rectangular_paving",5,new Color(1.31f,1.42f,1.53f));break;
 case "Lawn":case "668168":surface(r,"grass_ground",5,new Color(.84f,1.27f,.76f));break;
 case "629A48":case "89B750":surface(r,"grass_ground",3.6f,new Color(.84f,1.6f,.77f)*(s=="629A48"?.82f:1.05f));break;
 case "B54B42":surface(r,"rubberized_track",2.5f,new Color(1.28f,1.02f,.99f));break;
 case "F1EEE7":case "C97364":case "BF766A":case "E57B4D":case "DFC6B4":case "FFF7E7":surface(r,"white_plaster_02",5,c*1.46f);break;
 }}
 var cam=GameObject.Find("Main Camera").GetComponent<Camera>();
 var sun=GameObject.Find("Sun").GetComponent<Light>();sun.transform.rotation=Quaternion.Euler(32,-52,0);sun.color=new Color(1,.91f,.79f);sun.intensity=.94f;sun.shadows=LightShadows.Soft;sun.shadowStrength=.84f;sun.shadowBias=.025f;sun.shadowNormalBias=.22f;
 RenderSettings.sun=sun;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
 RenderSettings.ambientSkyColor=new Color(.57f,.66f,.8f);RenderSettings.ambientEquatorColor=new Color(.39f,.43f,.5f);RenderSettings.ambientGroundColor=new Color(.33f,.31f,.29f);
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.00135f;RenderSettings.fogColor=new Color(.76f,.84f,.91f);
 QualitySettings.shadowDistance=150;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;QualitySettings.shadowCascades=4;
 root=GameObject.Find("FG 体育馆与操场").transform;
 shot(cam,"DayGym",new V(-67,2.3f,-14),new V(-37,6,52),45);
 shot(cam,"DayStand",new V(38,2.6f,5),new V(0,5,-55),38);
 root=GameObject.Find("A B 正门与主楼").transform;
 shot(cam,"DayCourt",new V(-32,2,7),new V(0,9,48),49);
 shot(cam,"DayGate",new V(0,2.5f,-43),new V(0,12,42),45);
 EditorSceneManager.SaveScene(scene,"Assets/CampusDay.unity");AssetDatabase.SaveAssets();}
 static void shot(Camera cam,string name,V pos,V target,float angle){
 cam.orthographic=false;cam.fieldOfView=angle;cam.transform.position=root.position+pos;cam.transform.LookAt(root.position+target);cam.clearFlags=CameraClearFlags.Skybox;cam.backgroundColor=new Color(.59f,.78f,.92f);
 var rt=new RenderTexture(1800,1050,24);rt.antiAliasing=4;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;var tex=new Texture2D(1800,1050,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1800,1050),0,0);tex.Apply();File.WriteAllBytes("../"+name+".png",tex.EncodeToPNG());cam.targetTexture=null;RenderTexture.active=null;}

}
