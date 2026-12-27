using UnityEngine;
using UnityEngine.UIElements;

public sealed class EscapeHud : MonoBehaviour
{
    public EscapeMission game;
    public VisualElement Root {get;private set;}
    private VisualElement play,modal,card;
    private Label objective,detail,health,ammo,status,prompt,notice,controls,title,body,reticle,enemyLabel;
    private Button primary,secondary,helpButton,musicButton,cityButton;
    private string modalMode="";
    private Color paper=new Color(.94f,.95f,.91f),ink=new Color(.06f,.12f,.17f),cyan=new Color(.16f,.85f,.82f);
    private void Start()
    {
        var doc=gameObject.AddComponent<UIDocument>();doc.panelSettings=game.panel;Root=doc.rootVisualElement;
        Root.style.unityFontDefinition=FontDefinition.FromFont(game.font);Root.style.color=paper;Root.pickingMode=PickingMode.Ignore;
        play=new VisualElement{pickingMode=PickingMode.Ignore};play.StretchToParentSize();Root.Add(play);
        var mission=Box(play,22,24,390);Text(mission,"ঢাকা / ESCAPE PROTOCOL",15,cyan);
        objective=Text(mission,"",24,paper);detail=Text(mission,"",16,new Color(.7f,.79f,.8f));
        var stats=Box(play,0,24,292);stats.style.left=StyleKeyword.Auto;stats.style.right=22;
        health=Text(stats,"",22,paper);ammo=Text(stats,"",19,cyan);status=Text(stats,"",16,new Color(1,.73f,.35f));
        var bottom=Box(play,22,0,720);bottom.style.top=StyleKeyword.Auto;bottom.style.bottom=20;
        controls=Text(bottom,"",17,paper);
        var actions=new VisualElement();actions.style.position=Position.Absolute;actions.style.right=22;actions.style.bottom=20;actions.style.flexDirection=FlexDirection.Row;play.Add(actions);
        helpButton=Button(actions,"কী করব?",()=>game.Help=true,"help");Button(actions,"বিরতি",()=>game.Paused=true,"pause");
        prompt=Text(play,"",23,cyan);prompt.style.position=Position.Absolute;prompt.style.bottom=105;prompt.style.left=Length.Percent(25);prompt.style.right=Length.Percent(25);prompt.style.unityTextAlign=TextAnchor.MiddleCenter;
        notice=Text(play,"",20,paper);notice.style.position=Position.Absolute;notice.style.bottom=160;notice.style.left=Length.Percent(23);notice.style.right=Length.Percent(23);notice.style.unityTextAlign=TextAnchor.MiddleCenter;notice.style.backgroundColor=new Color(.04f,.1f,.14f,.92f);notice.style.paddingTop=10;notice.style.paddingBottom=10;
        reticle=Text(play,"+",32,cyan);reticle.style.position=Position.Absolute;reticle.style.left=Length.Percent(50);reticle.style.top=Length.Percent(46);
        reticle.pickingMode=PickingMode.Ignore;
        enemyLabel=Text(play,"",18,new Color(1,.55f,.35f));enemyLabel.style.position=Position.Absolute;enemyLabel.style.top=Length.Percent(34);enemyLabel.style.left=Length.Percent(35);enemyLabel.style.right=Length.Percent(35);enemyLabel.style.unityTextAlign=TextAnchor.MiddleCenter;
        enemyLabel.pickingMode=PickingMode.Ignore;
        modal=new VisualElement();modal.StretchToParentSize();modal.style.backgroundColor=new Color(.015f,.04f,.065f,.85f);modal.style.justifyContent=Justify.Center;modal.style.alignItems=Align.Center;Root.Add(modal);
        card=new VisualElement();card.style.width=680;card.style.maxWidth=Length.Percent(92);card.style.paddingLeft=35;card.style.paddingRight=35;card.style.paddingTop=28;card.style.paddingBottom=28;card.style.backgroundColor=ink;modal.Add(card);
        Text(card,"A DAY IN DHAKA • ACTION PROTOTYPE",15,cyan);
        title=Text(card,"",34,paper);body=Text(card,"",22,new Color(.76f,.83f,.83f));body.style.marginTop=12;body.style.marginBottom=14;
        primary=Button(card,"",Primary,"primary");secondary=Button(card,"",Secondary,"secondary");musicButton=Button(card,"সঙ্গীত চালু / বন্ধ",()=>game.fx.MusicOn=!game.fx.MusicOn,"music");
        cityButton=Button(card,"আগের শহরের কাজে ফিরি",()=>game.bridge?.ReturnToCity(),"return-city");
    }
    private VisualElement Box(VisualElement parent,float x,float y,float width)
    {
        var element=new VisualElement();element.style.position=Position.Absolute;element.style.left=x;element.style.top=y;element.style.width=width;element.style.paddingLeft=18;element.style.paddingRight=18;element.style.paddingTop=12;element.style.paddingBottom=12;element.style.backgroundColor=new Color(.025f,.075f,.11f,.92f);parent.Add(element);return element;
    }
    private Label Text(VisualElement parent,string value,int size,Color color)
    {var label=new Label(value);label.style.fontSize=size;label.style.color=color;label.style.whiteSpace=WhiteSpace.Normal;label.style.marginTop=3;label.style.marginBottom=4;parent.Add(label);return label;}
    private Button Button(VisualElement parent,string value,System.Action action,string name)
    {
        var b=new Button(action){text=value,name=name};b.style.fontSize=21;b.style.whiteSpace=WhiteSpace.Normal;b.style.minHeight=48;b.style.marginTop=8;b.style.marginLeft=3;b.style.marginRight=3;b.style.paddingLeft=17;b.style.paddingRight=17;b.style.backgroundColor=cyan;b.style.color=ink;b.style.borderTopWidth=0;b.style.borderBottomWidth=0;b.style.borderLeftWidth=0;b.style.borderRightWidth=0;parent.Add(b);return b;
    }
    private void Primary(){if(!game.Started)game.Begin();else if(game.Stage==EscapeStage.Won&&game.bridge!=null)game.bridge.ReturnToCity();else if(game.Stage>=EscapeStage.Won)game.Restart(game.Stage==EscapeStage.Won);else{game.Paused=false;game.Help=false;}}
    private void Secondary(){if(game.bridge!=null&&(!game.Started||game.Stage>=EscapeStage.Won)){game.bridge.ReturnToCity();return;}if(!game.Started)Application.Quit();else if(game.Stage>=EscapeStage.Won)game.Restart(true);else{game.Paused=false;game.Help=true;}}
    private void Update()
    {
        if(Root==null)return;
        Root.style.display=game.bridge!=null&&!game.bridge.InAction?DisplayStyle.None:DisplayStyle.Flex;
        if(game.bridge!=null&&!game.bridge.InAction)return;
        bool ending=game.Stage>=EscapeStage.Won;bool overlay=!game.Started||game.Paused||game.Help||ending;
        play.style.display=overlay?DisplayStyle.None:DisplayStyle.Flex;modal.style.display=overlay?DisplayStyle.Flex:DisplayStyle.None;
        objective.text=game.Objective;
        detail.text=game.Flying?"লক্ষ্য সামনে রাখুন। Lock হলে missile ছুড়ুন।":game.HasGun?"আড়াল নিন • R reload • F হাতাহাতি":"Mouse দিয়ে মুখ ঘোরান • F ঘুষি • Space dodge";
        health.text=(game.Flying?"FIGHTER ":"স্বাস্থ্য ")+Mathf.CeilToInt(game.Flying?game.air.Health:game.player.health)+(game.Flying?" / 220":" / 100");
        ammo.text=game.Flying?"Missile "+game.air.Missiles+"  •  তাপ "+Mathf.RoundToInt(game.air.Heat*100)+"%":!game.HasGun?"নিরস্ত্র — অস্ত্র অর্জন করুন":game.ReloadRemaining>0?"Reload… "+game.ReloadRemaining.ToString("0.0"):"গুলি "+game.Magazine+" / "+game.Reserve;
        status.text=game.Flying?(game.air.MissileWarning?"MISSILE!  Q flare / Space roll":"Lock "+Mathf.RoundToInt(game.air.Lock*100)+"% • Q "+Mathf.CeilToInt(Mathf.Max(0,game.air.FlareCooldown))+"s"):(game.Stage==EscapeStage.Unlocking?"গেট "+Mathf.RoundToInt(game.Progress*100)+"%":game.Alarm>.4f?"ALERT • শত্রু আপনাকে দেখেছে":"আড়াল ধরে এগোন");
        controls.text=game.Flying?"W/S উচ্চতা • A/D বাঁক • Click cannon • Right click missile\nSpace roll • Q flare • Esc pause":"WASD হাঁটুন • Mouse তাকান • Click/F আক্রমণ\nE তুলুন / ব্যবহার • R reload • Space dodge • Esc pause";
        prompt.text=game.Flying?"":game.InteractionText();
        notice.text=game.Notice;notice.style.display=Time.unscaledTime<game.NoticeUntil?DisplayStyle.Flex:DisplayStyle.None;
        reticle.style.display=game.Flying||game.HasGun?DisplayStyle.Flex:DisplayStyle.None;
        if(!game.Flying&&UnityEngine.InputSystem.Mouse.current!=null)
        {
            Vector2 cursor=UnityEngine.InputSystem.Mouse.current.position.ReadValue();
            Vector2 aimPoint=RuntimePanelUtils.ScreenToPanel(Root.panel,new Vector2(cursor.x,Screen.height-cursor.y));
            reticle.style.left=aimPoint.x-12;reticle.style.top=aimPoint.y-16;
        }
        enemyLabel.text=game.Flying&&game.air.Target!=null?(game.air.Target.ace?"ACE":"INTERCEPTOR")+"  "+Mathf.CeilToInt(game.air.Target.health)+" HP" : "";
        if(game.Flying&&game.air.Target!=null)
        {
            Vector3 screen=game.view.WorldToScreenPoint(game.air.Target.transform.position);
            Vector2 point=RuntimePanelUtils.ScreenToPanel(Root.panel,new Vector2(screen.x,Screen.height-screen.y));
            reticle.style.left=point.x-16;reticle.style.top=point.y-16;reticle.style.color=game.air.Lock>=1?cyan:new Color(1,.73f,.35f);
        }
        string mode=!game.Started?"start":ending?"end":game.Help?"help":"pause";
        if(mode==modalMode)return;modalMode=mode;
        musicButton.style.display=mode=="pause"?DisplayStyle.Flex:DisplayStyle.None;
        cityButton.style.display=game.bridge!=null&&mode=="pause"?DisplayStyle.Flex:DisplayStyle.None;
        secondary.style.display=mode=="help"?DisplayStyle.None:DisplayStyle.Flex;
        if(mode=="start")
        {
            title.text=EscapeMission.Checkpoint>0?"Checkpoint থেকে ফিরুন":"ফাঁদ থেকে পালাও";
            body.text="আপনি নিরস্ত্র। সামনে শত্রু, তার কাছে একটি rifle।\n\n১. WASD দিয়ে কাছে যান। Mouse দিয়ে তাকিয়ে F চাপুন।\n২. শত্রু পড়লে E দিয়ে gun তুলুন। আড়াল ধরে gate-এর দিকে যান।\n৩. Gate খুলে fighter নিন। শত্রুর plane হারিয়ে পালান।\n\nবিকল্প: বাঁয়ের গলির মিত্রকে ওষুধ এনে দিলেও অস্ত্র পাবেন।";
            primary.text="মিশন শুরু করি";secondary.text=game.bridge!=null?"শহরে ফিরে যাই":"এখন বের হই";
        }
        else if(mode=="end")
        {
            title.text=game.EndingTitle;body.text=game.EndingText+"\n\nসময় "+Mathf.FloorToInt(game.Elapsed/60)+" মিনিট "+Mathf.FloorToInt(game.Elapsed%60)+" সেকেন্ড • Ground takedown "+game.Kills+" • Plane "+game.air.Destroyed;
            primary.text=game.Stage==EscapeStage.Won?(game.bridge!=null?"পুরস্কার নিয়ে শহরে ফিরি":"আবার খেলি"):"Checkpoint থেকে চেষ্টা করি";secondary.text=game.bridge!=null?"শহরের কাজে ফিরি":"একেবারে শুরু থেকে";
        }
        else if(mode=="help")
        {
            title.text=game.Objective;body.text=game.Flying?"W/S দিয়ে ওপরে-নিচে, A/D দিয়ে পাশে যান।\n\nEnemy সামনে এলে reticle দেখা যাবে। Left click cannon; lock পূর্ণ হলে Right click missile।\n\nলাল warning এলে Q flare ছাড়ুন বা Space roll করুন। Green ring দিয়ে বের হলেই জয়।":"নীল চিহ্ন আপনার বর্তমান লক্ষ্য দেখায়।\n\nF দিয়ে ঘুষি দিন। Gun পেতে মাটির অস্ত্রের কাছে E চাপুন। Mouse দিয়ে aim, Left click গুলি, R reload।\n\nবাক্স ও গাড়ি গুলি আটকায়। Space দিয়ে দ্রুত সরে যান। সবুজ pickup-এ health ফিরে পাবেন।\n\nGate-এর দুই guard হারিয়ে terminal-এ E চাপুন। তারপর hangar-এর plane-এ উঠুন।";
            primary.text="বুঝেছি, খেলায় ফিরি";
        }
        else{title.text="একটু বিরতি";body.text="Mission থেমে আছে। প্রস্তুত হলে ফিরে যান।";primary.text="খেলায় ফিরি";secondary.text="নিয়ন্ত্রণ দেখি";}
    }
}
