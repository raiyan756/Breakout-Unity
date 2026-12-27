using UnityEngine;

public static class ChapterRoutes
{
    public static readonly string[] Names={
        "Breakout","Operation Lifeline","River of Fury","The Lost Jungle","Edge of Death",
        "Midnight Express","Dust Storm","Underground Zero","City Under Siege","Wings of Freedom"
    };
    public static readonly string[] Descriptions={
        "Follow the radio lead through the market. Outwit the Captain.",
        "Free the pilot. Turn the loading crane against the Warden.",
        "Cut past the freighter and shake off the Barracuda.",
        "Track the Hunter, lower the bridge and escape the flood.",
        "Rescue a climber, ride the cable and race the avalanche to the train.",
        "Rescue three passengers and stop the express before the broken bridge.",
        "Drive the salt flats. Lose the convoy before the storm closes in.",
        "Restart the pumps. Find your brother behind the flooded lab.",
        "Evacuate the tower. Face Voss above the city.",
        "Take flight. Outrun the interceptors and land at Haven."
    };
    public static readonly string[] Endings={
        "The Captain's radio is still live. A pilot at the docks knows where your brother went.",
        "The pilot is safe. The main road is gone. Take the river.",
        "The hull is leaking. Follow the old jungle trail inland.",
        "The Hunter's map marks a train beyond the ridge.",
        "The last train is moving. Get aboard.",
        "Passengers safe. A desert patrol just passed with your brother's ID.",
        "The convoy trail ends at a hidden lift under the dunes.",
        "Your brother is free. The voice on the radio was Voss all along.",
        "Voss is down. The pilot has your brother. East Airfield is open.",
        "Your brother is waiting at Haven. A last transmission crackles through. “This is only the beginning.”"
    };
    public static readonly string[][] Radio={
        new[]{"CONTROL|Ryan, your brother is alive. The Captain took his radio.","RYAN|I need a way out of this alley.","CONTROL|Take the guard's weapon. Choose a route through the market and get to the gate."},
        new[]{"CONTROL|Black Veil is holding a pilot in the cargo terminal.","PILOT|Power down the water feed. Route power to the bridge before you raise it.","RYAN|I'll find your container number in the office and take the officer's card.","PILOT|Watch the Warden. Take the remote. Lure him onto the stripes and drop the load twice."},
        new[]{"PILOT|The bridge is gone. There's a launch at the pier.","RYAN|Where does the river lead?","PILOT|Past the freighter. Steer between the buoys. The Barracuda patrols the bend."},
        new[]{"PILOT|Track the flags. Watch for tigers, bears and pits.","RYAN|I see tracks leading to the falls.","PILOT|Release both bridge locks before the river rises. The Hunter has the map."},
        new[]{"RYAN|The map ends at a cliff.","PILOT|Jump at the stripes. A climber is stranded near the orange tent.","RYAN|I’ll get them out, then take the cable to the station."},
        new[]{"PASSENGER|The driver is gone. A guard has the keycard.","RYAN|I'll get everyone to the rear. Keep your heads down.","PILOT|Duck at signals. Jump marked gaps. Stay near the center on bends."},
        new[]{"PILOT|Fuel up the truck by the rail depot.","RYAN|Their convoy is heading straight into a sandstorm.","PILOT|Follow the road lamps. Brake before the wrecks and watch for the Road King."},
        new[]{"CONTROL|Switch on both circuits. Your brother is in the lower ward.","RYAN|How do you know that?","CONTROL|Avoid the scanner. Link short to tall, then vent at the blue valve."},
        new[]{"VOSS|Thank you for opening the vault, Ryan. You led us right to the pilot.","BROTHER|That's the voice from the radio!","RYAN|Stay with me. Guide the three survivors to the stairs. Then we go after Voss."},
        new[]{"PILOT|Your brother is with me. Eighteen defenders hold the runway.","RYAN|Where do we meet?","PILOT|Haven. Green rings repair your jet. Get past the Ace squadron and meet us on the runway."}
    };
    public static readonly Color[] Colors={
        new Color(.17f,.59f,.66f),new Color(.18f,.48f,.36f),new Color(.43f,.62f,.73f),
        new Color(.32f,.38f,.55f),new Color(.76f,.48f,.26f),new Color(.15f,.48f,.54f),new Color(.31f,.32f,.57f)
    };
}
