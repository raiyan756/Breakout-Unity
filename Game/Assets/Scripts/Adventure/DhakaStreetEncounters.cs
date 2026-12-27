using UnityEngine;

public static class DhakaStreetEncounters
{
    public static void Open(DhakaAdventure game, DhakaPlace place)
    {
        if (place.kind == DhakaPlaceKind.Bus) { Bus(game, place); return; }
        if (place.kind == DhakaPlaceKind.Rickshaw) { Rickshaw(game, place); return; }
        if (game.State.resolved.Contains(place.id)) { game.Toast("You know this part of the city now."); return; }
        switch (place.id)
        {
            case "crowd": Crowd(game); break;
            case "rain": Rain(game); break;
            case "shortcut": Shortcut(game); break;
        }
    }

    private static Vector3 Arrival(bool office) => office ? new Vector3(-7, 1.05f, 37) : new Vector3(-7, 1.05f, -1);

    private static void Ride(DhakaAdventure game, bool office, int cash, int minutes, bool bus, bool wrong = false)
    {
        if (!game.Spend(cash, minutes)) return;
        if (bus) game.State.busTrips++; else game.State.rickshawTrips++;
        game.State.stamina = Mathf.Min(100, game.State.stamina + 15);
        game.Warp(wrong ? new Vector3(7, 1.05f, -24) : Arrival(office));
        game.Show(wrong ? "Wrong bus. Familiar problem." : "Your stop!",
            wrong ? "The conductor meant a different route. You are back near the terminal. Ask for the route next time.\n\nYour bag is safe. The road north is still open."
                  : office ? "Office Para. The last part is on foot. Check your papers before heading to the desk."
                           : "Market stop. The document desk is across the road, on the east side.",
            new DhakaChoice("STEP BACK INTO THE CITY", game.CloseDialog));
    }

    private static void Bus(DhakaAdventure game, DhakaPlace place)
    {
        bool office = place.id == "bus_market";
        game.Show("Bus conductor", office ? "Office Para! Office Para!\n\nTk 60. Traffic can turn a short ride into a long wait."
            : "Bazar! Bazar! Uthen bhai!\n\nTk 60. Several buses use this stop. Confirm the route before you climb aboard.",
            new DhakaChoice("CHECK ROUTE, THEN BOARD", () => {
                game.Show("The road is barely moving", "This is the right bus. A knot of traffic blocks the next crossing.\n\nDecide before paying the fare.",
                    new DhakaChoice("TAKE THE BUS  /  Tk 60 + 70 min", () => {
                        game.ResolveEvent("traffic");
                        Ride(game, office, 60, 70, true);
                    }),
                    new DhakaChoice("WALK INSTEAD  /  Free", () => {
                        game.ResolveEvent("traffic");
                        game.Toast("You leave the queue behind. Follow the road north.");
                    }));
            }),
            new DhakaChoice("BOARD IN A HURRY  /  Tk 60 + 45 min / route risk", () => {
                bool wrong = (game.State.seed + game.State.busTrips) % 3 == 0;
                game.ResolveEvent("wrong_bus");
                Ride(game, office, 60, 45, true, wrong);
            }),
            new DhakaChoice("KEEP WALKING", game.CloseDialog));
    }

    private static void Rickshaw(DhakaAdventure game, DhakaPlace place)
    {
        bool office = place.id == "rickshaw_market";
        game.Show("Rickshaw stand", "Jaben? Tk 180.\n\nThe driver knows the side roads. You can pay the asking fare or spend time negotiating.",
            new DhakaChoice("AGREE  /  Tk 180 + 35 min", () => Ride(game, office, 180, 35, false)),
            new DhakaChoice("OFFER Tk 140  /  Negotiating takes 10 min", () => {
                game.State.minutes += 10;
                game.ResolveEvent("fare");
                bool accepts = game.State.seed % 2 == 0;
                game.Show(accepts ? "Thik ache, uthen!" : "Bhai, ei bhara te hobe na.",
                    accepts ? "The driver accepts Tk 140. You have a deal." : "The driver holds firm at Tk 180. You can still walk away.",
                    new DhakaChoice(accepts ? "RIDE  /  Tk 140 + 35 min" : "RIDE  /  Tk 180 + 35 min",
                        () => Ride(game, office, accepts ? 140 : 180, 35, false)),
                    new DhakaChoice("WALK AWAY", game.CloseDialog));
            }),
            new DhakaChoice("I WILL WALK", game.CloseDialog));
    }

    private static void Crowd(DhakaAdventure game)
    {
        game.Show("A hand near your backpack", "The crossing is packed. Someone bumps your shoulder, then reaches toward your bag.\n\nYou have a moment to react.",
            new DhakaChoice("HOLD BAG IN FRONT  /  +20 min", () => {
                game.State.minutes += 20; game.ResolveEvent("crowd"); game.Toast("Documents safe. You move through the crowd carefully.");
            }),
            new DhakaChoice("RUSH THROUGH  /  Risk money or documents", () => {
                game.ResolveEvent("crowd");
                if (game.State.seed % 2 == 0)
                {
                    game.State.documents = false;
                    game.State.parcel = false;
                    game.Toast("Your backpack is missing. A vendor saw it taken toward the tea stall!");
                }
                else
                {
                    int lost = Mathf.Min(80, game.State.cash);
                    game.State.cash -= lost; game.State.spent += lost;
                    game.Toast("You kept the bag, but lost Tk " + lost + ". Stay alert.");
                }
            }),
            new DhakaChoice("ASK THE VENDOR FOR HELP  /  +10 min", () => {
                game.State.minutes += 10; game.ResolveEvent("crowd");
                game.Toast("The vendor makes room for you. 'Notun ashchen? Bag shamle!' Your bag is safe.");
            }));
    }

    private static void Rain(DhakaAdventure game)
    {
        game.Show("The sky opens", "Rain drums on the tin roofs. The road shines, fares climb, and everyone searches for shelter.",
            new DhakaChoice("WAIT UNDER A CANOPY  /  +30 min, +15 energy", () => {
                game.State.minutes += 30; game.State.stamina = Mathf.Min(100, game.State.stamina + 15);
                game.ResolveEvent("rain"); game.Toast("The shower passes. The city starts moving again.");
            }),
            new DhakaChoice("KEEP MOVING  /  -20 energy, slower for 60 min", () => {
                game.State.stamina = Mathf.Max(0, game.State.stamina - 20);
                game.State.rainEndMinute = game.State.minutes + 60;
                game.ResolveEvent("rain"); game.Toast("Shoes soaked. Protect the documents and keep going.");
            }),
            new DhakaChoice("BUY A RAIN COVER  /  Tk 60 + 5 min", () => {
                if (!game.Spend(60, 5)) return;
                game.ResolveEvent("rain"); game.Toast("The documents stay dry. Small purchase, big relief.");
            }));
    }

    private static void Shortcut(DhakaAdventure game)
    {
        game.Show("Bhai, shortcut ache!", "A local points through the back lanes. It could save time. It could also be another detour.",
            new DhakaChoice("FOLLOW THE SHORTCUT  /  Uncertain route", () => {
                game.ResolveEvent("shortcut");
                bool good = game.State.seed % 3 != 1;
                game.State.minutes += good ? 10 : 45;
                game.Warp(good ? new Vector3(-7, 1.05f, 39) : new Vector3(-7, 1.05f, 17));
                game.Toast(good ? "A real shortcut! Office Para is just ahead." : "A locked gate. You circle back to the market road.");
            }),
            new DhakaChoice("ASK FOR DIRECTIONS  /  +10 min", () => {
                game.ResolveEvent("shortcut"); game.State.minutes += 10; game.State.battery = Mathf.Min(100, game.State.battery + 5);
                game.Toast("A student lends you a power bank for a moment. Office is straight north. +5% battery.");
            }),
            new DhakaChoice("STICK TO THE MAIN ROAD", () => { game.ResolveEvent("shortcut"); game.Toast("A familiar route can be worth the extra steps."); }));
    }
}

