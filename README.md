# The Long Reign

**House of Seljuk** · *From Steppe to Sultanate*

Spring, 1035. Your camp needs pasture, your households need grain, and Nishapur is not yours. Lead a Seljuk camp through the seasons in a historical mobile strategy game that combines a turn-based campaign with separate real-time battles.

## First chapter: Before Nishapur

- **Move with the seasons.** Inspect two pastures and a town market. Preview how each move affects grain and herd condition before ending the season. One turn represents three months.
- **Choose whether to fight.** Pay for access to disputed pasture, move away, or command your riders on a separate battlefield. Survivors return to the campaign; fighting does not consume an extra season.
- **Govern an existing city.** The chapter jumps forward to Nishapur in 1038. Repair its market for income or fund a garrison so your camp can move on.

## Development status

This prototype implements **one turn**, using Unity and C# with placeholder map markers. Start with 6 grain and herd condition 5; inspect two pastures or a town market, revise the order, then end spring once. Summer is the stopping point. Battles, city management, saving, and the rest of the seasonal economy are not implemented. No signed mobile build is published.

## Run the prototype

1. In Unity Hub install **Unity 6000.3.30f1**. For the first phone target (iPhone), include **iOS Build Support** and install Xcode on your Mac.
2. Add the repository root as a local project. Allow first import to finish. Open `Assets/Scenes/Spring1035.unity`, set the Game view to landscape, and press Play. Tap or click a destination; nothing should move until **End spring**. Exit and re-enter Play mode to reset.
3. For a phone build, select iOS in **File → Build Profiles**, switch platform, then choose **Long Reign → Build iOS Xcode project**. This exports the scene in landscape to `Builds/iOS`. Open `Unity-iPhone.xcodeproj` there, configure your own development signing team and a unique bundle ID if required, choose a connected iPhone, and Run. Do not commit signing files or the export.

### Android test APK

In Unity Hub, add Android Build Support, Android SDK & NDK Tools, and OpenJDK to the pinned editor. Review the module license terms during installation. Select Android in **File → Build Profiles**, switch platform, then choose **Long Reign → Build Android test APK**. The APK is written to `Builds/Android/TheLongReign.apk`. This is a local test build, not a Play Store bundle. No release signing key is needed.

### Checks

With .NET 8 SDK installed, run `dotnet run --project Checks/CampChecks.csproj`. This tests the actual campaign model independently of Unity. Verify that changing selection spends nothing, all three destinations match their preview, and repeated commits cannot alter summer. This is **not** an editor, rendering or device test.

On the phone, try each route from a fresh launch, compare the summer totals to the preview, and tap **End spring** twice. Check text and buttons against the screen cutout. Record device, OS, orientation and pass/fail before calling the mobile setup verified.

[Unity setup](https://github.com/ElvinMammadov/The-Long-Reign/issues/2) · [First playable turn](https://github.com/ElvinMammadov/The-Long-Reign/issues/1) · [MVP roadmap](https://github.com/ElvinMammadov/The-Long-Reign/issues)

## History and game design

The campaign draws on the rise of the Great Seljuks in 11th-century Khorasan. The seasonal clock, resource values, and individual pasture dispute are game-design choices, not a reconstruction of one household's journey. The [historical art brief](https://github.com/ElvinMammadov/The-Long-Reign/issues/3) tracks the evidence behind the people, places, and objects shown in the game.
