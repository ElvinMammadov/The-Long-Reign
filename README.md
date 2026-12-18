# Wars of the Nomads: Seljuks

*From Steppe to Sultanate*

Spring, 1035. Your camp needs pasture, your households need grain, and Nishapur is not yours. Lead a Seljuk camp through the seasons in a historical mobile strategy game that combines a turn-based campaign with separate real-time battles.

[Read the MVP specification](MVP.md) for the playable chapter, the 3D camp and mounted formation requirements, and what remains beyond today’s rules prototype.

## First chapter: Before Nishapur

- **Move with the seasons.** Inspect two pastures and a town market. Preview how each move affects grain and herd condition before ending the season. One turn represents three months.
- **Choose whether to fight.** Pay for access to disputed pasture, move away, or command your riders on a separate battlefield. Survivors return to the campaign; fighting does not consume an extra season.
- **Govern an existing city.** The chapter jumps forward to Nishapur in 1038. Repair its market for income or fund a garrison so your camp can move on.

## Development status

This is a rules and art prototype of one year, 1035. Its rules are checked by an automated suite; the newer screens have been built and launched on an iPhone simulator but not yet played through by hand. City management and saving are not implemented, encounter state is in memory only, and no signed mobile build is published.

### Regional map

- **Terrain.** The opening screen is a tilted 3D relief from Baghdad to Bukhara, built from public elevation data and coloured from NASA satellite imagery, with tree markers on wooded ground. Heights are exaggerated about twenty times.
- **Controls.** Drag to pan; pinch or use − and + to zoom. Tap a place to select it, or hold it for half a second for options. Foreign cities allow a 3D visit; the camp opens the valley.
- **Realms.** Borders show 24 realms as of about 1 May 1035, drawn as midpoints between the towns each one held. Steppe and desert that no state ruled are left uncoloured. See [the realm list, sources and confidence](docs/realms-1035.md).
- **Readout.** The bar shows the season, **Camp orders** and what the camp’s yurts earn each season. Stores are shown under **Camp orders**.
- **Places.** Eight cities stand at their real positions. The camp’s pasture, meadow and market are game places near Nasa.

### The seasonal year

- **Seasons.** Start with 6 grain and herd condition 5. Each season, choose the upper pasture, the river meadow or the town market; the preview shows the result before you commit. After spring, moving costs 1 grain and staying costs none.
- **Winter.** Autumn shows the winter ration (6 grain). Each grain missing costs 1 herd condition; stores never go negative. Winter settlement ends the year.
- **Pasture dispute.** At the start of summer a fictional rival claims the upper pasture. Pay 5 grain, leave it closed, or fight at Dry Pass. Only a victory opens it by force. Survivors carry back, and neither paying nor fighting spends a season.

### Camp yurts, dinars and raiding

Coin is counted in dinars, the gold coin of Khorasan. The camp starts with none.

| Yurt | Cost | Effect |
|---|---|---|
| Felt workshop | 3 grain | +2 dinars every season |
| Herders’ yurt | 2 grain | +1 herd condition every season except winter |
| Grain store | 2 dinars | Winter rations 6 → 4 grain |
| Warriors’ yurt | 3 dinars | Raise a mounted squad for 3 dinars and 1 grain |

- **Building.** **Camp yurts** raises one yurt per season without spending the season. Yurts then work on their own; there is no manual trading.
- **Recruiting.** The camp holds at most the three squads a battle fields, so recruiting replaces losses.
- **Raiding.** Once a year, in summer or autumn, **Raid the caravan road** sends the riders to Dry Pass. Victory brings 4 grain and 3 dinars. Lost squads stay lost, and win or lose the town shuts its market for the rest of that season and the next.
- **Limits.** All values are prototype numbers. The raid reuses the banner contest: there is no caravan on the field. Yurts are a list, not buildings in the 3D camp.

### Battle at Dry Pass

**Practice battle** opens a separate, uninhabited practice ground. Tap a friendly mounted group or its roster button (I Archers, II Retainers, III Scouts), then the ground to move. The side with more formations in the banner zone scores time; outnumbered formations there lose morale and leave at zero. First to 12 seconds of control wins; after 75 seconds the higher score wins, and equal scores draw. Pause or withdraw at any time. Roles differ only visually; there are no weapon-specific attacks yet. A practice battle changes nothing in the campaign.

### The 3D camp

**Visit camp** opens a stylized Khorasan frontier camp built from original meshes. Tap a yurt to inspect supplies, or tap the tether or riders and then open ground to move the five-rider formation. Drag to pan; pinch or use the zoom buttons. **Inspect riders** gives a close look at three mounted archers and two sword-bearing retainers. This is a movement and art prototype: no enemy units, construction, pathfinding around terrain or campaign costs. See the [art references and reconstruction limits](docs/khorasan-art.md).

## Project layout

Gameplay is grouped by feature under `Assets/WarsOfTheNomads/`. Move Unity assets with their `.meta` files to preserve references.

| Path | Holds |
|---|---|
| `Campaign/Rules/` | The seasonal year, yurts, dinars, raid and pasture dispute, in plain C# with no Unity types |
| `Campaign/UI/` | The seasonal panel, the regional map (`RealmMap`, `RealmTerrain`) and the realm data (`Realms1035`) |
| `Campaign/UI/Resources/` | Styles, and `KhorasanRelief.bytes`, the generated elevation and ground colour |
| `Campaign/Scenes/` | The one playable scene, `Spring1035.unity` |
| `Battle/` | The banner battle rules and field UI |
| `Valley/` | The 3D camp, city visits, meshes and shader |
| `Editor/` | The iOS and Android build menu items |
| `Checks/` (repo root) | Rule checks that run without Unity |
| `Tools/` (repo root) | `build_relief.py`, which regenerates the map’s elevation and colour data |
| `docs/` | Realm sources and art references |

Add a City folder only when its first playable feature exists.

## Run the prototype

1. In Unity Hub install **Unity 6000.3.30f1**. For the first phone target (iPhone), include **iOS Build Support** and install Xcode on your Mac.
2. Add the repository root as a local project. Allow first import to finish. Open `Assets/WarsOfTheNomads/Campaign/Scenes/Spring1035.unity`, set the Game view to landscape, and press Play. Tap or click a destination; nothing should move until **End spring**. Exit and re-enter Play mode to reset.
3. For a phone build, select iOS in **File → Build Profiles**, switch platform, then choose **Wars of the Nomads → Build iOS Xcode project**. This exports the scene in landscape to `Builds/iOS`. Open `Unity-iPhone.xcodeproj` there, configure your own development signing team and a unique bundle ID if required (the build sets `com.elvinmammadov.warsofthenomads`), choose a connected iPhone, and Run. Do not commit signing files or the export.

### iPhone simulator

The **Build iOS Xcode project** menu item targets a device. A simulator build needs two Player settings changed first: Target SDK set to Simulator SDK and the simulator architecture set to ARM64. Build the exported project with `xcodebuild -sdk iphonesimulator` and install it with `xcrun simctl install`. This has been done by hand on an iPhone 18 Pro simulator; there is no menu item for it yet.

### Android test APK

Install Android Build Support with Android SDK & NDK Tools and OpenJDK in Unity Hub. Switch to Android in **File → Build Profiles**, then select **Wars of the Nomads → Build Android test APK**. The local output is `Builds/Android/WarsOfTheNomadsSeljuks.apk`; the Android device build is not yet verified.

### Map data

`python3 Tools/build_relief.py` regenerates `KhorasanRelief.bytes`. It needs network access and only the Python standard library. Keep its bounds in step with `RealmTerrain.cs`.

### Checks

With .NET 8 SDK installed, run `dotnet run --project Checks/CampChecks.csproj`. This tests the actual campaign model independently of Unity. It checks that changing selection spends nothing, all 81 four-season routes match their previews, and repeated commits never skip a season. It also covers the pasture dispute, camp yurts and their seasonal output, recruiting, the yearly raid and the market closing after it, and the battle model, including pause, morale and the principal outcomes. This is **not** an editor, rendering or device test.

On the phone, try each route from a fresh launch, compare the summer totals to the preview, and tap **End spring** twice. Check text and buttons against the screen cutout. Record device, OS, orientation and pass/fail before calling the mobile setup verified.

[Unity setup](https://github.com/ElvinMammadov/Wars-of-the-Nomads-Seljuks/issues/2) · [First playable turn](https://github.com/ElvinMammadov/Wars-of-the-Nomads-Seljuks/issues/1) · [MVP roadmap](https://github.com/ElvinMammadov/Wars-of-the-Nomads-Seljuks/issues)

## History and game design

The campaign draws on the rise of the Great Seljuks in 11th-century Khorasan. The seasonal clock, resource values, camp yurts, caravan raid and pasture dispute are game-design choices, not a reconstruction of one household's journey. The realm borders follow [checked sources](docs/realms-1035.md) but are approximations. One known departure: in spring 1035 the Seljuks were still camped in Khwarazm and crossed into Khorasan in May, while the game starts the camp on the Nasa frontier. The [historical art brief](https://github.com/ElvinMammadov/Wars-of-the-Nomads-Seljuks/issues/3) tracks the evidence behind the people, places, and objects shown in the game.
