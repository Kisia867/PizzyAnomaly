using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PizzyMenuController : MonoBehaviour
{
    Camera cam; Light neon; CanvasGroup menuGroup, settingsGroup, fadeGroup; Image fadeImage;
    Font font; float time; bool settingsOpen; Material worldTemplate,uiTemplate,particleTemplate; Toggle fullscreenToggle; PizzyMenuStyle style; static Sprite buttonSprite;
    Material M(Color c,float emission=0){var shader=worldTemplate!=null?worldTemplate.shader:Shader.Find("Standard");if(shader==null)shader=Shader.Find("Unlit/Color");if(shader==null)shader=Shader.Find("Sprites/Default");if(shader==null)throw new System.InvalidOperationException("No supported shader is available in this build.");var m=worldTemplate!=null?new Material(worldTemplate):new Material(shader);m.color=c;if(emission>0&&m.HasProperty("_EmissionColor")){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*emission);}return m;}
    GameObject C(string n,Vector3 p,Vector3 s,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.position=p;g.transform.localScale=s;g.GetComponent<Renderer>().sharedMaterial=m;return g;}
    void Start(){Debug.Log("PIZZY_START_BEGIN");gameObject.AddComponent<PizzyAutoUpdater>();style=Resources.Load<PizzyMenuStyle>("PizzyMenuStyle");worldTemplate=Resources.Load<Material>("PizzyStandard");uiTemplate=Resources.Load<Material>("PizzyUI");particleTemplate=Resources.Load<Material>("PizzyParticle");Debug.Log("PIZZY_MATERIALS world="+(worldTemplate!=null?worldTemplate.shader.name:"NULL")+" ui="+(uiTemplate!=null?uiTemplate.shader.name:"NULL"));Application.targetFrameRate=60;BuildWorld();Debug.Log("PIZZY_WORLD_READY");BuildUI();Debug.Log("PIZZY_UI_READY");StartCoroutine(Intro());}
    void BuildWorld()
    {
        var floor=M(new Color(.07f,.065f,.06f));var a=M(new Color(.19f,.14f,.12f));var b=M(new Color(.035f,.04f,.045f));
        var wall=M(new Color(.12f,.105f,.1f));var wood=M(new Color(.24f,.105f,.055f));var metal=M(new Color(.16f,.19f,.2f));
        var glass=M(new Color(.025f,.075f,.09f));var red=M(new Color(1f,.16f,.06f),2.3f);var amber=M(new Color(1f,.48f,.12f),2f);
        C("Floor",new Vector3(0,-.2f,1),new Vector3(15,.3f,17),floor);
        for(int x=-7;x<8;x++)for(int z=-7;z<9;z++)C("Floor tile",new Vector3(x*.92f,-.015f,z*.92f),new Vector3(.9f,.035f,.9f),((x+z)&1)==0?a:b);
        C("Back wall",new Vector3(0,3.2f,8.2f),new Vector3(15,6.8f,.35f),wall);
        C("Left wall",new Vector3(-7.35f,3.2f,1),new Vector3(.35f,6.8f,14),wall);
        C("Right wall",new Vector3(7.35f,3.2f,1),new Vector3(.35f,6.8f,14),wall);
        C("Ceiling",new Vector3(0,6.65f,1),new Vector3(15,.25f,14),wall);
        C("Service counter",new Vector3(-1.9f,.78f,1.9f),new Vector3(5.1f,1.55f,1.05f),wood);
        C("Counter top",new Vector3(-1.9f,1.58f,1.9f),new Vector3(5.3f,.16f,1.18f),metal);
        C("Kitchen island",new Vector3(3.2f,.65f,4.2f),new Vector3(3.1f,1.3f,1.25f),metal);
        C("Pizza oven",new Vector3(4.8f,1.35f,6.2f),new Vector3(2.1f,2.7f,1.5f),metal);
        C("Oven window",new Vector3(4.8f,1.2f,5.42f),new Vector3(1.35f,1.25f,.08f),glass);
        C("Oven glow",new Vector3(4.8f,1.25f,5.35f),new Vector3(.95f,.75f,.025f),amber);
        C("Shelf",new Vector3(3.4f,3.1f,7.55f),new Vector3(5.2f,.12f,.55f),wood);
        C("Front window",new Vector3(-5.4f,3.1f,7.98f),new Vector3(2.4f,2.5f,.08f),glass);
        C("Window frame",new Vector3(-5.4f,3.1f,7.88f),new Vector3(.1f,2.7f,.1f),amber);
        C("Neon sign backing",new Vector3(0,4.75f,7.94f),new Vector3(4.9f,1.25f,.12f),metal);
        var sign=new GameObject("Neon PIZZY");sign.transform.position=new Vector3(0,4.8f,7.82f);
        var tm=sign.AddComponent<TextMesh>();tm.text="PIZZY";tm.fontSize=100;tm.characterSize=.018f;tm.anchor=TextAnchor.MiddleCenter;tm.alignment=TextAlignment.Center;tm.color=new Color(1,.3f,.12f);
        neon=new GameObject("Neon glow").AddComponent<Light>();neon.type=LightType.Point;neon.color=new Color(1,.16f,.07f);neon.intensity=3.1f;neon.range=8;neon.transform.position=new Vector3(0,4.6f,6.8f);
        for(int i=0;i<4;i++){var l=new GameObject("Warm ceiling lamp").AddComponent<Light>();l.type=LightType.Point;l.color=new Color(1,.62f,.38f);l.intensity=2;l.range=7;l.transform.position=new Vector3(-4.5f+i*3,5.95f,1);}
        var cg=new GameObject("Camera rig");var go=new GameObject("Main Camera");go.tag="MainCamera";cam=go.AddComponent<Camera>();cam.fieldOfView=54;cam.farClipPlane=100;go.transform.SetParent(cg.transform);go.transform.position=new Vector3(0,4.1f,-12.7f);go.transform.LookAt(new Vector3(0,2.2f,2.2f));
        var dl=new GameObject("Ambient light").AddComponent<Light>();dl.type=LightType.Directional;dl.color=new Color(.55f,.62f,.78f);dl.intensity=.42f;dl.transform.rotation=Quaternion.Euler(35,-25,0);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.22f,.23f,.27f);RenderSettings.fog=true;RenderSettings.fogColor=new Color(.045f,.055f,.075f);RenderSettings.fogMode=FogMode.Exponential;RenderSettings.fogDensity=.018f;
        var dust=new GameObject("Floating dust").AddComponent<ParticleSystem>();var dustRenderer=dust.GetComponent<ParticleSystemRenderer>();if(particleTemplate!=null)dustRenderer.material=particleTemplate;else if(worldTemplate!=null)dustRenderer.material=worldTemplate;dustRenderer.renderMode=ParticleSystemRenderMode.Billboard;var main=dust.main;main.loop=true;main.startLifetime=9;main.startSpeed=.12f;main.startSize=new ParticleSystem.MinMaxCurve(.025f,.075f);main.startColor=new Color(1,.62f,.32f,.42f);main.maxParticles=110;main.simulationSpace=ParticleSystemSimulationSpace.World;var emission=dust.emission;emission.rateOverTime=13;var shape=dust.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(13,5,13);dust.transform.position=new Vector3(0,2.6f,1);
    }
    void BuildUI()
    {
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");if(font==null)font=Resources.GetBuiltinResource<Font>("Arial.ttf");
        if(FindObjectOfType<EventSystem>()==null)new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        var root=new GameObject("Pizzy UI",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var sc=root.GetComponent<CanvasScaler>();sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;sc.referenceResolution=new Vector2(1920,1080);sc.matchWidthOrHeight=.5f;
        var shade=Panel(root.transform,"Atmosphere",new Color(.01f,.015f,.025f,.5f));Stretch(shade.rectTransform);
        var vignette=Panel(root.transform,"Left vignette",new Color(.01f,.015f,.025f,.7f));vignette.rectTransform.anchorMin=Vector2.zero;vignette.rectTransform.anchorMax=new Vector2(.48f,1);vignette.rectTransform.offsetMin=Vector2.zero;vignette.rectTransform.offsetMax=Vector2.zero;
        var title=Text(root.transform,"PIZZY ANOMALY",58,FontStyle.Bold,new Color(1,.83f,.65f));title.rectTransform.anchorMin=title.rectTransform.anchorMax=new Vector2(.5f,.84f);title.rectTransform.sizeDelta=new Vector2(1000,90);title.alignment=TextAnchor.MiddleCenter;
        var sub=Text(root.transform,"NIGHT SHIFT  /  EST. 1987",16,FontStyle.Normal,new Color(.83f,.43f,.27f));sub.rectTransform.anchorMin=sub.rectTransform.anchorMax=new Vector2(.5f,.785f);sub.rectTransform.sizeDelta=new Vector2(500,32);sub.alignment=TextAnchor.MiddleCenter;
        var menu=new GameObject("Main menu",typeof(RectTransform),typeof(CanvasGroup));menu.transform.SetParent(root.transform,false);menuGroup=menu.GetComponent<CanvasGroup>();var mr=menu.GetComponent<RectTransform>();mr.anchorMin=style!=null?style.menuAnchorMin:new Vector2(.07f,.23f);mr.anchorMax=style!=null?style.menuAnchorMax:new Vector2(.37f,.68f);mr.offsetMin=mr.offsetMax=Vector2.zero;
        AddMenuButton(menu.transform,"PLAY","\u0418\u0413\u0420\u0410\u0422\u042c",false,null);
        AddMenuButton(menu.transform,"SETTINGS","\u041d\u0410\u0421\u0422\u0420\u041e\u0419\u041a\u0418",true,()=>Settings(true));
        AddMenuButton(menu.transform,"EXIT","\u0412\u042b\u0419\u0422\u0418 \u0418\u0417 \u0418\u0413\u0420\u042b",true,()=>StartCoroutine(Exit()));
        var footer=Text(root.transform,"P I Z Z Y   A N O M A L Y     -     INTERNAL BUILD  0.1",13,FontStyle.Normal,new Color(.58f,.61f,.65f));footer.rectTransform.anchorMin=new Vector2(.04f,.035f);footer.rectTransform.anchorMax=new Vector2(.55f,.075f);footer.rectTransform.offsetMin=footer.rectTransform.offsetMax=Vector2.zero;footer.alignment=TextAnchor.MiddleLeft;
        var panel=Panel(root.transform,"Settings panel",style!=null?style.settingsPanel:new Color(.025f,.035f,.045f,.97f));var pr=panel.rectTransform;pr.anchorMin=new Vector2(.55f,.2f);pr.anchorMax=new Vector2(.91f,.72f);pr.offsetMin=pr.offsetMax=Vector2.zero;
        settingsGroup=panel.gameObject.AddComponent<CanvasGroup>();settingsGroup.alpha=0;settingsGroup.interactable=false;settingsGroup.blocksRaycasts=false;
        var outline=panel.gameObject.AddComponent<Outline>();outline.effectColor=new Color(1,.25f,.12f,.75f);outline.effectDistance=new Vector2(2,-2);
        var st=Text(panel.transform,"\u041d\u0410\u0421\u0422\u0420\u041e\u0419\u041a\u0418",30,FontStyle.Bold,new Color(1,.77f,.57f));st.rectTransform.anchorMin=new Vector2(.08f,.78f);st.rectTransform.anchorMax=new Vector2(.92f,.96f);st.rectTransform.offsetMin=st.rectTransform.offsetMax=Vector2.zero;st.alignment=TextAnchor.MiddleLeft;
        var vl=Text(panel.transform,"\u0413\u0420\u041e\u041c\u041a\u041e\u0421\u0422\u042c",17,FontStyle.Bold,Color.white);vl.rectTransform.anchorMin=new Vector2(.08f,.57f);vl.rectTransform.anchorMax=new Vector2(.92f,.68f);vl.rectTransform.offsetMin=vl.rectTransform.offsetMax=Vector2.zero;vl.alignment=TextAnchor.MiddleLeft;
        var sg=new GameObject("Volume slider",typeof(RectTransform),typeof(Slider));sg.transform.SetParent(panel.transform,false);var sr=sg.GetComponent<RectTransform>();sr.anchorMin=new Vector2(.08f,.44f);sr.anchorMax=new Vector2(.92f,.54f);sr.offsetMin=sr.offsetMax=Vector2.zero;
        var bg=Panel(sg.transform,"Background",new Color(.15f,.17f,.19f,1));Stretch(bg.rectTransform);
        var fa=new GameObject("Fill Area",typeof(RectTransform));fa.transform.SetParent(sg.transform,false);var far=fa.GetComponent<RectTransform>();far.anchorMin=new Vector2(.02f,.35f);far.anchorMax=new Vector2(.98f,.65f);far.offsetMin=far.offsetMax=Vector2.zero;
        var fill=Panel(fa.transform,"Fill",new Color(1,.28f,.12f,1));Stretch(fill.rectTransform);
        var ha=new GameObject("Handle Area",typeof(RectTransform));ha.transform.SetParent(sg.transform,false);var har=ha.GetComponent<RectTransform>();har.anchorMin=new Vector2(.02f,0);har.anchorMax=new Vector2(.98f,1);har.offsetMin=har.offsetMax=Vector2.zero;
        var handle=Panel(ha.transform,"Handle",new Color(1,.82f,.68f,1));handle.rectTransform.sizeDelta=new Vector2(18,18);
        var slider=sg.GetComponent<Slider>();slider.fillRect=fill.rectTransform;slider.handleRect=handle.rectTransform;slider.targetGraphic=handle;slider.value=AudioListener.volume;slider.onValueChanged.AddListener(v=>AudioListener.volume=v);
        var fs=Text(panel.transform,"\u041f\u041e\u041b\u041d\u041e\u042d\u041a\u0420\u0410\u041d\u041d\u042b\u0419 \u0420\u0415\u0416\u0418\u041c",17,FontStyle.Bold,Color.white);fs.rectTransform.anchorMin=new Vector2(.08f,.27f);fs.rectTransform.anchorMax=new Vector2(.7f,.38f);fs.rectTransform.offsetMin=fs.rectTransform.offsetMax=Vector2.zero;fs.alignment=TextAnchor.MiddleLeft;
        var tg=new GameObject("Fullscreen toggle",typeof(RectTransform),typeof(Toggle));tg.transform.SetParent(panel.transform,false);var tr=tg.GetComponent<RectTransform>();tr.anchorMin=new Vector2(.78f,.29f);tr.anchorMax=new Vector2(.92f,.37f);tr.offsetMin=tr.offsetMax=Vector2.zero;
        var tbg=Panel(tg.transform,"Background",new Color(.15f,.17f,.19f,1));Stretch(tbg.rectTransform);var check=Panel(tg.transform,"Checkmark",new Color(1,.28f,.12f,1));check.rectTransform.anchorMin=new Vector2(.12f,.12f);check.rectTransform.anchorMax=new Vector2(.88f,.88f);check.rectTransform.offsetMin=check.rectTransform.offsetMax=Vector2.zero;
        var toggle=tg.GetComponent<Toggle>();fullscreenToggle=toggle;toggle.targetGraphic=tbg;toggle.graphic=check;toggle.isOn=Screen.fullScreen;toggle.onValueChanged.AddListener(v=>Screen.fullScreen=v);
        AddPanelButton(panel.transform,"\u0417\u0410\u041a\u0420\u042b\u0422\u042c",()=>Settings(false));
        fadeImage=Panel(root.transform,"Screen fade",Color.black);Stretch(fadeImage.rectTransform);fadeImage.transform.SetAsLastSibling();fadeGroup=fadeImage.gameObject.AddComponent<CanvasGroup>();fadeGroup.alpha=1;fadeGroup.blocksRaycasts=false;fadeImage.raycastTarget=false;
    }
    Image Panel(Transform p,string n,Color c){var g=new GameObject(n,typeof(RectTransform),typeof(Image));g.transform.SetParent(p,false);var i=g.GetComponent<Image>();i.color=c;if(uiTemplate!=null)i.material=uiTemplate;return i;}
    void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}
    Text Text(Transform p,string s,int size,FontStyle style,Color c){var g=new GameObject(s,typeof(RectTransform),typeof(Text));g.transform.SetParent(p,false);var t=g.GetComponent<Text>();t.text=s;t.font=font;if(uiTemplate!=null)t.material=uiTemplate;t.fontSize=size;t.fontStyle=style;t.color=c;t.alignment=TextAnchor.MiddleCenter;t.horizontalOverflow=HorizontalWrapMode.Overflow;t.verticalOverflow=VerticalWrapMode.Overflow;return t;}
    void AddMenuButton(Transform p,string id,string label,bool active,UnityEngine.Events.UnityAction action)
    {
        var g=new GameObject(id,typeof(RectTransform),typeof(Image),typeof(Button),typeof(MenuButtonFx));g.transform.SetParent(p,false);g.GetComponent<MenuButtonFx>().style=style;var r=g.GetComponent<RectTransform>();r.anchorMin=new Vector2(.5f,1);r.anchorMax=new Vector2(.5f,1);r.pivot=new Vector2(.5f,1);int i=p.childCount-1;r.anchoredPosition=new Vector2(0,-i*(style!=null?style.buttonSpacing:92f));r.sizeDelta=style!=null?style.buttonSize:new Vector2(520,70);
        var im=g.GetComponent<Image>();if(uiTemplate!=null)im.material=uiTemplate;if(buttonSprite==null)buttonSprite=CreateButtonSprite();im.sprite=buttonSprite;im.type=Image.Type.Sliced;im.color=active?(style!=null?style.buttonNormal:new Color(.075f,.09f,.105f,.96f)):(style!=null?style.buttonDisabled:new Color(.045f,.05f,.06f,.72f));var b=g.GetComponent<Button>();b.interactable=active;if(action!=null)b.onClick.AddListener(action);
        var accent=Panel(g.transform,"Accent",active?(style!=null?style.buttonAccent:new Color(1,.30f,.12f,1)):new Color(.28f,.29f,.31f,.6f));accent.rectTransform.anchorMin=Vector2.zero;accent.rectTransform.anchorMax=new Vector2(0,1);accent.rectTransform.sizeDelta=new Vector2(5,0);
        var t=Text(g.transform,label,24,FontStyle.Bold,active?(style!=null?style.buttonText:new Color(.98f,.92f,.85f)):(style!=null?style.disabledText:new Color(.48f,.49f,.5f)));t.rectTransform.anchorMin=new Vector2(.1f,0);t.rectTransform.anchorMax=new Vector2(.9f,1);t.rectTransform.offsetMin=t.rectTransform.offsetMax=Vector2.zero;t.alignment=TextAnchor.MiddleLeft;
    }
    void AddPanelButton(Transform p,string label,UnityEngine.Events.UnityAction action){var g=new GameObject(label,typeof(RectTransform),typeof(Image),typeof(Button),typeof(MenuButtonFx));g.transform.SetParent(p,false);g.GetComponent<MenuButtonFx>().style=style;var r=g.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.12f);r.sizeDelta=new Vector2(300,70);var im=g.GetComponent<Image>();if(uiTemplate!=null)im.material=uiTemplate;if(buttonSprite==null)buttonSprite=CreateButtonSprite();im.sprite=buttonSprite;im.type=Image.Type.Sliced;im.color=style!=null?style.buttonNormal:new Color(.15f,.07f,.06f,.95f);var b=g.GetComponent<Button>();b.onClick.AddListener(action);var t=Text(g.transform,label,19,FontStyle.Bold,new Color(1,.8f,.68f));Stretch(t.rectTransform);}
    Sprite CreateButtonSprite(){const int w=128,h=64;var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);tex.name="Pizzy rounded button";tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;for(int y=0;y<h;y++)for(int x=0;x<w;x++){float dx=Mathf.Max(0,10-Mathf.Min(x,w-1-x));float dy=Mathf.Max(0,10-Mathf.Min(y,h-1-y));float d=Mathf.Sqrt(dx*dx+dy*dy);float a=d>10?0:1;bool edge=x<2||x>w-3||y<2||y>h-3;Color c=edge?new Color(1f,.32f,.14f,a):new Color(1f,1f,1f,a);tex.SetPixel(x,y,c);}tex.Apply();return Sprite.Create(tex,new Rect(0,0,w,h),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(16,16,16,16));}
    IEnumerator Intro(){float t=0;while(t<1.6f){t+=Time.unscaledDeltaTime;fadeGroup.alpha=1-Mathf.SmoothStep(0,1,t/1.6f);menuGroup.alpha=Mathf.SmoothStep(0,1,t/1.2f);yield return null;}fadeGroup.alpha=0;menuGroup.alpha=1;}
    void Settings(bool open){if(settingsOpen==open)return;settingsOpen=open;StartCoroutine(SettingsAnim(open));}
    IEnumerator SettingsAnim(bool open){settingsGroup.interactable=open;settingsGroup.blocksRaycasts=open;float a=settingsGroup.alpha,b=open?1:0,t=0;while(t<.28f){t+=Time.unscaledDeltaTime;settingsGroup.alpha=Mathf.Lerp(a,b,Mathf.SmoothStep(0,1,t/.28f));yield return null;}settingsGroup.alpha=b;}
    IEnumerator Exit(){float t=0;while(t<.8f){t+=Time.unscaledDeltaTime;fadeGroup.alpha=Mathf.Clamp01(t/.8f);yield return null;}Application.Quit();}
    void Update(){if(Input.GetKeyDown(KeyCode.F11)){bool next=!Screen.fullScreen;Screen.fullScreen=next;if(fullscreenToggle!=null)fullscreenToggle.SetIsOnWithoutNotify(next);}if(Input.GetKeyDown(KeyCode.Escape)&&settingsOpen)Settings(false);time+=Time.unscaledDeltaTime;if(cam){var p=cam.transform.position;p.y=4.1f+Mathf.Sin(time*.28f)*.055f;p.x=Mathf.Sin(time*.16f)*.09f;cam.transform.position=p;}if(neon)neon.intensity=3.1f+Mathf.Sin(time*2.1f)*.12f+(Mathf.Sin(time*13f)>.995f?-.65f:0);}
}
public class MenuButtonFx : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public PizzyMenuStyle style; RectTransform r;Image img;bool hover;void Awake(){r=GetComponent<RectTransform>();img=GetComponent<Image>();}
    public void OnPointerEnter(PointerEventData e){hover=true;}public void OnPointerExit(PointerEventData e){hover=false;}
    void Update(){if(!r)return;var b=GetComponent<Button>();bool enabled=b==null||b.interactable;float s=hover&&enabled?1.035f:1f;r.localScale=Vector3.Lerp(r.localScale,Vector3.one*s,Time.unscaledDeltaTime*12f);if(img){var c=!enabled?new Color(.045f,.05f,.06f,.65f):(hover?(style!=null?style.buttonHover:new Color(.20f,.105f,.075f,1f)):(style!=null?style.buttonNormal:new Color(.075f,.09f,.105f,.96f)));img.color=Color.Lerp(img.color,c,Time.unscaledDeltaTime*10f);}}
}









[executed on device: DESKTOP-J3FNV3N (ff5513bb-4770-469b-87dc-d37be3ad160a)]