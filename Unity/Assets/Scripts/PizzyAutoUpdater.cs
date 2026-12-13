using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
[Serializable] public class PizzyUpdateManifest { public string version; public string downloadUrl; public string sha256; }
public class PizzyAutoUpdater : MonoBehaviour
{
 const string ManifestUrl="https://raw.githubusercontent.com/Kisia867/PizzyAnomaly/main/latest.json";
 Canvas canvas; CanvasGroup group; Text countdown; bool updateStarting;
 IEnumerator Start(){UnityEngine.Debug.Log("PIZZY_UPDATE_CHECK_START");yield return new WaitForSecondsRealtime(1.2f);yield return CheckForUpdate();}
 IEnumerator CheckForUpdate(){
  using(var req=UnityWebRequest.Get(ManifestUrl+"?cache="+DateTime.UtcNow.Ticks)){
   req.timeout=8;yield return req.SendWebRequest();
   if(req.result!=UnityWebRequest.Result.Success){UnityEngine.Debug.LogWarning("PIZZY_UPDATE_CHECK_FAILED: "+req.error);yield break;}
   PizzyUpdateManifest data=null;try{data=JsonUtility.FromJson<PizzyUpdateManifest>(req.downloadHandler.text);}catch(Exception e){UnityEngine.Debug.LogWarning("PIZZY_UPDATE_MANIFEST_INVALID: "+e.Message);}
   if(data==null||string.IsNullOrEmpty(data.version)||string.IsNullOrEmpty(data.downloadUrl)||string.IsNullOrEmpty(data.sha256)){UnityEngine.Debug.Log("PIZZY_UPDATE_NO_PUBLISHED_PACKAGE");yield break;}
   Version latest,current;if(!Version.TryParse(data.version,out latest)||!Version.TryParse(Application.version,out current)){UnityEngine.Debug.LogWarning("PIZZY_UPDATE_VERSION_INVALID");yield break;}if(latest<=current){UnityEngine.Debug.Log("PIZZY_UPDATE_UP_TO_DATE "+Application.version);yield break;}
   if(!Regex.IsMatch(data.sha256,"^[a-fA-F0-9]{64}$")||!data.downloadUrl.StartsWith("https://github.com/Kisia867/PizzyAnomaly/releases/")){UnityEngine.Debug.LogWarning("PIZZY_UPDATE_MANIFEST_REJECTED");yield break;}
   UnityEngine.Debug.Log("PIZZY_UPDATE_AVAILABLE "+data.version);yield return ShowUpdate(data);
  }
 }
 void BuildOverlay(){
  var go=new GameObject("Pizzy Update Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=100;
  var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);
  var shade=Make(go.transform,"Shade",new Color(.005f,.008f,.014f,.82f));Stretch(shade.rectTransform);
  var panel=Make(go.transform,"Update panel",new Color(.025f,.035f,.05f,.98f));var pr=panel.rectTransform;pr.anchorMin=pr.anchorMax=new Vector2(.5f,.5f);pr.sizeDelta=new Vector2(850,410);
  var outline=panel.gameObject.AddComponent<Outline>();outline.effectColor=new Color(1,.27f,.12f,.95f);outline.effectDistance=new Vector2(3,-3);
  var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
  var title=MakeText(panel.transform,"ВНИМАНИЕ! ВЫШЛО ОБНОВЛЕНИЕ",34,font,new Color(1,.78f,.62f));title.rectTransform.anchorMin=new Vector2(.06f,.55f);title.rectTransform.anchorMax=new Vector2(.94f,.9f);title.rectTransform.offsetMin=title.rectTransform.offsetMax=Vector2.zero;
  countdown=MakeText(panel.transform,"ПЕРЕЗАПУСК И УСТАНОВКА ЧЕРЕЗ 5",27,font,Color.white);countdown.rectTransform.anchorMin=new Vector2(.06f,.2f);countdown.rectTransform.anchorMax=new Vector2(.94f,.52f);countdown.rectTransform.offsetMin=countdown.rectTransform.offsetMax=Vector2.zero;
  group=go.AddComponent<CanvasGroup>();group.alpha=0;
 }
 Image Make(Transform parent,string name,Color color){var g=new GameObject(name,typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);var i=g.GetComponent<Image>();i.color=color;return i;}
 Text MakeText(Transform parent,string value,int size,Font font,Color color){var g=new GameObject(value,typeof(RectTransform),typeof(Text));g.transform.SetParent(parent,false);var t=g.GetComponent<Text>();t.text=value;t.font=font;t.fontSize=size;t.fontStyle=FontStyle.Bold;t.color=color;t.alignment=TextAnchor.MiddleCenter;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;return t;}
 void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}
 IEnumerator ShowUpdate(PizzyUpdateManifest data){BuildOverlay();float fade=0;while(fade<.35f){fade+=Time.unscaledDeltaTime;group.alpha=Mathf.Clamp01(fade/.35f);yield return null;}for(int i=5;i>=0;i--){countdown.text="ПЕРЕЗАПУСК И УСТАНОВКА ЧЕРЕЗ "+i;if(i==0)break;float t=0;while(t<1f){t+=Time.unscaledDeltaTime;yield return null;}}countdown.text="УСТАНОВКА ОБНОВЛЕНИЯ...";StartInstaller(data);}
 void StartInstaller(PizzyUpdateManifest data){
  if(updateStarting)return;updateStarting=true;
  try{
   string source=Path.Combine(Application.streamingAssetsPath,"PizzyUpdater.ps1");if(!File.Exists(source))throw new FileNotFoundException("Не найден файл установщика обновлений.",source);
   string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PizzyStudio","PizzyUpdater");Directory.CreateDirectory(folder);string script=Path.Combine(folder,"PizzyUpdater.ps1");File.Copy(source,script,true);
   string install=Directory.GetParent(Application.dataPath).FullName;string exe=Path.Combine(install,Application.productName+".exe");
   string args="-NoProfile -ExecutionPolicy Bypass -File "+Quote(script)+" -ProcessId "+Process.GetCurrentProcess().Id+" -InstallDir "+Quote(install)+" -ExePath "+Quote(exe)+" -DownloadUrl "+Quote(data.downloadUrl)+" -ExpectedSha256 "+Quote(data.sha256);
   Process.Start(new ProcessStartInfo{FileName="powershell.exe",Arguments=args,UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=install});Application.Quit();
  }catch(Exception e){UnityEngine.Debug.LogError("PIZZY_UPDATER_START_FAILED: "+e);countdown.text="ОШИБКА ЗАПУСКА ОБНОВЛЕНИЯ. ПЕРЕЗАПУСТИТЕ ИГРУ.";updateStarting=false;}
 }
 string Quote(string s){return "\""+s.Replace("\"","\\\"")+"\"";}
}

[executed on device: DESKTOP-J3FNV3N (ff5513bb-4770-469b-87dc-d37be3ad160a)]