using UnityEngine;
using UnityEngine.UIElements;

// Atlas-specific typography and vector controls. Button targets stay rectangular for touch.
public sealed partial class DhakaMissionHud
{
    private Font atlasDisplay,atlasSmall,atlasCopy;
    private Label mapId,mapGrade,mapTime,mapBonus,mapBonusTitle,mapRecord,mapChapterCount;
    private VisualElement statusDot,bonusStrip;
    private readonly Color atlasMuted = (Color)new Color32(176,204,222,255);
    private void AtlasType(TextElement e,Font font,int size,float spacing=0){
        if(font!=null)e.style.unityFontDefinition=FontDefinition.FromFont(font);
        e.style.unityFontStyleAndWeight=FontStyle.Normal;e.style.fontSize=size;
        e.style.letterSpacing=spacing;e.style.marginBottom=0;
    }
    private Label Caption(VisualElement parent,string value,Font font,int size,Color tint,float track=0){
        var label=Text(parent,value,size);AtlasType(label,font,size,track);label.style.color=tint;
        label.style.whiteSpace=WhiteSpace.NoWrap;label.style.unityTextAlign=TextAnchor.MiddleLeft;return label;
    }
    private VisualElement AtlasRow(VisualElement parent,int height){
        var row=new VisualElement{pickingMode=PickingMode.Ignore};parent.Add(row);Row(row);Space(row,height);return row;
    }
    private void Slashes(VisualElement parent,int height){
        for(int i=0;i<3;i++){
            var bar=new VisualElement{pickingMode=PickingMode.Ignore};
            bar.style.width=7;Space(bar,height);bar.style.marginRight=4;
            bar.style.rotate=new Rotate(new Angle(14,AngleUnit.Degree));
            bar.style.backgroundColor=i==0?Teal:i==1?Gold:(Color)new Color32(233,127,37,255);
            parent.Add(bar);
        }
    }
    private Button ChapterButton(VisualElement parent,int number){
        var b=Button(parent,"",()=>SwitchAtlas((number-1)*10),"chapter-"+number,146);
        b.style.marginTop=0;b.style.marginRight=8;Space(b,50);Round(b,5);Border(b,Color.clear,0);
        b.style.borderTopLeftRadius=b.style.borderBottomRightRadius=17;
        Row(b);b.style.justifyContent=Justify.Center;
        Caption(b,number==1?"THE LAST ESCAPE":"THE HIDDEN WAR",atlasSmall,15,Ink,.3f);
        b.style.display=DisplayStyle.None;
        return b;
    }
    private void ColorTab(Button b,bool active,bool locked){
        b.style.backgroundColor=active?Gold:(Color)new Color32(22,48,70,255);
        Border(b,active?new Color(1,.85f,.45f):new Color(.18f,.33f,.43f),1);
        var label=(Label)b[0];b.style.display=locked?DisplayStyle.None:DisplayStyle.Flex;
        label.style.color=active?Night:Ink;
    }
    private VisualElement Symbol(VisualElement parent,string kind,Color tint,int size){
        var icon=new VisualElement{pickingMode=PickingMode.Ignore};parent.Add(icon);
        icon.style.width=size;icon.style.height=size;icon.style.flexShrink=0;
        icon.generateVisualContent+=ctx=>{
            var p=ctx.painter2D;
            Vector2 V(float x,float y)=>new Vector2(x*size,y*size);
            void Line(float x,float y,float u,float v){
                p.BeginPath();p.MoveTo(V(x,y));p.LineTo(V(u,v));p.Stroke();
            }
            p.strokeColor=tint;p.fillColor=tint;p.lineWidth=2.4f;p.lineCap=LineCap.Round;
            switch(kind){
                case "in":case "out":
                    Line(.16f,.5f,.84f,.5f);if(kind=="in")Line(.5f,.16f,.5f,.84f);break;
                case "close":Line(.2f,.2f,.8f,.8f);Line(.8f,.2f,.2f,.8f);break;
                case "fit":
                    for(int i=0;i<4;i++){
                        float x=i%2==0?.13f:.87f,y=i<2?.13f:.87f;
                        Line(x,y,Mathf.Lerp(x,.5f,.6f),y);Line(x,y,x,Mathf.Lerp(y,.5f,.6f));
                    }
                    break;
                case "time":
                    p.lineWidth=1.8f;p.BeginPath();p.Arc(V(.5f,.5f),size*.4f,0,360);p.Stroke();
                    Line(.5f,.5f,.5f,.27f);Line(.5f,.5f,.68f,.61f);break;
                case "grade":
                    p.lineWidth=3.3f;for(int i=0;i<3;i++)Line(.12f+i*.27f,.83f,.21f+i*.27f,.57f-i*.21f);break;
                case "star":
                    p.BeginPath();
                    for(int i=0;i<10;i++){
                        float a=Mathf.PI*i/5,r=i%2==0?.5f:.23f;
                        var v=V(.5f+r*Mathf.Sin(a),.5f-r*Mathf.Cos(a));
                        if(i==0)p.MoveTo(v);else p.LineTo(v);
                    }
                    p.ClosePath();p.Fill();break;
                case "play":
                    p.BeginPath();p.MoveTo(V(.18f,.09f));p.LineTo(V(.9f,.5f));p.LineTo(V(.18f,.91f));p.ClosePath();p.Fill();break;
            }
        };
        return icon;
    }
    private void AtlasTool(VisualElement parent,string kind,string id,string tooltip,System.Action hit){
        var b=Button(parent,"",hit,id,50);Space(b,50);b.tooltip=tooltip;
        b.style.marginTop=0;b.style.marginRight=kind=="close"?0:6;
        b.style.backgroundColor=kind=="close"?(Color)new Color32(17,62,74,255):(Color)new Color32(18,39,59,255);
        b.style.alignItems=Align.Center;b.style.justifyContent=Justify.Center;
        Border(b,new Color(.22f,.41f,.53f,.65f),1);
        Symbol(b,kind,kind=="close"?Teal:Ink,24);
    }
    private void AtlasHeader(VisualElement area){
        atlasDisplay=Resources.Load<Font>("Breakout/AtlasType/BarlowCondensed-ExtraBoldItalic");
        atlasSmall=Resources.Load<Font>("Breakout/AtlasType/BarlowCondensed-SemiBold");
        atlasCopy=Resources.Load<Font>("Breakout/AtlasType/Barlow-Medium");
        var header=AtlasRow(area,88);Width(header,96);
        var mark=AtlasRow(header,37);mark.style.marginLeft=5;mark.style.marginRight=12;Slashes(mark,31);
        var brandBlock=new VisualElement();brandBlock.style.flexGrow=1;header.Add(brandBlock);
        mapChapterCount=Caption(brandBlock,"",atlasSmall,15,Teal,2.4f);
        atlasHeading=Caption(brandBlock,"",atlasDisplay,34,Ink,.7f);
        atlasHeading.style.marginTop=-5;
        firstTab=ChapterButton(header,1);nextTab=ChapterButton(header,2);
        nextTab.style.marginRight=22;
        AtlasTool(header,"out","atlas-out","Zoom out",()=>ZoomAtlas(.8f));
        AtlasTool(header,"in","atlas-in","Zoom in",()=>ZoomAtlas(1.25f));
        AtlasTool(header,"fit","atlas-fit","Fit map",ResetAtlas);
        AtlasTool(header,"close","close-map","Close map",mission.CloseMap);
        header.RegisterCallback<GeometryChangedEvent>(evt=>{
            bool tight=evt.newRect.width<950;
            mark.style.display=tight?DisplayStyle.None:DisplayStyle.Flex;
            atlasHeading.style.fontSize=tight?25:34;
            firstTab.style.width=nextTab.style.width=tight?139:161;
        });
    }
    private VisualElement AtlasCard(VisualElement content,Texture2D art){
        var card=new VisualElement{name="mission-card"};content.Add(card);
        card.style.width=342;card.style.flexShrink=0;card.style.marginLeft=16;
        card.style.height=Length.Percent(100);card.style.overflow=Overflow.Hidden;
        card.style.backgroundColor=(Color)new Color32(15,37,57,255);Round(card,14);
        Border(card,new Color(.21f,.39f,.49f),1);
        var cover=new VisualElement();card.Add(cover);Space(cover,168);
        region=new Image{image=art,scaleMode=ScaleMode.StretchToFill};cover.Add(region);region.StretchToParentSize();
        mapId=Caption(cover,"",atlasDisplay,21,Night,.5f);At(mapId,14,14,125,34);
        mapId.style.backgroundColor=Gold;mapId.style.unityTextAlign=TextAnchor.MiddleCenter;mapId.style.borderBottomRightRadius=12;
        mapStars=new RatingStars();cover.Add(mapStars);At(mapStars,214,14,110,34);mapStars.style.backgroundColor=Night;Round(mapStars,6);
        var deck=new VisualElement();card.Add(deck);deck.style.flexGrow=1;
        deck.style.paddingLeft=deck.style.paddingRight=18;deck.style.paddingBottom=16;deck.style.paddingTop=12;
        var state=AtlasRow(deck,25);statusDot=new VisualElement();state.Add(statusDot);
        statusDot.style.width=8;Space(statusDot,8);Round(statusDot,4);statusDot.style.marginRight=7;statusDot.style.marginTop=4;
        mapState=Caption(state,"",atlasSmall,16,Teal,1.9f);mapState.style.flexGrow=1;
        mapTitle=Caption(deck,"",atlasDisplay,34,Ink,.1f);Space(mapTitle,47);
        var facts=AtlasRow(deck,36);Symbol(facts,"grade",Gold,20).style.marginTop=3;
        mapGrade=Caption(facts,"",atlasSmall,18,Gold,1);mapGrade.style.marginLeft=7;
        var line=new VisualElement();line.style.width=1;line.style.backgroundColor=LineColor;
        Space(line,17);line.style.marginLeft=line.style.marginRight=15;facts.Add(line);
        Symbol(facts,"time",atlasMuted,18).style.marginTop=3;mapTime=Caption(facts,"",atlasSmall,18,Ink,.8f);mapTime.style.marginLeft=7;
        mapBody=Text(deck,"",18);AtlasType(mapBody,atlasCopy,18);
        mapBody.style.color=(Color)new Color32(211,228,239,255);mapBody.style.marginTop=10;
        mapBody.style.flexGrow=1;mapBody.style.whiteSpace=WhiteSpace.Normal;
        bonusStrip=new VisualElement();deck.Add(bonusStrip);bonusStrip.style.paddingTop=9;
        bonusStrip.style.borderTopColor=new Color(.35f,.56f,.67f,.4f);bonusStrip.style.borderTopWidth=1;
        var tag=AtlasRow(bonusStrip,24);Symbol(tag,"star",Gold,17).style.marginTop=4;
        mapBonusTitle=Caption(tag,"",atlasSmall,16,Gold,1.8f);mapBonusTitle.style.marginLeft=7;
        mapBonus=Text(bonusStrip,"",16);AtlasType(mapBonus,atlasCopy,16);mapBonus.style.whiteSpace=WhiteSpace.Normal;
        mapRecord=Caption(deck,"",atlasSmall,16,Teal,.45f);
        return deck;
    }
    private void StylePlay(){
        Accent(mapAction);AtlasType(mapAction,atlasDisplay,26,1.1f);
        mapAction.style.marginLeft=mapAction.style.marginRight=0;mapAction.style.marginTop=14;
        var icon=Symbol(mapAction,"play",Night,22);At(icon,20,19,22,22);
    }
    private void DescribeMission(int n,ChapterRecord record,bool available){
        bool done=mission.IsCompleted(n);
        mapId.text="MISSION "+n.ToString("00");
        mapState.text=done?"CLEARED":available?"AVAILABLE":"LOCKED";
        statusDot.style.backgroundColor=mapState.style.color=available?Teal:atlasMuted;
        string title=EclipseStory.Title(n).ToUpperInvariant();
        mapTitle.style.fontSize=title.Length>=20?27:title.Length>=17?30:34;
        mapTitle.text=title;mapStars.Show(record.bestStars);
        mapGrade.text=n>10?(n>15?"EXPERT":"HARD"):Difficulty[n-1];
        mapTime.text="TARGET   "+ChapterRecord.Clock(ChapterRecord.Target(n));
        mapBody.text=EclipseStory.Summary(n);
        mapBonusTitle.text=available?"BONUS STAR":"UNLOCK";
        mapBonus.text=available?ChapterRecord.Challenge(n):"Complete mission "+(n-1).ToString("00")+" first.";
        mapRecord.text=record.Best;mapRecord.style.display=record.bestStars==0?DisplayStyle.None:DisplayStyle.Flex;
        mapAction[0].style.display=available?DisplayStyle.Flex:DisplayStyle.None;
        mapAction.style.backgroundColor=available?Gold:atlasMuted;
        Border(mapAction,available?new Color(1,.86f,.46f):atlasMuted,2);
    }
}
