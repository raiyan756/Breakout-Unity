using UnityEngine;

public static class EclipseStory {
    public static readonly Vector2[] Sites={
        new(.15f,.77f),new(.16f,.43f),new(.13f,.15f),new(.39f,.16f),new(.62f,.19f),
        new(.86f,.16f),new(.87f,.43f),new(.87f,.72f),new(.57f,.77f),new(.46f,.46f)
    };
    public static readonly string[] Titles={"Airport Under Siege","Frozen Frontier","Prison Break","Highway Havoc","Into the Deep","The Dead City","Sky Hunters","Temple of Shadows","Volcanic Island","The Final Reckoning"};
    public static readonly string[] Intro={
        "Evacuate Haven terminal. Get three passengers to the last cargo flight.",
        "Reach the mountain relay before the lake breaks apart.",
        "Free the prisoners and reach the roof before lockdown.",
        "Catch the stolen convoy on the rain-slick coastal highway.",
        "Dive to the wreck and recover the flight recorder.",
        "Find the hospital survivors and get to the last train.",
        "Rescue the stranded crew above the island chain.",
        "Read the seals and recover the key to the fortress.",
        "Cross the lava fields before the island erupts.",
        "Breach Eclipse headquarters and bring your brother home."
    };
    public static readonly string[] Ending={
        "The cargo plane lifts off. Smoke pours from its left engine.",
        "The relay answers. Eclipse has traced your signal.",
        "The freed courier points to a convoy leaving the island.",
        "A recorder fell into the lagoon. Its beacon is still blinking.",
        "The tape names a hospital. Someone inside is calling for help.",
        "The last train reaches a helipad. The rescue crew is missing.",
        "A rescued pilot draws three symbols in the sand.",
        "The seals reveal a passage through the volcano.",
        "The ash clears. Raven's fortress stands across the strait.",
        "UNKNOWN   /   Ryan... Eclipse was only the beginning."
    };
    static readonly string[] Call={
        "Ryan, the arrivals hall is on fire. Eclipse came for the file your brother brought back.",
        "We lost the engines. Get warm before you cross the ice.",
        "Hold it down. We can reach the roof if you open the cell blocks.",
        "The courier saw the truck turn east. Take the bike.",
        "The recorder sank below the reef. The wreck is breaking up.",
        "Is anyone there? The ward went dark. I can hear them outside.",
        "Three rooftops. One helicopter. Fuel is tight.",
        "The temple map is a song. Follow the symbols in order.",
        "The vents are opening. Get to the cable before the mountain goes.",
        "Ryan, it's me. Raven has sealed the core. Can you hear me?"
    };
    static readonly string[] Reply={
        "I see people at the gate. Keep that cargo plane here.",
        "I see an orange roof. I'll make for the shelter.",
        "No gear. I'll take the quiet route.",
        "Rain's getting worse. I'll watch the brake lights.",
        "I'll check the air stations on the way down.",
        "Stay with me. I'll get the generator going.",
        "Mark each landing zone. I'll bring them back.",
        "The markings on the floor match the pilot's sketch.",
        "I can see the fortress through the smoke.",
        "Loud and clear. Save me a seat on the way out."
    };
    public static string[][] Radio(){
        var lines=new string[20][];
        System.Array.Copy(ChapterRoutes.Radio,lines,10);
        for(int i=0;i<10;i++)lines[10+i]=new[]{(i==9?"BROTHER|":i==2?"COURIER|":i==5?"MEDIC|":"PILOT|")+Call[i],"RYAN|"+Reply[i],"CONTROL|"+Intro[i]};
        return lines;
    }
    public static string Title(int n)=>n<=10?ChapterRoutes.Names[n-1]:Titles[n-11];
    public static string Summary(int n)=>n<=10?ChapterRoutes.Descriptions[n-1]:Intro[n-11];
}
