using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public sealed class DhakaMovementHud : MonoBehaviour
{
    public DhakaMovement player;
    public DhakaDeliveryObjective objective;
    private Text objectiveLabel;
    private Text resultLabel;
    private Button submitButton;
    private GameObject completionPanel;
    private GameObject joystickPanel;
    private GameObject runPanel;
    private GameObject pausePanel;
    private RectTransform safeRoot;
    private Text pauseLabel;
    private Text status;
    private Rect previousSafeArea;
    private Font font;

    private void Start()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var canvasObject = new GameObject("Movement Controls", typeof(RectTransform));
        canvasObject.SetActive(false);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        safeRoot = new GameObject("Safe Area", typeof(RectTransform)).GetComponent<RectTransform>();
        safeRoot.SetParent(canvasObject.transform, false);
        ApplySafeArea();

        var header = Panel("Instructions", new Vector2(0, 1), new Vector2(290, -64), new Vector2(520, 84));
        Label(header.transform, "A DAY IN DHAKA\nWASD / Joystick - Move    Shift / RUN - Run", 21);

        var pad = Panel("Joystick", Vector2.zero, new Vector2(132, 132), new Vector2(170, 170));
        joystickPanel = pad.gameObject;
        var knob = Panel("Handle", Vector2.one * 0.5f, Vector2.zero, new Vector2(64, 64), pad.transform);
        knob.GetComponent<Image>().color = new Color(0.94f, 0.71f, 0.22f, 1);
        knob.GetComponent<Image>().raycastTarget = false;
        var joystick = pad.gameObject.AddComponent<DhakaJoystick>();
        joystick.player = player;
        joystick.handle = knob;

        var run = Panel("Run", new Vector2(1, 0), new Vector2(-110, 120), new Vector2(130, 80));
        runPanel = run.gameObject;
        Label(run.transform, "RUN", 28);
        run.gameObject.AddComponent<DhakaRunButton>().player = player;

        var pause = Panel("Pause", Vector2.one, new Vector2(-110, -64), new Vector2(150, 70));
        pausePanel = pause.gameObject;
        pauseLabel = Label(pause.transform, "PAUSE", 23);
        pause.gameObject.AddComponent<Button>().onClick.AddListener(() => player.SetPaused(!player.IsPaused));

        var state = Panel("Status", new Vector2(0.5f, 1), new Vector2(0, -205), new Vector2(500, 55));
        status = Label(state.transform, "", 23);
        state.GetComponent<Image>().color = Color.clear;
        state.GetComponent<Image>().raycastTarget = false;

        if (objective != null)
            CreateObjectiveControls();

        if (EventSystem.current == null)
            new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
        canvasObject.SetActive(true);
    }

    private RectTransform Panel(string name, Vector2 anchor, Vector2 position, Vector2 size, Transform parent = null)
    {
        var rect = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
        rect.SetParent(parent != null ? parent : safeRoot, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.GetComponent<Image>().color = new Color(0.07f, 0.13f, 0.15f, 0.9f);
        return rect;
    }

    private Text Label(Transform parent, string text, int size)
    {
        var label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        label.transform.SetParent(parent, false);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = new Vector2(8, 4);
        label.rectTransform.offsetMax = new Vector2(-8, -4);
        label.font = font;
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.text = text;
        label.raycastTarget = false;
        return label;
    }

    private void Update()
    {
        if (safeRoot == null)
            return;
        if (previousSafeArea != Screen.safeArea)
            ApplySafeArea();
        pauseLabel.text = player.IsPaused ? "RESUME" : "PAUSE";
        status.text = player.IsPaused && !player.ControlsLocked ? "Paused - Resume or press Esc" : "";
        if (objective != null)
            UpdateObjectiveControls();
    }

    private void CreateObjectiveControls()
    {
        var info = Panel("Objective", new Vector2(0.5f, 1), new Vector2(0, -143), new Vector2(580, 64));
        objectiveLabel = Label(info.transform, "", 22);
        info.GetComponent<Image>().raycastTarget = false;

        var submit = Panel("Submit Documents", new Vector2(1, 0), new Vector2(-155, 235), new Vector2(220, 78));
        Label(submit.transform, "SUBMIT / E", 24);
        submitButton = submit.gameObject.AddComponent<Button>();
        submitButton.onClick.AddListener(() => objective.TrySubmit());

        var result = Panel("Delivery Complete", Vector2.one * 0.5f, Vector2.zero, new Vector2(570, 260));
        completionPanel = result.gameObject;
        var message = Panel("Result Message", Vector2.one * 0.5f, new Vector2(0, 45), new Vector2(540, 120), result);
        message.GetComponent<Image>().color = Color.clear;
        resultLabel = Label(message.transform, "", 26);
        var restart = Panel("Restart", Vector2.one * 0.5f, new Vector2(0, -78), new Vector2(230, 64), result);
        restart.GetComponent<Image>().color = new Color(0.25f, 0.38f, 0.34f);
        Label(restart, "PLAY AGAIN", 25);
        restart.gameObject.AddComponent<Button>().onClick.AddListener(objective.Restart);
        completionPanel.SetActive(false);
    }

    private void UpdateObjectiveControls()
    {
        bool complete = objective.IsComplete;
        objectiveLabel.transform.parent.gameObject.SetActive(!complete);
        objectiveLabel.text = objective.CanSubmit
            ? "Office entrance reached. Submit your documents."
            : "Deliver your documents to the office entrance\n" + Mathf.CeilToInt(objective.Distance) + " m away";
        submitButton.gameObject.SetActive(objective.CanSubmit);
        completionPanel.SetActive(complete);
        joystickPanel.SetActive(!complete);
        runPanel.SetActive(!complete);
        pausePanel.SetActive(!complete);
        if (complete)
        {
            var duration = System.TimeSpan.FromSeconds(objective.ElapsedSeconds);
            resultLabel.text = "DELIVERY COMPLETE\nDocuments received at the office.\nJourney time " + duration.ToString(@"mm\:ss");
        }
    }

    private void ApplySafeArea()
    {
        previousSafeArea = Screen.safeArea;
        Vector2 screen = new Vector2(Screen.width, Screen.height);
        safeRoot.anchorMin = previousSafeArea.position / screen;
        safeRoot.anchorMax = (previousSafeArea.position + previousSafeArea.size) / screen;
        safeRoot.offsetMin = safeRoot.offsetMax = Vector2.zero;
    }
}
