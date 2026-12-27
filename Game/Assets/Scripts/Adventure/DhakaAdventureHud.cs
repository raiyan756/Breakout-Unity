using UnityEngine;
using UnityEngine.UIElements;

public sealed class DhakaAdventureHud : MonoBehaviour
{
    public DhakaAdventure game;
    public PanelSettings panelSettings;
    public Font banglaFont;
    public VisualElement Root { get; private set; }

    private VisualElement hud, questCard, overlay, dialog, pause, phone, touch;
    private Label questTitle, questDetail, distance, money, clock, energy, battery, nearby, toast;
    private Label dialogTitle, dialogBody, phoneBody;
    private Button[] options;
    private Button interaction, music;
    private string dialogSignature;
    private int activePointer = -1;
    private Vector2 stickOrigin;
    private Rect lastSafeArea;

    private readonly Color ink = new Color(0.1f, 0.18f, 0.2f);
    private readonly Color paper = new Color(0.98f, 0.96f, 0.9f);
    private readonly Color blue = new Color(0.05f, 0.46f, 0.55f);
    private readonly Color muted = new Color(0.35f, 0.43f, 0.43f);

    private void Start()
    {
        var document = gameObject.AddComponent<UIDocument>();
        document.panelSettings = panelSettings;
        if (Application.isMobilePlatform)
        {
            document.panelSettings = Instantiate(panelSettings);
            document.panelSettings.match = 1;
            Application.targetFrameRate = 60;
        }
        Root = document.rootVisualElement;
        Root.style.unityFontDefinition = FontDefinition.FromFont(banglaFont);
        Root.style.color = ink;
        Root.pickingMode = PickingMode.Ignore;

        hud = new VisualElement { name = "hud", pickingMode = PickingMode.Ignore };
        hud.StretchToParentSize(); Root.Add(hud);

        questCard = Card(hud, 24, 94, 352);
        var chapter = Text(questCard, "এখন আপনার কাজ", 17, blue);
        questTitle = Text(questCard, "", 25, ink);
        questDetail = Text(questCard, "", 18, muted);
        distance = Text(questCard, "", 17, blue);
        questDetail.style.marginTop = 8;
        distance.style.marginTop = 8;

        var title = new Label("ঢাকায় একদিন");
        title.style.position = Position.Absolute; title.style.left = 27; title.style.top = 22;
        title.style.fontSize = 29; title.style.color = ink;
        hud.Add(title);

        var stats = Card(hud, 0, 18, 480);
        stats.style.left = StyleKeyword.Auto; stats.style.right = 24;
        stats.style.flexDirection = FlexDirection.Row; stats.style.justifyContent = Justify.SpaceBetween;
        stats.style.paddingTop = 10; stats.style.paddingBottom = 10;
        money = Stat(stats, "টাকা"); clock = Stat(stats, "সময়");
        energy = Stat(stats, "শক্তি"); battery = Stat(stats, "ফোন");

        var bottom = new VisualElement();
        bottom.style.position = Position.Absolute; bottom.style.left = 24; bottom.style.bottom = 22;
        bottom.style.flexDirection = FlexDirection.Row;
        hud.Add(bottom);
        var keys = Text(bottom, "W A S D  চলুন     Shift  দৌড়ান", 18, ink);
        keys.style.backgroundColor = paper; keys.style.paddingLeft = 16; keys.style.paddingRight = 16;
        keys.style.paddingTop = 10; keys.style.paddingBottom = 10;
        Round(keys, 10);

        var actions = new VisualElement();
        actions.style.position = Position.Absolute; actions.style.right = 24; actions.style.bottom = 22;
        actions.style.flexDirection = FlexDirection.Row; hud.Add(actions);
        SmallButton(actions, MobileCopy("মানচিত্র  Tab"), () => game.ToggleMap(), "map");
        SmallButton(actions, "কী করব?", ShowHelp, "help");
        if(game.action!=null)SmallButton(actions,"অভিযান",()=>game.action.Offer(),"action");
        SmallButton(actions, MobileCopy("বিরতি  Esc"), () => game.player.SetPaused(true), "pause");

        var interactionBox = new VisualElement { name = "interaction-area" };
        interactionBox.style.position = Position.Absolute;
        interactionBox.style.left = Length.Percent(36); interactionBox.style.right = Length.Percent(36);
        interactionBox.style.bottom = 92; hud.Add(interactionBox);
        nearby = Text(interactionBox, "", 19, ink);
        nearby.style.unityTextAlign = TextAnchor.MiddleCenter;
        interaction = ActionButton(interactionBox, "কথা বলুন   E", game.Interact, "interact");
        toast = Text(hud, "", 19, ink);
        toast.style.position = Position.Absolute; toast.style.left = Length.Percent(28);
        toast.style.right = Length.Percent(28); toast.style.bottom = 190;
        toast.style.backgroundColor = paper; toast.style.paddingTop = 12; toast.style.paddingBottom = 12;
        toast.style.paddingLeft = 18; toast.style.paddingRight = 18;
        toast.style.unityTextAlign = TextAnchor.MiddleCenter; Round(toast, 12);

        BuildTouchControls();
        keys.style.display = Application.isMobilePlatform ? DisplayStyle.None : DisplayStyle.Flex;

        overlay = new VisualElement { name = "overlay" };
        overlay.StretchToParentSize();
        overlay.style.backgroundColor = new Color(0.06f, 0.14f, 0.15f, 0.55f);
        overlay.style.alignItems = Align.Center; overlay.style.justifyContent = Justify.Center;
        Root.Add(overlay);

        dialog = CenterCard(overlay, 650);
        dialogTitle = Text(dialog, "", 32, ink);
        dialogTitle.style.marginTop = 8; dialogTitle.style.marginBottom = 12;
        dialogBody = Text(dialog, "", 23, muted);
        dialogBody.style.marginBottom = 16;
        options = new Button[4];
        for (int i = 0; i < 4; i++)
        {
            int index = i;
            options[i] = ActionButton(dialog, "", () => SelectChoice(index), "choice-" + i);
        }

        pause = CenterCard(overlay, 530);
        Text(pause, "একটু বিরতি", 32, ink);
        Text(pause, "খেলার সময় থেমে আছে। প্রস্তুত হলে আবার শুরু করুন।", 21, muted);
        ActionButton(pause, "খেলায় ফিরি", () => game.player.SetPaused(false), "resume");
        music = ActionButton(pause, "সঙ্গীত বন্ধ করি", ToggleMusic, "music");
        ActionButton(pause, "সেভ করে বের হই", () => { game.Save(false); Application.Quit(); }, "exit");

        phone = CenterCard(overlay, 620);
        Text(phone, "আপনার পথ ও ব্যাগ", 30, ink);
        phoneBody = Text(phone, "", 22, muted);
        phoneBody.style.marginTop = 12; phoneBody.style.marginBottom = 16;
        ActionButton(phone, MobileCopy("ফোন বন্ধ করি   Tab"), game.ToggleMap, "close-map");
        Update();
    }

    private void SelectChoice(int index)
    {
        if (game.IsFinished) { game.NewRun(); BeginGuide(); return; }
        bool isWelcome = !game.Started;
        bool newDay = game.Choices.Count > index && game.Choices[index].label == "START A NEW DAY";
        game.Choose(index);
        if (isWelcome && newDay && game.Started) BeginGuide();
    }

    private void BeginGuide()
    {
        game.Show("চলুন, প্রথম কাজটি করি", "১. W A S D দিয়ে হাঁটুন। Shift ধরে দৌড়াতে পারবেন।\n\n২. মাটির নীল পথ ধরে বাজারের কাউন্টারে যান।\n\n৩. কাছে গিয়ে E চাপুন। তারপর ‘সিল নেব’ বেছে নিন।",
            new DhakaChoice("বুঝেছি, এবার হাঁটি", game.CloseDialog));
    }

    private void ShowHelp()
    {
        if (game.HasDialog || game.IsFinished) return;
        if(game.State.actionAccepted)
        {
            game.Show("Airfield অভিযানে কী করবেন?","নীল পথ ধরে শহরের উত্তর দিকে যান। আগের অফিস পেরিয়ে নতুন গলি পাবেন।\n\nসেখানেই একই player দিয়ে হাতাহাতি, gun সংগ্রহ, gate খোলা ও plane fight শুরু হবে।\n\nঅভিযান শেষে শহরে ফিরে আগের কাজ করতে পারবেন।",new DhakaChoice("বুঝেছি",game.CloseDialog));
            return;
        }
        game.Show("এখন কী করবেন?", game.State.stamped
            ? "আপনার কাগজে সিল দেওয়া হয়ে গেছে।\n\nনীল পথ ধরে অফিসে যান। কাছে গিয়ে E চাপুন, তারপর কাগজ জমা দিন।"
            : "প্রথম কাজ হলো বাজারে গিয়ে কাগজে সিল নেওয়া।\n\nনীল পথ অনুসরণ করুন। কাউন্টারের কাছে E চাপুন। সিল নিতে ১২০ টাকা লাগবে।\n\nবাস, রিকশা ও অন্য কাজগুলো চাইলে ব্যবহার করতে পারেন।",
            new DhakaChoice("ঠিক আছে", game.CloseDialog));
    }

    private void ToggleMusic()
    {
        var audio = game.GetComponent<DhakaAtmosphere>();
        audio.SetMusicEnabled(!audio.MusicEnabled);
    }

    private void BuildTouchControls()
    {
        touch = new VisualElement { name = "mobile-controls" };
        touch.StretchToParentSize(); touch.pickingMode = PickingMode.Ignore; hud.Add(touch);
        touch.style.display = Application.isMobilePlatform ? DisplayStyle.Flex : DisplayStyle.None;
        var stick = new VisualElement { name = "stick" };
        stick.style.position = Position.Absolute; stick.style.left = 25; stick.style.bottom = 85;
        stick.style.width = 142; stick.style.height = 142;
        stick.style.backgroundColor = new Color(0.1f, 0.25f, 0.28f, 0.45f); Round(stick, 71);
        touch.Add(stick);
        var knob = new VisualElement();
        knob.style.width = 48; knob.style.height = 48;
        knob.style.position = Position.Absolute; knob.style.left = 47; knob.style.top = 47;
        knob.style.backgroundColor = paper; Round(knob, 24); knob.pickingMode = PickingMode.Ignore;
        stick.Add(knob);
        stick.RegisterCallback<PointerDownEvent>(e => {
            if (activePointer >= 0) return;
            activePointer = e.pointerId; stickOrigin = new Vector2(71, 71);
            stick.CapturePointer(e.pointerId);
        });
        stick.RegisterCallback<PointerMoveEvent>(e => {
            if (activePointer != e.pointerId) return;
            Vector2 delta = Vector2.ClampMagnitude((Vector2)e.localPosition - stickOrigin, 46);
            game.player.TouchMove = new Vector2(delta.x, -delta.y) / 46;
            knob.style.left = 47 + delta.x; knob.style.top = 47 + delta.y;
        });
        stick.RegisterCallback<PointerUpEvent>(e => {
            if (activePointer != e.pointerId) return;
            activePointer = -1; game.player.TouchMove = Vector2.zero;
            knob.style.left = 47; knob.style.top = 47; stick.ReleasePointer(e.pointerId);
        });
        stick.RegisterCallback<PointerCancelEvent>(_ => game.player.CancelTouchInput());
        stick.RegisterCallback<PointerCaptureOutEvent>(_ => {
            activePointer = -1; game.player.TouchMove = Vector2.zero;
            knob.style.left = 47; knob.style.top = 47;
        });
        game.player.InputCancelled += () => {
            if (activePointer >= 0) stick.ReleasePointer(activePointer);
            activePointer = -1; knob.style.left = 47; knob.style.top = 47;
        };
        var run = ActionButton(touch, "দৌড়", () => { }, "run");
        run.style.position = Position.Absolute; run.style.right = 25; run.style.bottom = 90;
        run.style.width = 110; run.style.height = 70; touch.Add(run);
        run.RegisterCallback<PointerDownEvent>(_ => game.player.TouchRun = true);
        run.RegisterCallback<PointerUpEvent>(_ => game.player.TouchRun = false);
        run.RegisterCallback<PointerLeaveEvent>(_ => game.player.TouchRun = false);
        run.RegisterCallback<PointerCancelEvent>(_ => game.player.TouchRun = false);
    }

    private static string MobileCopy(string value)
    {
        if (!Application.isMobilePlatform) return value;
        return value.Replace("W A S D দিয়ে হাঁটুন। Shift ধরে দৌড়াতে পারবেন।", "বাঁয়ের গোল জয়স্টিক টেনে হাঁটুন। ডানের ‘দৌড়’ ধরে দ্রুত চলুন।")
            .Replace("E চাপুন", "‘কথা বলুন’ বোতাম চাপুন")
            .Replace("E চেপে", "বোতাম চেপে")
            .Replace("   E", "").Replace("  Tab", "").Replace("   Tab", "").Replace("  Esc", "");
    }

    private void ApplySafeArea()
    {
        if (!Application.isMobilePlatform || Screen.safeArea == lastSafeArea) return;
        lastSafeArea = Screen.safeArea;
        float left = 100 * lastSafeArea.xMin / Screen.width;
        float right = 100 * (Screen.width - lastSafeArea.xMax) / Screen.width;
        float top = 100 * (Screen.height - lastSafeArea.yMax) / Screen.height;
        float bottom = 100 * lastSafeArea.yMin / Screen.height;
        hud.style.left = Length.Percent(left); hud.style.right = Length.Percent(right);
        hud.style.top = Length.Percent(top); hud.style.bottom = Length.Percent(bottom);
        overlay.style.paddingLeft = Length.Percent(left); overlay.style.paddingRight = Length.Percent(right);
        overlay.style.paddingTop = Length.Percent(top); overlay.style.paddingBottom = Length.Percent(bottom);
    }

    private VisualElement Card(VisualElement parent, float x, float y, float width)
    {
        var card = new VisualElement();
        card.style.position = Position.Absolute; card.style.left = x; card.style.top = y;
        card.style.width = width; Decorate(card); parent.Add(card); return card;
    }

    private VisualElement CenterCard(VisualElement parent, float width)
    {
        var card = new VisualElement();
        card.style.width = width; card.style.maxWidth = Length.Percent(92);
        Decorate(card); card.style.paddingLeft = 30; card.style.paddingRight = 30;
        card.style.paddingTop = 26; card.style.paddingBottom = 24;
        parent.Add(card); return card;
    }

    private void Decorate(VisualElement element)
    {
        element.style.backgroundColor = paper; Round(element, 16);
        element.style.paddingLeft = 20; element.style.paddingRight = 20;
        element.style.paddingTop = 16; element.style.paddingBottom = 16;
    }

    private static void Round(VisualElement element, float radius)
    {
        element.style.borderTopLeftRadius = radius; element.style.borderTopRightRadius = radius;
        element.style.borderBottomLeftRadius = radius; element.style.borderBottomRightRadius = radius;
    }

    private Label Text(VisualElement parent, string value, int size, Color color)
    {
        var label = new Label(value);
        label.style.fontSize = size; label.style.color = color; label.style.whiteSpace = WhiteSpace.Normal;
        label.style.marginTop = 0; label.style.marginBottom = 2;
        parent.Add(label); return label;
    }

    private Label Stat(VisualElement parent, string title)
    {
        var column = new VisualElement(); parent.Add(column);
        Text(column, title, 15, muted);
        return Text(column, "", 23, ink);
    }

    private Button ActionButton(VisualElement parent, string value, System.Action action, string name)
    {
        var button = new Button(action) { text = value, name = name };
        button.style.backgroundColor = blue; button.style.color = Color.white;
        button.style.fontSize = 21; button.style.whiteSpace = WhiteSpace.Normal;
        button.style.minHeight = 50; button.style.marginTop = 7;
        button.style.paddingTop = 8; button.style.paddingBottom = 8;
        button.style.borderTopWidth = button.style.borderBottomWidth = 0;
        button.style.borderLeftWidth = button.style.borderRightWidth = 0;
        Round(button, 10); parent.Add(button); return button;
    }

    private void SmallButton(VisualElement parent, string value, System.Action action, string name)
    {
        var button = ActionButton(parent, value, action, name);
        button.style.fontSize = 18; button.style.marginLeft = 8;
        button.style.paddingLeft = 16; button.style.paddingRight = 16;
    }

    private void Update()
    {
        if (Root == null) return;
        Root.style.display=game.InAction?DisplayStyle.None:DisplayStyle.Flex;
        if(game.InAction)return;
        ApplySafeArea();
        var s = game.State;
        bool paused = game.player.IsPaused && !game.IsFinished;
        bool showing = game.HasDialog || game.IsFinished || paused || game.MapOpen;
        hud.style.display = showing ? DisplayStyle.None : DisplayStyle.Flex;
        overlay.style.display = showing ? DisplayStyle.Flex : DisplayStyle.None;
        pause.style.display = paused ? DisplayStyle.Flex : DisplayStyle.None;
        phone.style.display = game.MapOpen && !paused ? DisplayStyle.Flex : DisplayStyle.None;
        dialog.style.display = (game.HasDialog || game.IsFinished) && !paused ? DisplayStyle.Flex : DisplayStyle.None;

        money.text = "৳ " + DhakaBangla.Number(s.cash);
        int hour = (int)s.minutes / 60;
        clock.text = DhakaBangla.Number(hour > 12 ? hour - 12 : hour) + ":" + DhakaBangla.Number((int)s.minutes % 60).PadLeft(2, '০');
        energy.text = DhakaBangla.Number(Mathf.CeilToInt(s.stamina)) + "%";
        battery.text = DhakaBangla.Number(Mathf.CeilToInt(s.battery)) + "%";
        questTitle.text = DhakaBangla.Get(game.Objective);
        questDetail.text = MobileCopy("নীল পথ অনুসরণ করুন। কাছে গিয়ে E চাপুন।");
        float meters = game.Target == null ? 0 : Vector3.Distance(game.player.transform.position, game.Target.transform.position);
        distance.text = "দূরত্ব " + DhakaBangla.Number(Mathf.CeilToInt(meters)) + " মিটার";
        nearby.text = game.Nearby == null ? "" : DhakaBangla.Get(game.Nearby.title) +
            (game.Nearby == game.Target ? "" : "  •  চাইলে ব্যবহার করুন");
        interaction.parent.style.display = game.Nearby == null ? DisplayStyle.None : DisplayStyle.Flex;
        interaction.text = game.Nearby != null && game.Nearby.kind == DhakaPlaceKind.Office ? "কাগজ জমা দিন   E" : "কথা বলুন   E";
        interaction.text = MobileCopy(interaction.text);
        toast.text = DhakaBangla.Get(game.Notice);
        toast.style.display = string.IsNullOrEmpty(game.Notice) ? DisplayStyle.None : DisplayStyle.Flex;
        var audio = game.GetComponent<DhakaAtmosphere>();
        music.text = audio != null && audio.MusicEnabled ? "সঙ্গীত বন্ধ করি" : "সঙ্গীত চালু করি";
        phoneBody.text = "আপনার কাজ\n" + DhakaBangla.Get(game.Objective) +
            "\n\nব্যাগে কাগজ: " + (s.documents ? "আছে" : "হারিয়েছে") +
            "\nসিল: " + (s.stamped ? "দেওয়া আছে" : "এখনো দেওয়া হয়নি") +
            "\nপার্সেল: " + (s.parcel ? "ওষুধের দোকানে পৌঁছে দিন" : "নেই") +
            "\n\nপ্রয়োজনে চায়ের দোকানে বিশ্রাম নিন। ফোন খোলা রাখলে চার্জ কমে।";

        if(game.action!=null)phoneBody.text += "\n\nঅস্ত্র: "+(s.actionHasGun?"Rifle • গুলি "+s.actionMagazine+" / "+s.actionReserve:"এখনো নেই")+"\nAirfield অভিযান: "+(s.actionCompleted?"সম্পূর্ণ":s.actionCheckpoint>0?"Checkpoint সেভ আছে":"শুরু করা যায়");
        string signature = game.IsFinished ? "end:" + s.ending : game.DialogTitle + game.DialogText + game.Choices.Count;
        if (signature == dialogSignature) return;
        dialogSignature = signature;
        dialogTitle.text = DhakaBangla.Get(game.IsFinished ? s.ending : game.DialogTitle);
        dialogBody.text = game.IsFinished
            ? "আজকের হিসাব\n\nবাকি টাকা  ৳ " + DhakaBangla.Number(s.cash) +
              "     আয়  ৳ " + DhakaBangla.Number(s.earned) +
              "\nবাসে যাত্রা  " + DhakaBangla.Number(s.busTrips) +
              "     রিকশায় যাত্রা  " + DhakaBangla.Number(s.rickshawTrips) +
              "\nপার্সেল পৌঁছানো  " + DhakaBangla.Number(s.jobs) +
              "\nকাগজ " + (s.documents ? "নিরাপদ আছে" : "হারিয়েছে")
            : DhakaBangla.Get(game.DialogText);
        dialogBody.text = MobileCopy(dialogBody.text);
        for (int i = 0; i < options.Length; i++)
        {
            bool visible = game.IsFinished ? i == 0 : i < game.Choices.Count;
            options[i].style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            if (visible) options[i].text = game.IsFinished ? "আবার শুরু করি" : DhakaBangla.Get(game.Choices[i].label);
        }
    }
}
