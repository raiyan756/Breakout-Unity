# Breakout

A 20-mission action game for Android built with Unity and C#. The campaign moves from street combat to river chases, moving trains and aerial battles.

![Breakout campaign artwork](Game/Assets/Resources/Breakout/Islands.png)

## Open the project

1. Install Unity **6000.6.11f1** via Unity Hub. For Android, add Android Build Support with its SDK, NDK and OpenJDK.
2. Clone the repository with Git.

   ~~~sh
   git clone https://github.com/raiyan756/Breakout-Unity.git
   ~~~

3. In Unity Hub, choose **Projects → Add → Add project from disk**, then select **Breakout-Unity/Game**. This is the folder containing Assets, Packages and ProjectSettings.
4. Allow Unity to restore packages and import assets on first launch. Open **Assets/Scenes/Adventure.unity** and press **Play**. Use a landscape Game view. For mobile input testing, use an Android device.

## Where to work

| Folder | Contents |
| --- | --- |
| [Game/Assets/Scripts/Action](Game/Assets/Scripts/Action) | Core gameplay, combat, camera, UI and missions |
| [Game/Assets/Scripts/Chapter2](Game/Assets/Scripts/Chapter2) | Campaign logic for missions 11–20 |
| [Game/Assets/Resources](Game/Assets/Resources) | Runtime art, models, textures, fonts and audio |
| [Game/Assets/Tests](Game/Assets/Tests) | Project-specific checks and playthrough scripts |
| [Game/Assets/Editor](Game/Assets/Editor) | Import and build tools |
| [Design](Design) | Concepts, development notes and historical QA captures |

## Android

The initial snapshot is **1.3.5** (version code **26**), package **com.raiya.breakout**, ARM64, IL2CPP. For a local test, choose **File → Build Profiles → Android**, switch to the Android profile and use the standard Unity build controls with debug signing. Use a distinct application identifier to keep a test installation separate from a signed release.

The Windows release script [Build-Chapter1.ps1](Build-Chapter1.ps1) builds the game using the publisher's local signing setup. It requires separately provisioned credentials. The repository excludes the release keystore, passwords, generated players, device saves and Unity caches. Keep signing material outside version control.

## Art and credits

See [world models](Design/Visual%20Upgrade/Credits.md), [surface textures](Design/QA/Islands%20Release/Credits.md), [characters](Game/Assets/ThirdParty/Kenney/Protagonists/Source.txt), [runtime art and voice](Game/Assets/Resources/Breakout/Credits.txt), [music](Game/Assets/Audio/Credits.txt), [Barlow](Game/Assets/Resources/Breakout/AtlasType/OFL.txt) and [Hind Siliguri](Game/Assets/Fonts/OFL.txt). Third-party material retains its individual license notices.

Design reports and the original how-to and planning files are historical records. They may describe earlier controls, internal checkpoints or builds kept outside this repository.
