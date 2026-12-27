using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class DhakaAdventure : MonoBehaviour
{
    public DhakaMovement player;
    public DhakaActionBridge action;
    public bool InAction => action!=null&&action.InAction;
    public DhakaRunState State { get; private set; } = new DhakaRunState();
    public DhakaPlace[] Places { get; private set; }
    public DhakaPlace Nearby { get; private set; }
    public bool Started { get; private set; }
    public bool MapOpen { get; private set; }
    public bool HasDialog => Choices.Count > 0;
    public bool IsFinished => !string.IsNullOrEmpty(State.ending);
    public bool CanMove => Started && !HasDialog && !MapOpen && !IsFinished && !InAction;
    public string DialogTitle { get; private set; }
    public string DialogText { get; private set; }
    public List<DhakaChoice> Choices { get; } = new List<DhakaChoice>();
    public string Notice { get; private set; } = "";
    public string Objective => State.actionAccepted ? "উত্তরের গলিতে যান — airfield অভিযান" : !State.documents ? "Recover your bag at the tea stall"
        : !State.stamped ? "Get your documents stamped at the market desk"
        : "Submit your documents at the office before 5 PM";
    public DhakaPlace Target => Find(State.actionAccepted?"action_entry":!State.documents ? "tea" : !State.stamped ? "stamp" : "office");

    private Vector3 previousPosition;
    private float noticeUntil;
    private float eventCooldown;

    private bool resolving;
    private float walkSpeed;
    private float runSpeed;

    private void Awake()
    {
        Places = FindObjectsByType<DhakaPlace>(FindObjectsSortMode.None);
        player.InteractRequested += Interact;
        player.PhoneRequested += ToggleMap;
        player.MovementGate = () => CanMove;
        walkSpeed = player.walkSpeed;
        runSpeed = player.runSpeed;
        previousPosition = player.transform.position;
    }

    private void Start() => ShowWelcome();

    private void OnDestroy()
    {
        player.InteractRequested -= Interact;
        player.PhoneRequested -= ToggleMap;
        player.MovementGate = null;
    }

    public DhakaPlace Find(string id) => Array.Find(Places, place => place.id == id);

    private void Update()
    {
        if(InAction){previousPosition=player.transform.position;return;}
        float distance = Vector3.Distance(previousPosition, player.transform.position);
        previousPosition = player.transform.position;
        Nearby = null;
        float nearest = 3.1f;
        foreach (var place in Places)
        {
            float separation = Vector3.Distance(player.transform.position, place.transform.position + Vector3.up);
            if (separation < place.radius && separation < nearest)
            {
                Nearby = place;
                nearest = separation;
            }
        }
        if (Time.unscaledTime > noticeUntil)
            Notice = "";
        if (!Started || HasDialog || player.IsPaused || IsFinished)
            return;
        State.minutes += Time.deltaTime * 4;
        if (MapOpen)
            State.battery = Mathf.Max(0, State.battery - Time.deltaTime * 0.75f);
        else
            State.battery = Mathf.Max(0, State.battery - Time.deltaTime * 0.015f);
        if (MapOpen && State.battery <= 0)
        {
            MapOpen = false;
            Toast("Battery empty. Follow street signs or ask at a checkpoint.");
        }
        float effort = player.IsRunning ? 1.8f : 0.6f;
        State.stamina = Mathf.Clamp(State.stamina - distance * effort + (distance < 0.01f ? Time.deltaTime * 1.5f : 0), 0, 100);
        float tired = State.stamina < 10 ? 0.6f : 1;
        float rain = State.minutes < State.rainEndMinute ? 0.8f : 1;
        player.walkSpeed = walkSpeed * tired * rain;
        player.runSpeed = State.stamina < 10 ? player.walkSpeed : runSpeed * rain;
        if (State.minutes >= 1080)
            Finish("The city kept you");
        if (eventCooldown > 0)
            eventCooldown -= Time.deltaTime;
        if (CanMove && !IsFinished && eventCooldown <= 0)
        {
            foreach (var place in Places)
            {
                if (place.kind == DhakaPlaceKind.Encounter && !State.resolved.Contains(place.id) &&
                    Vector3.Distance(player.transform.position, place.transform.position) < 5)
                {
                    DhakaStreetEncounters.Open(this, place);
                    break;
                }
            }
        }
    }

    public void NewRun()
    {
        State = new DhakaRunState { seed = UnityEngine.Random.Range(1, 100000) };
        eventCooldown = 10;
        Notice = "";
        Started = true;
        MapOpen = false;
        Choices.Clear();
        player.UnlockControls();
        player.SetPaused(false);
        Warp(State.position);
        Toast("First stop: the document desk in the market. Keep your bag close.");
    }

    public void ShowWelcome()
    {
        Show("A DAY IN DHAKA", "A new city. One appointment. One backpack.\n\nGet your documents stamped at the market, then reach Office Para before 5 PM.\n\nWalk, bargain, catch a bus or earn your next fare. Keep your bag close.",
            new DhakaChoice("START A NEW DAY", NewRun));
        if (DhakaSaveStore.Read() != null)
            Choices.Add(new DhakaChoice("CONTINUE SAVED JOURNEY", ContinueRun));
        if(action!=null)Choices.Add(new DhakaChoice("নতুন দিন + airfield অভিযান",()=>{NewRun();action.Accept();}));
        if(action!=null)DialogText="একই ঢাকার শহরে কাজ, বেঁচে থাকা এবং action অভিযান।\n\nশহরের কাজ: বাজারে কাগজে সিল নিয়ে অফিসে জমা দিন। দোকান, বাস–রিকশা ও parcel কাজ আছে।\n\nAction চাইলে নিচের ‘নতুন দিন + airfield অভিযান’ বেছে নিন। অস্ত্র জোগাড়, ground fight, fighter battle—শেষে একই শহরে ফিরে আসুন।";
    }

    public void Show(string title, string text, params DhakaChoice[] choices)
    {
        player.CancelTouchInput();
        MapOpen = false;
        DialogTitle = title;
        DialogText = text;
        Choices.Clear();
        Choices.AddRange(choices);
    }

    public void Choose(int index)
    {
        if (resolving || index < 0 || index >= Choices.Count || player.IsPaused)
            return;
        resolving = true;
        var action = Choices[index].action;
        Choices.Clear();
        try
        {
            action();
            if (Started && State.minutes >= 1080 && !IsFinished) Finish("The city kept you");
            if (Started) Save(false);
        }
        finally { resolving = false; }
    }

    public void CloseDialog() => Choices.Clear();

    public void Toast(string text)
    {
        Notice = text;
        noticeUntil = Time.unscaledTime + 6;
    }

    public bool Spend(int cash, float minutes)
    {
        if (cash > State.cash)
        {
            Toast("Not enough cash. Parcel work is available beside the tea stall.");
            return false;
        }
        State.cash -= cash;
        State.spent += cash;
        State.minutes += minutes;
        return true;
    }

    public void Warp(Vector3 destination)
    {
        var controller = player.GetComponent<CharacterController>();
        controller.enabled = false;
        player.transform.position = destination;
        controller.enabled = true;
        previousPosition = destination;
        State.position = destination;
        Physics.SyncTransforms();
    }

    public void Interact()
    {
        if (!CanMove || player.IsPaused || Nearby == null)
            return;
        OpenPlace(Nearby);
    }

    public void OpenPlace(DhakaPlace place)
    {
        if (place == null || IsFinished)
            return;
        switch (place.kind)
        {
            case DhakaPlaceKind.Action:
                action?.Offer();break;
            case DhakaPlaceKind.Stamp:
                if (State.stamped) { Toast("Your documents are stamped. Head to Office Para."); return; }
                if (!State.documents) { Toast("Recover your documents at the tea stall first."); return; }
                Show("The document desk", "Bhai, stamp chara hobe na.\n\nThe office needs a verified copy. The queue costs time, and the stamp costs Tk 120.",
                    new DhakaChoice("STAMP PAPERS  /  Tk 120 + 45 min", () => {
                        if (Spend(120, 45)) { State.stamped = true; Toast("Stamped! The office is north of the market."); }
                    }), new DhakaChoice("COME BACK LATER", CloseDialog));
                break;
            case DhakaPlaceKind.Tea:
                if (!State.documents)
                {
                    Show("A familiar backpack", "The tea seller kept your bag after someone left it here. Your documents are inside.",
                        new DhakaChoice("THANK HIM AND COLLECT  /  15 min", () => { State.documents = true; State.minutes += 15; Toast("Documents recovered. You can continue."); }));
                    return;
                }
                Show("Cha er dokan", "Ek cup cha? Ektu boshen.\n\nCatch your breath, watch the street and plan your next move.",
                    new DhakaChoice("TEA + SNACK  /  Tk 35 + 15 min", () => { if (Spend(35, 15)) { State.stamina = 100; State.tea++; Toast("A little tea goes a long way. Energy restored."); } }),
                    new DhakaChoice("REST FOR FREE  /  25 min", () => { State.minutes += 25; State.stamina = Mathf.Min(100, State.stamina + 60); }),
                    new DhakaChoice("BACK TO THE STREET", CloseDialog));
                break;
            case DhakaPlaceKind.Charge:
                Show("Charging counter", "Maps are useful until the screen goes black.",
                    new DhakaChoice("CHARGE PHONE  /  Tk 30 + 20 min", () => { if (Spend(30, 20)) State.battery = 100; }),
                    new DhakaChoice("SAVE MY CASH", CloseDialog));
                break;
            case DhakaPlaceKind.Job:
                if (State.parcel) { Toast("Deliver your parcel to the pharmacy, north of the market."); return; }
                Show("A quick delivery", "The tea seller needs a small parcel taken to the pharmacy. Payment on delivery.\n\nYou can return for another job when money gets tight.",
                    new DhakaChoice("TAKE PARCEL  /  Earn Tk 140 at pharmacy", () => { State.parcel = true; State.minutes += 5; Toast("Parcel in your backpack. Pharmacy is on the west side of the market."); }),
                    new DhakaChoice("MAYBE LATER", CloseDialog));
                break;
            case DhakaPlaceKind.JobDrop:
                if (!State.parcel) { Toast("No parcel to deliver. Ask beside the tea stall for work."); return; }
                Show("Delivery received", "Shomoy moto ashchen! Here is your payment.",
                    new DhakaChoice("HAND OVER PARCEL  /  +Tk 140", () => {
                        if (!State.parcel) return;
                        State.parcel = false; State.cash += 140; State.earned += 140; State.jobs++; State.minutes += 5;
                        Toast("Tk 140 earned. That buys you options.");
                    }));
                break;
            case DhakaPlaceKind.Office:
                if (!State.documents || !State.stamped) { Toast(Objective); return; }
                Show("You made it to Office Para", "The clerk reaches for your paperwork. This is the end of today's journey.",
                    new DhakaChoice("SUBMIT DOCUMENTS", () => Finish(State.minutes <= 1020 ? "Dhaka, handled." : "Better late than never.")),
                    new DhakaChoice("NOT YET", CloseDialog));
                break;
            case DhakaPlaceKind.SafeSpot:
                Show(place.title, "You can breathe here.\n\nMarket desk is on the east side. The pharmacy is on the west. Office Para is farther north.",
                    new DhakaChoice("REST  /  10 min", () => { State.minutes += 10; State.stamina = Mathf.Min(100, State.stamina + 30); }),
                    new DhakaChoice("SAVE JOURNEY", () => Save()),
                    new DhakaChoice("KEEP WALKING", CloseDialog));
                break;
            default:
                OpenTravelOrEncounter(place);
                break;
        }
    }

    private void OpenTravelOrEncounter(DhakaPlace place) => DhakaStreetEncounters.Open(this, place);

    public void ResolveEvent(string id)
    {
        if (!State.resolved.Contains(id))
            State.resolved.Add(id);
        eventCooldown = 12;
    }

    public void ToggleMap()
    {
        if (!Started || HasDialog || IsFinished || player.IsPaused)
            return;
        if (State.battery <= 0) { Toast("Phone battery empty. Follow signs or visit the charging counter."); return; }
        MapOpen = !MapOpen;
        player.CancelTouchInput();
    }

    public void Save(bool notify = true)
    {
        if (!Started) return;
        action?.SyncInventory();
        State.position = InAction ? action.Entrance : player.transform.position;
        bool saved = DhakaSaveStore.Write(State);
        if (!saved || notify) Toast(saved ? "Journey saved." : "Could not save this journey. Check available storage.");
    }

    public void ContinueRun()
    {
        var saved = DhakaSaveStore.Read();
        if (saved == null) { Toast("Save unavailable. Start a new day."); ShowWelcome(); return; }
        State = saved;
        Started = true;
        Choices.Clear();
        MapOpen = false;
        player.UnlockControls();
        Warp(saved.position);
        if (IsFinished) player.LockControls();
        Toast("Back on the street. Your journey is restored.");
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused && Started) Save(false);
    }

    private void OnApplicationQuit()
    {
        if (Started) Save(false);
    }

    public void Finish(string ending)
    {
        if (IsFinished) return;
        State.ending = ending;
        Choices.Clear();
        MapOpen = false;
        player.LockControls();
        Save(false);
    }
}



