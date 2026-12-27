using UnityEngine;

public readonly struct JourneyLeg
{
    public readonly string Place,Task,Use,Hint,Boss;
    public readonly int Length,Count;
    public readonly float Lane;
    public JourneyLeg(string place,string task,string use,string hint,int length,float lane,int count,string boss="")
    {
        Place=place;Task=task;Use=use;Hint=hint;Length=length;Lane=lane;Count=count;Boss=boss;
    }
}

public static class JourneyPlan
{
    private static readonly JourneyLeg[][] legs=new JourneyLeg[7][];
    public static JourneyLeg[] For(int n)=>legs[n-3];
    static JourneyPlan()
    {
        legs[0]=new[]{
            new JourneyLeg("PIER","Secure the launch","BOARD","Stay inside the yellow lines. Clear the pier and tap BOARD.",54,-3,8),
            new JourneyLeg("BUOY RUN","Pass the shoals","", "Steer through the shoals. Dodge the marked lanes. Tap FIRE on patrols.",190,0,7),
            new JourneyLeg("FREIGHTER","Find the side channel","","Pass left of the ship. Green repair packs restore hull and boost.",230,0,7),
            new JourneyLeg("DELTA","Beach at the jungle","","Avoid the amber lanes. Tap FIRE to strike when the shield drops.",180,0,7,"Barracuda")
        };
        legs[1]=new[]{
            new JourneyLeg("TRACKS","Follow the ridge flags","TRACK","Follow the marker. Tap READ at three sets of tracks. Avoid mud. Jump the marked pit.",64,-6,10),
            new JourneyLeg("WINCH","Lower the bridge","LOWER","Tap FREE at both locks. Jump the pit, then tap LOWER at the winch.",68,5,10),
            new JourneyLeg("FALLS","Climb to the ridge","CLIMB","Sprint over the bridge. Duck at the trunk. Reach the flags before the flood.",60,-3,2),
            new JourneyLeg("RIDGE","Find the Hunter","SEARCH","Defeat the Hunter, then search the map case near the ridge.",74,4,10,"Hunter")
        };
        legs[2]=new[]{
            new JourneyLeg("CLIFF","Cross the broken ridge","HOOK IN","Line up with the amber stripes. Tap JUMP before the edge. The next crossing may be on the other side.",54,0,4),
            new JourneyLeg("PASS","Climb to the saddle","CLIMB","Avoid the amber rings. Let each boulder roll past before crossing.",65,0,4),
            new JourneyLeg("CABLE","Reach the zipline","ZIPLINE","Jump the gaps and attach to the cable. Steer through the green openings.",68,0,4),
            new JourneyLeg("STATION","Outrun the avalanche","BOARD","Sprint to the green flags. Duck under both beams and jump the gap.",76,0,0)
        };
        legs[3]=new[]{
            new JourneyLeg("COACH 8","Unlock the blue hatch","UNLOCK","Follow the key carrier. Tap TAKE by the dropped card. Duck at signals. Jump the marked coupling and keep away from the edges.",52,-1,6),
            new JourneyLeg("SLEEPER","Seal the rear coach","SEAL","Follow the markers. Tap GUIDE at each hatch to move three passengers to the rear coach.",58,1,7),
            new JourneyLeg("COUPLING","Detach the rear cars","DETACH","At each lock, tap RELEASE as the white needle crosses the green zone. Detach at the marked coupler.",60,-1,6),
            new JourneyLeg("ENGINE","Reach the engine","BRAKE","Defeat the Conductor, then tap BRAKE at the cab before the 75-second countdown ends.",66,0,6,"Conductor")
        };
        legs[4]=new[]{
            new JourneyLeg("DEPOT","Get to the off-roader","DRIVE","Take the yellow fuel can. Clear the depot and tap DRIVE.",60,4,8),
            new JourneyLeg("SALT FLATS","Break through the convoy","","Avoid the oncoming truck and wrecks. Tap FIRE and dodge the marked lanes.",210,0,8),
            new JourneyLeg("SANDSTORM","Follow the road lamps","","Counter the gusts. Pull back to brake and use the green repair crates.",245,0,9),
            new JourneyLeg("SHELTER","Reach the bunker","","Change lanes when the Road King signals a ram. Tap FIRE to return fire.",200,0,8,"Road King")
        };
        legs[5]=new[]{
            new JourneyLeg("POWER","Restore circuit A","POWER A","Avoid the orange scan. Cross on green. Tap SWITCH at both marked panels, then restore circuit A.",62,-6,8),
            new JourneyLeg("RELAY","Match the power code","LINK","Read the rising bars on the three consoles. Link them from shortest to tallest.",66,5,8),
            new JourneyLeg("PUMP","Drain the flooded wing","PUMP","Weave around the pipes. Tap VENT at the blue valve to refill your air, then sprint to the pump.",76,3,4),
            new JourneyLeg("WARD","Free your brother","RELEASE","Cut power at three marked consoles. Dodge the pulse, then defeat Sentinel.",72,-5,9,"Sentinel")
        };
        legs[6]=new[]{
            new JourneyLeg("PLAZA","Evacuate the plaza","RESCUE","Cross when the stripe turns green. Tap GUIDE beside each civilian, then take the stairs.",70,5,12),
            new JourneyLeg("SKYBRIDGE","Cross the roofs","ZIPLINE","Jump the striped gaps and ride the line before the roof collapses.",68,0,3),
            new JourneyLeg("GARAGE","Open the hangar road","OVERRIDE","Tap DIVERT at two traffic boxes. Use the override at the exit to raise the shutter.",72,-4,12),
            new JourneyLeg("HELIPAD","Face Commander Voss","EXTRACT","Avoid the marked lanes and shockwaves. Reach the pilot after Voss falls.",82,0,13,"Commander Voss")
        };
    }
}
