# Wars of the Nomads: Seljuks

*From Steppe to Sultanate*

Spring, 1035. Your camp needs pasture, your households need grain, and Nishapur is not yours. Lead a Seljuk camp through the seasons in a historical mobile strategy game that combines a turn-based campaign with separate real-time battles.

[Read the MVP specification](MVP.md) for the playable chapter, the 3D camp and mounted formation requirements, and what remains beyond today’s rules prototype.

## First chapter: Before Nishapur

- **Move with the seasons.** Inspect two pastures and a town market. Preview how each move affects grain and herd condition before ending the season. One turn represents three months.
- **Choose whether to fight.** Pay for access to disputed pasture, move away, or command your riders on a separate battlefield. Survivors return to the campaign; fighting does not consume an extra season.
- **Govern an existing city.** The chapter jumps forward to Nishapur in 1038. Repair its market for income or fund a garrison so your camp can move on.

## Development status

The opening regional map shows the mobile Seljuk camp and eight cities across approximate 1035 spheres of power. Tap a place to select it, or hold it for half a second for options. The map is a tilted 3D relief built from public elevation data and coloured from NASA satellite imagery, with tree markers on wooded ground, with the cities at their real positions; drag to pan, pinch or use − and + to zoom. Heights are exaggerated about twenty times. Borders show the realms of about 1 May 1035, drawn as midpoints between the towns each one held; see [the realm list, sources and confidence](docs/realms-1035.md). The map fills the whole screen. Its only readout is what the camp’s yurts earn each season; stores are shown under **Camp orders**. Only the camp and owned holdings expose their private balances; foreign cities show public trade and ownership and allow 3D visits. Grazing rights are not ownership. Coin is counted in dinars, the gold coin of Khorasan. The camp starts with none and earns them from its felt workshop and from raiding. **Camp orders** opens the existing seasonal game. The yurt close-up is a stylized Khorasan frontier camp built from original meshes. Use **Inspect riders** for a close look at three mounted archers and two sword-bearing retainers. The irrigated strip gives way to dry, broken uplands; the riders follow the relief. See the [dated art references and reconstruction limits](docs/khorasan-art.md). Tap a yurt to inspect campaign supplies, or tap the tether or mounted riders and then open ground to move the formation. Drag to pan; pinch or use the zoom buttons to inspect. **Campaign map** returns to the seasonal game; **Visit camp** reopens the valley. This is a movement and art prototype: no enemy units, building construction, navigation around terrain or campaign costs in the valley yet.

The prototype plays **one full year**, from spring through winter. Start with 6 grain and herd condition 5. After spring, staying costs no travel grain and moving costs 1. Autumn shows the winter ration requirement (6 grain) before you choose where to harvest, trade or graze. Winter previews include rations and travel. Each grain missing costs 1 herd condition; stores never become negative. Winter settlement ends the year, whether or not the camp met its rations. Use **Practice battle** to travel to **Dry Pass**, a separate, uninhabited Khorasan practice ground. The river, yurts, sheep and tether stay at camp. Tap a friendly mounted group or its roster button (I Archers, II Retainers, III Scouts), then the 3D pasture to move. The selection ring follows the active group; numbered destination flags persist for all moving friendly groups. Rivals have square standards and letter labels. Roles distinguish squads visually; there are no weapon-specific attacks yet. The side with more formations in the banner zone scores time; outnumbered formations in the zone lose morale and leave at zero. First to 12 seconds of control wins; after 75 seconds, higher score wins (equal scores draw). Pause or withdraw at any time. Return to camp without spending a season or changing supplies. At the start of summer a fictional rival claims the upper pasture. Pay 5 grain, leave it closed, or fight at Dry Pass. Only a campaign victory opens it by force; survivors carry back, and neither fighting nor paying spends a season. Meadow and market remain available. Practice battles remain separate. **Camp yurts** lists four yurts the camp can raise, one per season, without spending the season; they then work on their own. The felt workshop (3 grain) adds 2 dinars every season. The herders' yurt (2 grain) adds 1 herd condition every season except winter. The grain store (2 dinars) lowers winter rations from 6 to 4. The warriors' yurt (3 dinars) lets the camp raise a mounted squad for 3 dinars and 1 grain, up to the three squads a battle fields. Once a year, in summer or autumn, **Raid the caravan road** sends the riders to Dry Pass: victory brings 4 grain and 3 dinars, lost squads stay lost, and win or lose the town shuts its market for the rest of that season and the next. These are prototype values, and the raid reuses the banner contest: there is no caravan on the field yet. Encounter state is in memory only. City management and saving are not implemented. No signed mobile build is published.

## Project layout

Group gameplay by feature under `Assets/WarsOfTheNomads/`. Today there is one feature: `Campaign/Rules/` owns the season and resources in plain C#; `Campaign/UI/` sends player orders and displays the rules’ results; `Campaign/Scenes/` holds the playable scene. Its two runtime styles stay in `Campaign/UI/Resources/`. Keep platform build tools in `Assets/WarsOfTheNomads/Editor/` and engine-independent rule checks in `Checks/`. `Battle/` owns the standalone practice rules and field UI. Add a City folder only when its first playable feature exists. Move Unity assets with their `.meta` files to preserve references.

## Run the prototype

1. In Unity Hub install **Unity 6000.3.30f1**. For the first phone target (iPhone), include **iOS Build Support** and install Xcode on your Mac.
2. Add the repository root as a local project. Allow first import to finish. Open `Assets/WarsOfTheNomads/Campaign/Scenes/Spring1035.unity`, set the Game view to landscape, and press Play. Tap or click a destination; nothing should move until **End spring**. Exit and re-enter Play mode to reset.
3. For a phone build, select iOS in **File → Build Profiles**, switch platform, then choose **Wars of the Nomads → Build iOS Xcode project**. This exports the scene in landscape to `Builds/iOS`. Open `Unity-iPhone.xcodeproj` there, configure your own development signing team and a unique bundle ID if required, choose a connected iPhone, and Run. Do not commit signing files or the export.

### Android test APK

Install Android Build Support with Android SDK & NDK Tools and OpenJDK in Unity Hub. Switch to Android in **File → Build Profiles**, then select **Wars of the Nomads → Build Android test APK**. The local output is `Builds/Android/WarsOfTheNomadsSeljuks.apk`; the Android device build is not yet verified.

### Checks

With .NET 8 SDK installed, run `dotnet run --project Checks/CampChecks.csproj`. This tests the actual campaign model independently of Unity. Verify that changing selection spends nothing, all 81 four-season routes match their previews, and repeated commits never skip a season. The same command exercises the independent battle model, including pause, morale and the three principal outcomes. This is **not** an editor, rendering or device test.

On the phone, try each route from a fresh launch, compare the summer totals to the preview, and tap **End spring** twice. Check text and buttons against the screen cutout. Record device, OS, orientation and pass/fail before calling the mobile setup verified.

[Unity setup](https://github.com/ElvinMammadov/Wars-of-the-Nomads-Seljuks/issues/2) · [First playable turn](https://github.com/ElvinMammadov/Wars-of-the-Nomads-Seljuks/issues/1) · [MVP roadmap](https://github.com/ElvinMammadov/Wars-of-the-Nomads-Seljuks/issues)

## History and game design

The campaign draws on the rise of the Great Seljuks in 11th-century Khorasan. The seasonal clock, resource values, and individual pasture dispute are game-design choices, not a reconstruction of one household's journey. The [historical art brief](https://github.com/ElvinMammadov/Wars-of-the-Nomads-Seljuks/issues/3) tracks the evidence behind the people, places, and objects shown in the game.
