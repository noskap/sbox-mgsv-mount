# How it works

The detail behind the README: what each stage reads from the games and how it becomes models, NPCs, weapons,
vehicles and maps in s&box, with what is left out. Developer scripts and the plan are in `DEVELOPMENT.md`.

## Status in detail

Metal Gear Survive (stages S0 to S3c, 2026-12-20, not yet seen in s&box; see "How it works" and
`docs/SURVIVE_RESEARCH.md`): the third mount reads Survive's own archives (SQAR version 2), names 72.4% of its files with
the existing dictionaries (the rest are mostly textures, which models find by hash anyway) and registers its models
and textures the way the other two do (S0, S1). S2 assembles its people and creatures: 145 characters (116 of Survive's
own plus the 29 Phantom Pain animals and people it ships again, which stay off its NPCs page when The Phantom Pain is
installed): the player built from its clothing parts, base staff with faces from Survive's own face table, story
characters, Wanderers and their outfits, creatures, bosses and Metal Gears, each with a ragdoll. S3 gives all 145 of
them Survive's own motion sets (or The Phantom Pain's animal sets it ships): they spawn standing and playing their idle
(Metal Gear RAY, which has no looping clip, holds the settled end of its arrival), and turn into their ragdoll on the
first hit (the NPCs and the killable bosses since 2026-12-21 only once their health runs out). S3b makes the 49 Wanderers
and the Spider, Mimic and Gecko into NPCs that wander, notice you by Survive's own sight and hearing tables, come to
look and go for you. S3c makes them attack, each kind in its own way with the game's own attack clips (swipes, grabs,
charging blows, the Shell's crystal slam, the Bomber's blast, the Spider's pounce, the Mimic's tail stab and leap, the
Gecko's kicks, charge and gatling), buries the Mimic as a plant-like lure that grabs from under the floor and bursts out, adds the Siren camera as
a flying sentinel that follows you and raises the alarm, flies Aerial in high circles with swoops, walks Gluttony and the
Lord of Dust (its four segments following the head like a snake), and lets Gluttony, Aerial, the Lord of Dust and Metal
Gear REX attack (Metal Gear RAY only stands: its archive has too little to fight with). Its creatures now make their
own sounds (built 2026-12-20, offline only): the footsteps, rattles, groans, breaths and roars stored as events in their
animations, played from the game's own sound banks at the bone each event names ("Creature sounds" below). Sounds is ❔
for Survive and ❔ for the MGSV games too (built 2026-12-20, not yet heard in s&box: soldiers speak their callouts and play their animations' footsteps, rattles and foley, and the effects' blasts sound; see "Animation sounds"). Its creatures'
attacks and hits now show the game's own particle effects (built 2026-12-20, offline only): hit splashes, the
wanderers' dissolve, explosions, muzzle flashes, the Lord of Dust's and Gluttony's dust, REX's laser and the Siren
camera's sight line, read from the game's .vfx files ("Particle effects" below).
Its player weapons (stage S5, built 2026-12-21, not yet seen in s&box): 94 hand weapons with the game's names and numbers
are spawnable weapons: melee weapons that swing their combo and charged strike, bows that
draw and loose arrows, guns with the game's rate, magazine and fall-off, and the throwables and placed items ("Player
weapons" below).

Weapons (⚠️: the 5a models and the soldiers' guns seen in s&box 2026-12-21, the player guns not yet): every gun as one model on the Props page under
`weapons/<group>/`, assembled from its parts at their connection points, with named points (muzzle, ejection port, left
hand, ...) and, for the R&D weapons, paint colours as material groups. MGSV soldiers carry their game's gun in the
right hand (5b, built 2026-12-21; the gun in the hand seen in s&box), firing from its muzzle with its own flash and gunshot.
Player guns (5c, built 2026-12-21, not yet seen in s&box): every TPP gun with stats is a weapon on the spawn menu's
Weapons page, with the game's rate, trigger, magazine, carried rounds, spread and damage, its own fire sound and flash.
In first person Snake's own arms hold it, playing the game's aim, shot and reload for its gun family, and the gun's own
parts move with them: the slide or bolt cycling on each shot, the game's gun clip on a reload (not yet seen in s&box).
See "Weapons" below and
`docs/STAGE5_WEAPONS_RESEARCH.md`.

Models and Materials are static props (stage 1), checked in s&box on 2026-12-17 for both games. Materials are partial:
"layer" materials on the second UV set (579 TPP and 107 GZ surfaces: rocks, cliffs, buildings, D-Dog's coat) are drawn
since 2026-12-17. The mask's channel follows the game's shaders since 2026-12-23: blue for materials with two detail
normals, red for the rest; before, Afghanistan's earth banks were painted white. Of the 21 TPP models whose colour stayed the white placeholder after their
default variation, the avatar, its hair, the chopper's photo wall and the prologue photo (a stand-in: the game renders
that one at run time) are now dressed from the game's own data (`TableDressing`, since 2026-12-17, not yet seen in
s&box); Mother Base light panels, mirror cracks and a glass board are white by design; five never draw their white
slots; Volgin's fire pillar effect stays white (its look comes from an effect file the mount doesn't read). Layered
materials on the first UV set and default form variations (animal coats, weapon paint, horse gear) were checked in
s&box on 2026-12-17.
On the Props page, people still also appear as the separate pieces the game stores (a body without its head, hair or
chosen outfit parts).

Assembled people and animals (stage 2): 396 TPP and 21 GZ characters, each one model on one merged skeleton with a
ragdoll, standing on their origin (feet at Z = 0) so player-model swaps fit. Checked in s&box on 2026-12-17: spawned
from the NPCs page as ragdolls and used as swapped player models.

Animation (stage 3a, checked in s&box on 2026-12-19 for both games: characters stand playing their idle and turn into
ragdolls on damage, so Anims is ✅; NPCs is ⚠️ because there is no behaviour yet): each character's model carries a few of the
game's own looping clips, decoded from its motion archives and baked in: "idle", "walk", "run", "crouch_idle",
"aim_idle" (soldiers), "fly" (none baked yet). 382 of 396 TPP and 19 of 21 GZ characters get them; rats, birds and the
whale didn't (their archives weren't mapped to bones; rats and birds are since 2026-12-21, see "Animals"). NPC entries now spawn the character standing and playing its
idle; the first hit turns it into its ragdoll. There is no behaviour yet: it doesn't walk, turn or react.

Animals (built 2026-12-21, not yet seen in s&box): the Phantom Pain's animals on the NPCs page act by kind: goats,
sheep, zebras, donkeys and horses graze, wander and bolt; rats scurry; wolves, jackals, wild dogs and the bear roam,
threaten and attack; ravens, eagles, vultures and storks perch, take off, circle and land; D-Dog and the puppy follow
you. Rats and birds, whose archives have no rig, now get their clips too. See "Animals" below.

Outfit body groups and material groups (offline only so far): a character's outfit
choices are switchable in s&box. Body groups (66 TPP characters): soldier equipment (headgear: cap or helmet,
night-vision goggles, gas mask, throat cover, chest rig, armour) and the clothes looks that swap meshes ("look 1",
"look 2", ...), each with choice 0 the plain outfit the character is built in. Material groups: the hands'
skin tone on 149 soldiers and staff ("skin 0" lightest to "skin 4" darkest, "skin 5" a greyish tone, z00), built to
match the face (light faces skin 1, East Asian skin 2, dark skin 4; before, every face got the lightest hands); and
for animals and others dressed by their own variation (22 TPP characters), the variation's texture-only siblings ("coat
ber0_c00" / "coat ber0_c01" for the bear, Snake's and Quiet's alternative finishes). The default outfit is unchanged: every
character's skeleton, drawn triangles, ground offset, collision and ragdoll match the previous build exactly.

What the features above are built on:

| Format | What it is | TPP | GZ | Notes |
| --- | --- | --- | --- | --- |
| `.dat` (SQAR) | Archive | ✅ | ➖ | 15 archives, 129,672 files, all named. SnakeBite installs read the vanilla backups. Survive: 7 version 2 archives, 84,241 files, 72.4% named; every entry matches GzsTool's own listing (`QARXML`). |
| `.g0s` | Archive | ➖ | ✅ | 2 archives, 16,222 files, 99.7% named. `data_00.g0s` is a video. |
| `.fpk` / `.fpkd` | Package | ❔ | ❔ | Every package in both games parses offline (33,620 packages, 210,256 files inside). |
| Path dictionaries | File names | ✅ | ✅ | `Assets/dictionary`, compiled into the mount at build time (`tools/embed/dictionaries.py`). |
| `.fmdl` | Model | ✅ | ✅ | Static props from the meshes the game draws by default (LOD0). All 6,886 TPP and 754 GZ models convert offline with no errors; not yet seen in s&box. |
| `.ftex` / `.ftexs` | Texture | ✅ | ✅ | Every texture converts offline (TPP 26,414 including 4,152 found only in `.pftxs`; GZ 4,047); every texture a prop uses is found. Not yet loaded in s&box. |
| `.pftxs` | Texture bundle | ❔ | ❔ | Read for the TPP textures the archives lack (the bundle next to the model's package). GZ's hold nothing new. |
| `.parts`, `.fox2` (DataSet) | Character parts, map data | ❔ | ❔ | Every copy parses offline (TPP 3,892 `.parts` and 75,967 `.fox2`, GZ 337 and 516), with no layout mismatches. The character list reads the `.parts` under `/chara/`: main model, cover models (a prisoner's head), rig. GZ scrambles its strings; the index's paths name all but 75. |
| `.fv2` | Form variation (outfit) | ❔ | ➖ | On assembled people: mesh groups shown and hidden, textures swapped, and models attached (heads, hair, armour on bones; glasses and berets at connection points). Looks (clothes, skin, eyes) take their first option; soldier equipment (cap, helmet, night-vision goggles, gas mask, armour, throat cover) is off unless the recipe asks, the chest rig on, so each soldier wears one outfit. GZ needs none for its people. |
| Soldier tables (`.lua`) | Faces and outfits for generic people | ❔ | ➖ | `Soldier2FaceAndBodyData.lua` and the id tables, run by a small sandboxed Lua reader (data only): 300 outfits and 510 faces give 277 dressed people, faces spread across them from each kind's own pool (region, sex; unique faces never reused). GZ has no tables. |
| `.frig` | Animation rig | ❔ | ❔ | All 9 TPP rigs and GZ's one parse offline. Its units (orientation, local orientation, transform, two-bone and arm IK, animal legs) turn a clip's curves into bone rotations and positions for each character's own skeleton. Sahelanthropus-only unit types are not supported. |
| `.frdv` | Helper bones (twist, cloth) | ❌ | ❌ | Not read: helper bones keep their rest relative to their parent while animating. |
| `.fcnp` | Connection points | ❔ | ❔ | Every file parses offline (TPP 820, GZ 75). Models a .parts or variation hangs at a point (Miller's sunglasses, a beret, D-Dog's knife) are placed rigidly on the point's bone: 8 TPP and 2 GZ characters. |
| `.ph` | Game ragdoll physics | ❌ | ❌ | Not read: ragdolls are fitted to the skin instead. |
| `.mtar` | Motion archive | ❔ | ❔ | Every archive parses offline (TPP 390, GZ 13), both layouts: compact (TPP people and four-legged animals) and one FoxData clip each (GZ, TPP birds and faces). Clips are found by the hashed path of their `.gani`. |
| `.gani` | Animation clip | ❔ | ❔ | Every clip's curves decode offline (TPP 8,074, GZ 3,904): 12-, 13- and 15-bit quaternions, 16- and 32-bit vectors, and their delta forms. Played at 60 fps (the files don't store a rate; walk and run pace fit 60). Root travel is removed so loops play in place. Motion points, events and face shader tracks are skipped. |
| Weapon tables (`.lua`) | Weapons, their parts and stats | ❔ | ➖ | `EquipIdTable.lua`, `EquipParameters.lua` (the level_asset copy), `ChimeraPartsPackageTable.lua` and `EquipDevelopConstSetting.lua`, run by the data-only Lua reader (`WeaponTables`): 178 equip weapons, 499 gunBasic rows, 587 part files, 120 paints, 439 R&D weapons. GZ keeps its weapons in code. |
| `.lng2` | Display text | ❔ | ➖ | `LangFile`: the weapons' names (`tpp_weapon.eng.lng2`, 678 entries). |
| `.fox2` (levels) | What stands where | ❌ | ❔ | Camp Omega: models, arrays of models, lamps, tents, doors, soldiers and vehicles, the ground's tiles and materials, the sea, decals (`MapPlacements`, probe `MAP=1`). |
| `.htre` / `.tre2` | Ground | ❌ | ❔ | Heights, weights and materials of Camp Omega's 25 tiles and the coarse ground round them (`TerrainFile`). The Phantom Pain's have the same layout; its colours come cut from one sheet of 16 squares. |
| `.geom` | Collision | ❌ | ❔ | Both meshes of every model on Camp Omega (`GeomFile`), and the level's invisible walls. The Phantom Pain's version too, with its grids of blocks. |
| `.obr` | Grass, bushes, trees and stones | ❌ | ❔ | Camp Omega's 16,992 (`ObjectBrushFile`). |
| `.lba` | Places of one kind of thing | ❌ | ❔ | Camp Omega's barricades and agaves (`LocatorFile`). |
| `.vfxlb` | Places of effects | ❔ | ❔ | The Cyprus hospital's (`FxLocatorFile`); groups the game's scripts switch on are left out. |
| `.ftdp` | Roads | ❌ | ❔ | Camp Omega's 80 (`MapRoad`). |
| `.adm` | Ground's sounds | ❌ | ❔ | A grid of which ground sounds how (`MapAmbience`). |
| `.grxla` | Light list | ❌ | ❔ | Camp Omega's point and spot lights (`LightArrayFile`), used by the maps with lamps on. The Phantom Pain's entries too. |
| `.frt` | Soldiers' routes | ❌ | ❔ | Camp Omega's: points, stops, how long and which way he faces, where he runs (`RouteFile`). Ground Zeroes' layout only; and the searchlights he works; what else he does at a stop is left out. |
| `.fdes` | Pieces a thing falls into | ❌ | ❔ | The wooden guard tower's 41 pieces and where each sits (`FragmentFile`). |
| `.veh` / `.vdp` | Vehicle setup | ❔ | ❌ | TPP: the 10 vehicle bodies' `.veh` (wheels, suspension, grip, drive split, torque curve) and `.ph` (mass, centre of mass, body boxes) are read (`VehicleCatalog`, probe `VEHICLES=1`); `.vdp` is not. |
| `.vfx` | Particle effect | ❔ | ❔ | Every effect parses offline (Survive 1068, TPP 1217; Ground Zeroes 441 of 447) and plays headless; 13 are drawn on Survive's creatures with s&box particles. See "Particle effects" and `docs/SURVIVE_EFFECTS.md`. |
| `.sbp` / `.wem` / `.bnk` | Sound | ⚠️ | ⚠️ | MGSV: TPP's v88 banks: the soldiers' voice banks, their animations' sound events and the effects' sounds (84 packages indexed); Ground Zeroes' (also v88, 37 packages) for its doors, switches and background sound. Survive: its creature banks (v118, 147 of its 227 packages: the rest are voice, music and stubs), read a slice at a time; PCM, IMA ADPCM and Vorbis decoded (offline: all 492 sounds its creatures' clips can play). See "Creature sounds". |

In s&box a mount is indexed the first time something uses it: expand the game under **Games** on the spawn menu's
Props page, or pick it on the menu's maps page. The log (`logs/sbox.log`) then shows `MGSV TPP mount: …` /
`MGSV GZ mount: …` / `MG Survive mount: …` with file counts and timing.

## Modded installs

SnakeBite replaces some archives and keeps the vanilla ones as `*.original`. The mount reads the vanilla data where a
backup exists, so mods don't leak into the mount. See `docs/STAGE0_RESEARCH.md`.


## Features


### Props

- **Meshes:** every mesh the game draws by default at its highest detail. Shadow casters and meshes in hidden groups
  (broken pieces, glows, alternative parts) are left out. Converted from Fox Engine (Y up, metres, clockwise) to s&box
  (Z up, inches, counter-clockwise); front views of the poster, crates, drums, container and outhouse were checked in
  offline renders.
- **UI textures** (`UifTextureLoader`, `UifPieces`, since 2026-12-24, The Phantom Pain only, checked offline only, not
  yet seen in s&box): every named UI layout under `/Assets/tpp/ui/ModelAsset/` (the HUD, menus, iDroid) is a texture
  at `ui/<folder>/<layout>.vtex`, drawn the first time it's loaded (`UifRaster`, as the crosshairs and scopes are), for
  player addons to build the game's HUD from: e.g. `mount://mgsvtpp/ui/hud_damage/UI_hud_damage_angl.vtex` (the red
  arc a hit from that side shows), `ui/hud_lmenu/UI_hud_eqp_gage_base.vtex` and `UI_hud_eqp_gage_body.vtex` (the life
  gauge's frame and bar), `ui/hud_lmenu/UI_hud_eqp_body.vtex` (the weapon box), `ui/hud_headmark/UI_hud_headmark.vtex`.
  Below each, `all.vtex` draws everything in it, hidden parts too, and `<8 hex digits>.vtex` one node and what hangs
  from it, by its name's hash (the names themselves aren't known; `UI_TEX=<path text>` in `tools/verify.sh` lists each
  layout's nodes, what they draw and how far they reach). Every picture is centred on the layout's origin at 15 px a
  layout unit (a 1080-line screen's: 72 units high), so the pictures of one layout (at rest, `all`, its nodes) drawn
  centred at the same point and scale line up as the game lays them out, and an arc turned about its picture's centre
  turns about the layout's origin. Not read: where the game puts each layout on screen (so where separate layouts, such
  as the gauge's frame and bar, sit relative to each other is the addon's to choose), its animations and text (a layout that draws only text is an empty 1 px
  texture), and the shift the game sets at run time on sprites that pick one cell of a sheet (each sprite is drawn with
  the shift and repeat its material stores, so the action icon's circle is round and the life gauge has its three
  segments, but the weapon box's grade tags are blank at rest; the sheets themselves are textures at their game paths
  for an addon to pick cells from: `mark_equip_tag_alp`, a 4x4 grid of grade tags, `hud_lmn_frame_b_alp`, the ammo
  ticks in its top row, `cmn_btn_icon_a_alp`, the button prompts). The crosshairs and scopes are drawn as before,
  without the material's shift.
- **UI fonts** (`UiFontLoader`, `UiFonts`, `MgsvHudFonts`, since 2026-12-24, The Phantom Pain only, checked offline
  only, not yet seen in s&box): the 42 bitmap fonts the game's UI palettes name (`*_art.fox2`: each a glyph table
  `.fnt`, an atlas, a size on a 720-line screen and a spacing) are textures for player addons to set the HUD's numbers
  in: `ui/font/<font>.vtex` is the atlas, `ui/font/<font>.vtex/<code point, 4 hex digits>.vtex` one glyph's whole cell
  (e.g. `mount://mgsvtpp/ui/font/cmn-hud-art-M.vtex/0037.vtex`, a 7 in the HUD ammo count's font, white with its dark
  halo). The `MgsvHudFonts` component's static methods give each glyph's texture path, its box from the pen, the pen's
  step and a text's width at the font's size, so an addon lays a number out itself. Every font has the digits and
  `/ x % : . + -`. Not read: the system fonts (`.ffnt`, the scope zoom readout's), and other languages' fonts.
- **Game text** (`MgsvLang`, `LangTables`, since 2026-12-24, checked offline only, not yet seen in s&box): the game's
  own display text for player addons, which carry none. The `MgsvLang` component's static `Text(id)` takes a lang id
  (`eqp_cross_item`, `name_wp_1000`, `info_it_12020`) or its StrCode32 as 8 hex digits (`83806dee`) and gives the text
  in the player's language where the game has it (English, French, German, Italian, Japanese, Portuguese, Russian,
  Spanish: s&box's choice, or `mgsv_text_language`), English for any other and for any entry missing in it; null when
  the game has none. From every one of The Phantom Pain's text tables (32, about 15,900 entries a language: the
  consoles' system tables are left out) when it is mounted, else Ground Zeroes' (16, about 4,700). Raw, with the game's
  line breaks, `%d` and tags; `Plain(text)` turns a button glyph `<I=G=HOLD>` into `[HOLD]` and keeps a coloured
  run's words. `LANG_PROBE=1` checks the equip menu's labels in every language.
- **Materials:** the mount's own shader (`Assets/shaders/fox.shader`) reads the game's colour (`_bsm`), normal
  (`_nrm`, x in alpha, y in green) and specular (`_srm`: red specular, green roughness, blue how clearly metal mirrors
  its surroundings) textures as stored. Cut-out, alpha-blended, additive, two-sided and unlit surfaces follow the mesh's
  render flags.
  - **Metal** (since 2026-12-31, not yet seen in s&box): from the game's own table (`MaterialTable`,
    `material_params.fmtt`, 256 entries), which every material picks from by number (`MatParamIndex_0` to `_3`): how much
    it reflects head on, in what colour, and how metallic it is. A material with several entries has a map of where each
    goes (`MatParamMap_Tex_LIN`). The shader lights with that colour (`Shade`), so it is separate from the base colour.
    About 3% of TPP's materials start with a metal entry. Survive uses its own table (`/Assets/ssd/`). A default form
    variation can change the entries; material groups (weapon paints, coats) only swap textures so far. Decals are never
    metal.
  - **Normal maps** have green growing up the image in all three games, props, people, ground and decals alike (measured:
    the slopes of a height map only agree that way round). The mount's second tangent runs down it, so the shaders flip green.
  - **Paint layers:** `Layer_Tex_SRGB` through `LayerMask_Tex_LIN` (mask in red), at the layer's own UV repeat and shift:
    `LayerMul` techniques multiply (`base × lerp( 1, layer, mask )`), `LayerBl` ones blend (`lerp( base, layer, mask )`).
    Layers and masks on the second UV set ("_NrmUV_", "_NrmLyMskUV_", "_MaskUV_" techniques) read it through
    `F_SECONDARY_UV`; the mesh streams it only for those surfaces.
  - **Form variations:** the game dresses many models at runtime (animal coats, weapon paint, horse gear). The TPP mount
    reads every `.fv2` and applies each model's default variation (its `default/` file, else the closest name in the
    mirrored `fova` folder; 438 models). GZ needs none.
  - **Eyes** (`fox_3ddf_eye`, not yet seen in s&box): the iris ("Base_Tex2_SRGB", including the face's eye-colour
    choice) is drawn over the eyeball's dark placeholder disc, masked by the cornea's height map ("LensHeight_Tex_LIN")
    and slid behind it as the view moves ("HeightScale"), as the game's own shader does. The painted reflection
    ("ViewReflection_Tex_LIN") shows only in light that reaches the eye; the game adds it in the dark too. The sclera
    keeps its stored colour (a light beige). Eyes are never metal.
  - Not used yet: detail normals, dirt and blood. Missing textures fall back
    to white / flat / mid-rough. Textures are loaded at most 2048 px across.
- **Parts** (since 2026-12-31, not yet seen in s&box): a prop made of several mesh groups has each as a body group, the
  ones the game hides included (broken, lit or alternative versions). The first choice is how the game draws it, the second
  the opposite. s&box has room for 31; hidden ones go first. Collision and weight stay those of the default parts. Names
  are the game's where known (`mesh_group_dictionary.txt`), else `group_` and a number.
- **Collision and weight:** one convex hull of the solid surface for props up to 100 in long; bigger ones get surface
  slabs (as in the Fallout 3 mount) so doorways and truck beds stay open. Bullets hit the exact surface. Weight is the
  hull's volume times a density guessed from the name (hollow props 150 kg/m³, wood 250, metal containers and drums
  300, stone and sandbags 2200), between 0.5 and 2000 kg.
- **Hidden from the spawn menu:** shadow casters and collision helpers (`/shadow/`, `/collision/`, `_shdw`, `_coll`:
  10 in TPP, 1 in GZ) and GZ's one model whose path is unknown. They are still loadable by path. 7 TPP and 5 GZ listed
  models have nothing drawn by default (e.g. debris pieces only shown when something breaks) and load empty.

### People

- **The list** (`CharacterCatalog`): the soldier tables' outfits, each with a face and hair for its region and sex,
  then every character `.parts` file whose body the tables don't already dress. Faces are spread across recipes by a
  stable hash of the recipe's name, from the pool the game uses for that kind of person. Bodies that carry their own
  head keep it and get no table face: child soldiers, infected prisoners, XOF (wss0) and dds0_main1. A `.parts` body
  with no head of its own gets one: the avatar the avatar editor's first skin, face and hair, the other player bodies
  Snake's face and arm (women: a female table face), anyone else a table face of their sex. It is built when the index
  is (about 2 s for TPP) and kept with it in s&box's cache.
- **Player outfits' names** (`OutfitNames`, `MgsvOutfitNames`, since 2026-12-24, TPP, checked offline only): the 27
  player outfits' NPCs are titled in the game's own words, the R&D menu's suit names: each suit row's icon
  (`ui_st_<key>_alp`) is keyed by the body's model code, and its name is read from `tpp_item` ("Sneaking Suit
  (sna4_main0_def_v00)", "SV-Sneaking Suit", "Battle Dress, female" for a staff member's copy, "Naked (Gold)"). The
  fatigues (sna0) are named by the camo their body's texture is: Olive Drab, and Tiger Stripe for the one with the
  scarf. 25 are named (the two DLC fatigues, dla0 and dla1, share the one name the game has for them); the hospital gown (sna1) and the avatar
  keep the mount's titles. Their prefab paths are unchanged (still from the mount's titles), so saved scenes keep
  working; the new title is in the prefab's "Title" metadata and the NPC's name. Player addons can read a name without
  loading the prefab: `MgsvOutfitNames.NameOf( "sna2_main0_def_v00" )` ("SV-Sneaking Suit") or `TitleOf` (with the
  stem). `CATALOG=1 CATALOG_OUTFITS=1` lists them.
- **Body pictures and names** (`MgsvBodyInfo`, `BodyArt`, since 2026-12-24, checked offline only, not yet seen in
  s&box): for player addons' body choosers, by a body's model path (`mount://mgsvtpp/characters/<group>/<stem>.vmdl`):
  `Picture` (the game's own texture of it) and `PictureKind`, `Portrait`, `Swatch`, `NameId` (for `MgsvLang.Text`) and
  `Female`. Pictures: the R&D suit swatch of Snake's outfits and the staff copies of them (`EquipIcon/suit/ui_st_*`;
  Quiet's outfit swatches for her), the main cast's Mother Base photo (`StaffImage/mb_staff_face_*`), the staff photo of
  the table face a staff member, soldier or prisoner wears (`StaffImage/ui_face_NNN_0`, Soldier2FaceAndBodyData's
  column 12; the face is now kept with each body, the character list's version 9), the name plate of the cast without a
  photo (Skull Face, Ishmael, Eli, Tretij Rebenok, the Man on Fire), and Ground Zeroes' photo of Chico; a picture from the
  other game's files when only that one has it. Names: the suit's R&D name, the cast's names (hashes). The Phantom Pain:
  24 of 27 outfits with a swatch, 117 of 122 staff, 34 of 40 main characters and 66 of 91 soldiers with a picture.
  `CATALOG=1 CATALOG_ART=1` checks them.
- **One model per character** (`CharacterBuilder`): the body's skeleton plus any bones the other pieces add, matched by
  their hashed names; each piece's vertices moved onto the body's bones as the game binds them; meshes the game draws by
  default after the variations, at the highest detail. Then the colours the game fills in from outside a model
  (`TableDressing`) and the models hung at connection points (`CharacterAttachments`: rigid, 100% on their point's
  bone). Skeletons are kept to 256 bones (bones that move nothing are dropped first).
- **Ragdoll** (`CharacterRagdoll`): capsules fitted to the skin around pelvis, spine, chest, head, arms and legs (up to
  16), ball joints with limits guessed per joint, weight from height (75 kg at 1.75 m). Animals get bodies by shape and
  weight from their volume.
- **Outfit choices** (`CharacterBuilder`): every choice kind of a recipe variation whose options switch mesh groups
  becomes a body group (cap and helmet share "headgear"); each mesh that some choices draw and others don't goes into
  the first group that changes it, once per choice that draws it. Choice 0 is the recipe's outfit, then each other
  option, then "no ..." for equipment worn by default. A group's other kinds keep their built option, and options'
  texture swaps and attached models are only used for the built outfit. Groups past s&box's 64 choices in all are left
  out (none is today). Material groups: one kind per model (s&box picks one at a time): skin tone (choice kind 100)
  where a recipe variation offers it, else the body's own variation's texture-only siblings (up to 16). The model's
  "default" material group is the look as built; the matching named group is the same textures.
- **Not yet:** texture-only looks other than skin (camouflage layers, eyes) stay at their first
  option; material parameters from variations; GZ variations.

### Animation

- **Which clips** (`MotionCatalog`): a small table of the game's own looping clips per kind of character. Soldiers and
  Mother Base staff get the TPP soldier's assault-rifle set (`Soldier_common.mtar`: patrol idle, patrol walk, run,
  crouched ready idle, standing ready idle), other people the player's unarmed set (`player2_resident.mtar`), a few
  named people their own idle and walk (Ocelot, Quiet, Skull Face, Volgin, Eli, Mantis, the Skulls), animals their own
  archive's idle, walk and run (dogs, D-Dog and the puppy, horses, bear, goats, zebras). GZ uses its own soldier and
  player archives.
- **Decoding** (`Mtar`, `Gani`, `GaniCurves`, `FoxRig`, `MotionDecoder`): each clip's curves are evaluated through the
  rig's units for the character's own skeleton (IK needs its bone lengths), giving parent-relative rotations and
  positions in the game's space. Shared human clips are made for a common human (legs 0.87 m from hip to ankle), so
  for a character whose legs are more than 3 % longer or shorter the clip's waist position, root motion and hand and
  foot targets are scaled by its leg length over that (`MotionLibrary.SizeScale`): Survive's Shell 1.41, the armoured
  Skull 1.20, child soldiers 0.77. Played unscaled, the Shell stood with its hips at an ordinary man's height and its
  knees bent 105 degrees, and children walked with their feet in the air. Clips made for the one person who plays them
  (Volgin's, Eli's, Mantis', Skull Face's own sets and the Shell's crystal slam) are played as stored. Archives and clip curves are read once per mount and shared by every character on the
  rig (`MotionLibrary`); offline that is about 0.2 s once, then 2 to 20 ms a character.
- **Baking** (`AnimationBaker`, `CharacterPose`, `AnimationSpace`): the same axis change as the meshes, the root raised
  by the character's ground offset, and every bone a clip doesn't move kept at its rest. Loops are played in place.
  Draw bounds grow to cover every frame.
- **Spawning** (`CharacterPrefab`, `CharacterRagdollSwitch`): the standing model with its idle looping (no animation
  graph), a box collider on an upright rigid body, and on the first hit a ragdoll object that takes the renderer's pose.
  Colliders, hulls, eyes and fronts are sized from the body as it stands (`CharacterStance`, `CharacterStances`: the
  solid skin of the idle over its frames, worked out as the model loads), not the draw bounds, which hold every clip's
  reach and sit off the body (Aerial's were 18 x 35 m round a 10 x 11 m body).
- **Huge characters' collision** (`CharacterShapes`, `CharacterBoneColliders`, since 2026-12-20, not yet seen in s&box):
  anything taller than 8 m collides with up to 28 boxes on its bones instead of one box round it all, so you can walk
  between legs and through the gaps of a jointed body, and shots hit only the body. Each body vertex (the default
  outfit's solid skin) goes to its strongest bone; bones whose skin is small hand it to their parent until at most 20
  parts are left, and a part whose box is mostly empty is cut in two while boxes are left. Each part is boxed in its
  bone's space along the axes its points spread most (1st to 99th percentile, so stray vertices don't swell it), fitted
  in the idle's first frame. In game each box is a child object put on its bone every frame, with an animated body of
  its own; a hit on one reaches the character's ragdoll switch through its parents, and the character's own movers and
  attacks ignore its boxes. Offline (idle, first frame): Lord of Dust 27 boxes per segment filling 17% of the old box,
  Gluttony 24 (20%), Aerial 28 (6%), REX 28 (16%), RAY 28 (13%), Shagohod 28 (48%: its sled is one solid hull), the
  whale 28 (18%); 98-100% of each idle's skin is inside a box. Other clips bend the skin away from the boxes: their
  middle frames keep 89-99% inside, Aerial's (soft tentacles) 59-72%.

- **The player graph** (`player.ag` below every person's model, `Code/Resource/PlayerGraphLoader.cs`, `PlayerRoles` in
  `MotionCatalog`, since 2026-12-24, checked offline only, not yet seen in s&box): Snake's own moveset as an animation
  graph, for player addons to drive (the soldiers keep `soldier.ag`, which it doesn't change). The Phantom Pain and Ground
  Zeroes only (Survive has no such set); 124 clips in TPP, 76 in GZ, plus the held poses of each kind of
  weapon (ready arms, aim sheets, prone), decoded for the body it's under:
  - stances `stand`, `crouch` and `prone`, each standing still or moving; with `armed`, the ready idles and the ready
    walk, run and crawl in eight directions facing forward (on `move_x`, `move_y`: forward, left);
  - moving blends the gaits by `speed`, each placed at the pace its clip's feet keep, so moving him at any speed keeps
    the feet in step. Measured on Snake, inches a second: walk 49, run 190, dash 343, crouched walk 29 and run 129,
    crawl 55; ready walk 48 every way, ready run 172 ahead, 162 on the diagonals, 165 sideways, 129 back; crouched
    ready walk 29, run 143 ahead to 89 back; ready crawl 34 to 48. The player graph's log line gives each body's own;
  - a stance change while standing still plays the game's own move between the two (stand, crouch and prone each way,
    0.6 to 0.9 s), then the new stance; on the move it fades straight across;
  - `weapon` picks how he holds it (`PlayerHolds`; since 2026-12-25, checked offline only, not yet seen in s&box). Its
    options are the kinds the set has clips for: `rifle` (the default, also when unset), `handgun`, `smg`, `shotgun`,
    `machinegun`, `missile`, `throw` and `shield` in TPP; GZ has no machine gun or shield clips. Each weapon prefab's
    `MgsvEquipInfo.Hold` names its kind. Snipers, grenade launchers and the smg family sm02 are held as the rifle,
    thrown and placed support weapons as `throw`.
    - Why: the ready idles and moves (`snaprdy`) are an empty-handed guard, and the game lays each weapon's arms over
      them. Each kind has its hold, which is frame 0 of its receiver's free-aim clip (e.g. `snapar00_aw1_s_fre`,
      `snapmg01_s_fre`, `snapsd_s_gurd`). It also has a class: asr for the rifle, smg, shotgun and machine gun, ms for
      the missile, hg for the handgun. Each class has a lowered wall pose W and a standing aim sheet S.
    - Armed, standing or crouched, still or moving: his arms (both shoulders down) take the kind's lowered hold over
      the ready idles and moves. Each arm bone's local turn is W × S⁻¹ (S at its centre frame) × the hold. The left
      hand is then put back on the gun, where the hold has it relative to the right hand (two-bone reach, clamped).
      The throw and the shield use their hold's arms as they are.
    - On Snake the standing wrists land within 0.1 in of the spec's measurements for every kind. The left hand is never
      more than 0.2 in short when ready (`POSE=1 POSE_PLAYER=<stem>` prints each kind's wrists, gun direction and reach).
    - Prone, lying still: every kind but the handgun, throw and shield lies on the rifle class's prone sheet. The gun
      stays where the sheet has it, and both hands are put on it as the kind's hold has them. Ready is the sheet's level
      frame ahead. The handgun keeps its own sheet, the throw its prone set pose (`snapthr_c_set_st_0_p`), and the
      shield the bare ready idle;
  - `aim` with `aim_yaw` and `aim_pitch` (degrees, left and up positive): the kind's aim sheet. The asr kinds use
    the rifle class's sheets (`snapasr`). From the spine down, each frame is turned by its change from the standing
    centre, put in front of the kind's hold, then the left hand is put back (at most 2.4 in short, the machine gun's
    side columns). The missile and handgun use their own sheets as they are. The throw has one aiming pose
    (`snapthr_s_fre_idl`'s arms; prone `snapthr_c_fre_idl`), and the shield has none. The layer blends model-space
    rotations root to tip (`ModelSpaceRotationOnly`, since 2026-12-25), so the sheet's turn at the waist is kept and
    the aim holds over the moves below. Before, a local overlay from the spine dropped the waist's turn, so yaw 90
    pointed only about 34 degrees. Standing or crouched from the spine up, a 5 by 5 grid of held frames, yaw 90 to -90 by 45 and pitch 75, 37.5, 0, -37.5 and -75. Prone,
    over his whole body, once the move into prone is done and only while he lies still and `armed` (crawling, the
    ready crawl carries the gun): 9 columns all the way
    round, 180 to -180 (he rolls onto his side at 90 and onto his back at 180), pitch 75, 37.5, 0 and -30 in TPP (its
    `c_fre_pose_35`), 75 to 0 in GZ (its `c_fre_pose_25`: each game ships one of the two). Each frame is placed where it
    points the gun, measured from the right hand (`PlayerSheets`): the gun is held in that hand, so its barrel is one
    direction in the hand's frame, level and straight ahead at the standing sheet's centre. This finds the game's grids
    to the degree standing and crouched, within 14 degrees prone where his body rolls (`POSE_PLAYER`, every frame with
    `POSE_PLAYER_SHEETS=1`). Until 2026-12-24 the rifle's rows were placed at 63, 35, 0, -35 and -67 by the line from
    hand to hand, which slides along the gun;
  - `look`, `look_yaw`, `look_pitch`: the head turn, as on the soldiers;
  - `action` while `acting`: `dive` (1.8 s, travels 5.4 m), `dive_fall` (TPP), `jump`, `jump_air`, `fall` (loops),
    `land`, `land_run`, `dash_stop`, `roll_l` and `roll_r` (prone, loop), and in TPP the box's actions (`box_in` to `box_smoke_end`, under `item`
    below; `box_dive_slide` and `box_smoke` loop); one goes straight into the next one asked for;
    a one-shot plays once, then holds off until `acting` drops or `action` changes (drop `acting` for a frame to replay
    it). A graph made while he is crouched, prone or armed starts in that stance;
  - `seat` (built 2026-12-24, checked offline only, not yet seen in s&box): sitting in one of the game's vehicles, on
    Snake's own loop for that seat, over everything else (aim, head and actions still play over it): `sit_drive` and
    `sit_ride` (a 4WD's wheel and passenger seat), `sit_rear_l` and `sit_rear_r` (its sideways rear seats), `sit_truck`
    (a truck's wheel, the game's one held pose) and `sit_truck_ride` (beside it: the 4WD passenger's loop stands in, the
    game has none), `sit_gun` (the anti-aircraft gun, both games), `sit_heli` (the Blackfoot's cabin, every seat: there
    is no pilot's loop), `sit_walker` and `sit_horse`. With `seat_gait` the Walker Gear's pilot follows the walker
    (`idle`, `walk`, `run`, `roll_idle`, `roll`, `roll_fast`) and D-Horse's rider the horse (`idle`, `walk`, `trot`,
    `canter`, `gallop`). Each loop is moved so his origin is the chair, measured against the soldiers' on the same
    seats (his hips 8 to 11 in above it); the Walker Gear's moving loops are held at their average height, as its seat
    already bobs with its body. For addons, on the `MgsvVehicle` component: `PlayerSeat(chair)` gives the seat (null
    off the game's vehicles and where nobody is seen), `SeatGait(chair)` the gait, `RiderHidden(chair)` whether to hide
    him (tanks, APCs, the Krokodil, the Battle Gear). TPP only but for the gun: Ground Zeroes has no vehicles.
  - `item` (built 2026-12-24, checked offline only, not yet seen in s&box): `none`, `box` or `cigar`, over the stances
    as `seat` is (a seat over it; aim, head and actions still over both, so drop `aim` yourself). TPP only: Ground
    Zeroes' player archive has neither (no snapbox or snapcig clip in it), so there `item` offers only `none`. 30 clips,
    all decoded on Snake (`POSE_PLAYER`, which also prints each one's waist and head height and the cigar's frames).
    - `box` (snapbox, `player2_cbox` and `player2_resident`): its own stances by `stance`, still and moving on `speed`:
      standing (`s_idl`, `s_wk_lp`, `s_rn_lp`), crouched (`q_idl`, sitting lower than his own crouch, the waist 7 in up;
      `q_wk_lp`, `q_rn_lp`) and prone (`c_idl`, `c_lp`: prone, measured: the waist 7 in up and the head 13, as his own
      prone idle). The paces are his own gaits': walk 49 and run 190, crouched 29 and 129, crawl 55 in/s. Standing
      still, a stance change plays the game's move (`s_2q`, `q_2s`, `q_2c`, `2c_q`, 0.5 to 0.67 s; stand to prone has
      none and fades across). `armed` doesn't change it. Its moves are actions: `box_in` (`q_st`, 0.55 s, from his
      crouch into the box's) and `box_out` (`q_ed`, 0.67 s, back to his crouch); `box_dive` (`s_div_st`, 0.67 s,
      standing to flat, 177 in), `box_dive_slide` (`s_div_lp`, a 1.33 s loop, flat, in place, played while asked for: the game slides him) and
      `box_dive_land` (`s_div_ed`, 1.08 s, back up standing, 39 in); `box_crouch_dive` (`q_div`, 1.92 s, ends prone,
      222 in) and `box_prone_dive` (`c_div`, 2 s, 93 in); `box_pop_out` and `box_crouch_pop_out` (`s_fre_st`,
      `q_fre_st`, 0.33 and 0.43 s, up out of it standing); `box_smoke_start`, `box_smoke` (a loop) and `box_smoke_end`
      (`q_smk_*`, 1.17, 3 and 1 s, crouched in it).
    - `cigar` (snapcig, `player2_resident` and `player2_timecigarette`), standing or crouched: set to `cigar`, the
      lighting (`s_st`, `q_st`, 2.5 s), then the loop (`s_idl`, `q_idl`, 10.08 s); back to `none` standing still, the
      move putting it away (`s_ed`, `q_ed`, 5.08 s), then the stances (moving off cuts it short). Prone it plays nothing
      of its own. A graph made while he smokes starts on the loop. The clips run at 60 frames a second; the right wrist
      (`SKL_023_RHAND`) is at the mouth (within 10 in of the head) in frames 0-68, 293-381 and 560-604 of the standing
      loop (0-68, 293-380, 560-604 crouched), from frame 122 (crouched 127) to the end of the lighting, and in the end
      only crouched, its first 5 frames.
  Every clip plays in place: the addon moves him. For the moves that travel, the graph's log line gives where the
  game's root goes over each, ten samples of seconds and inches ahead/left from the start (`POSE_PLAYER` prints the
  same). On Snake: the dive 64 in by 0.2 s, 155 by 0.6, 200 by 1.0, 211 from 1.2 s to its end at 1.78 s (Ground
  Zeroes' dive is shorter: 200 in over 1.02 s); dash_stop 37 in by 0.18 s, 80 by 0.54, 96 by 0.9, 101 at its end at
  1.62 s; the prone rolls 47 in left or 53 in right per 0.6 s loop, evenly; land 37 in, land_run 66 in. Not yet: firing and reloading on the body (the first-person arms play
  each gun family's own), cover, CQC, climbing, the carry.
- **The person without a head** (`headless.vmdl` below every person's model wherever `player.ag` is, with its own
  `headless.vmdl/ragdoll.vmdl`; `CharacterHead`, since 2026-12-24, checked offline only, not yet seen in s&box): for
  player addons that put the player's own head on an MGSV body. The same bones, clips, body groups and choices, material
  groups, ragdoll and hitboxes as the model it's under, so `player.ag` plays on it and a renderer's body groups and
  material group carry over; only the head's triangles are cut. Gone, in every body group choice: the face, eyes, teeth,
  hair, beard, glasses, eyepatch, horn and every cap, helmet, balaclava, beret, hood, goggles and headset. Everything
  from the collar down stays, scarves included. A triangle goes when two of its corners are skinned more than half to the
  head bone or a bone below it (bodies whose head is part of the body's mesh are cut the same way), as do loose bits
  left above the neck; the seam is just under the jaw, a few inches lower on some. Its hitboxes never have a helmet. All
  351 people in The Phantom Pain and 19 in Ground Zeroes have one (`CATALOG_HEADLESS=1`); Survive has no player set. A
  child model rather than a "head" body group: a mesh sits in one group's choice, so the soldiers' headgear, goggles and
  gas masks couldn't also obey a head group. Rough by eye: XOF's hose ends in mid-air; some high collars rise past the jaw
  (rai0, sna6, wmu0, wmu3), and the plh0 prisoners keep what they wear beside the head.

Known limits: turning clips have a bad first frame (none is baked); helper bones (`.frdv`) aren't driven, so shoulders
and elbows pinch a little; soldiers' hands grip a rifle that isn't there; prisoners and hostages get the standing
unarmed set, not the game's restrained poses; the horse walk and the player's walk and run may be half cycles (watch for
a pop at the loop).

### Soldier behaviour

Soldiers behave like MGSV guards (stage 3b, built 2026-12-19, not yet seen in s&box). Every armed soldier (213 TPP and 6 GZ
characters, the ones with the rifle idle) spawns from the NPCs page as an MGSV soldier: he sees by the game's own
four sight cones (read from TPP's `Soldier2ParameterTables.lua`), fills a notice meter, hears footsteps, gunshots and
things landing by the game's hearing ranges (a shot 160 m; a suppressed one 15 m, our pick), and checks out what he noticed. Plan and sources: `docs/STAGE3B_RESEARCH.md`.

How easy a player is to see and hear (`FoxPerception`, shared by soldiers, UAVs, animals and Survive's wanderers):
standing 1, crouched 0.55, then keeping still x0.75 and running x1.25; crouch-walking makes the quietest footsteps.
An addon can put an `MgsvStealthProfile` component on its player (built 2026-12-24, not yet used in s&box) to say more:
its `Stance` adds lying prone (0.3, crawling as quiet as crouch-walking), and its `VisibilityScale` (0 to 2) stands for
camouflage, cover or light. Both are synced from the player's owner. Without one, nothing changes. Its `Boxed` (and
`Box`, which one) and `Cloaked` hide him from every NPC's eyes, soldiers, the UAV, wanderers, animals and searchlights
alike (since 2026-12-24, checked offline only): in stealth camo he isn't seen beyond 2 m (the game's contact range),
though his footsteps are heard, and whoever had spotted him loses him after the usual time unseen. In a box, still and
further than 5 m, he's taken for an object; moving in view, or closer, he's seen but hard to make out (0.2, still
0.15), so a soldier gets his "?" and comes to look, and within 2 m finds him. Whoever already had him spotted (saw him
get in) isn't fooled.

Soldiers animate through a graph built at run time (`soldier.ag` below the model, `Code/Resource/SoldierGraphLoader.cs`,
a spike built 2026-12-19): standing, walking and running blend by speed, stances cross-fade (0.3 s) and the notice start
blends in and out. Console: `mgsv_ai_debug 1` (state, notice meter, sight cone), `mgsv_ai_night 0|1`,
`mgsv_ai_weather clear|fog|rain|sandstorm`, `mgsv_ai_animgraph 0|1` (graph or clips by name).

Alert phases (stage 3c, step 1): each soldier holds the game's phase, sneak, caution, evasion or alert. Spotting you
sends him to alert and radios it, with where you are, to every soldier of his side within range; they run there and
hunt. He fires at whoever he can see (bursts of placeholder hitscan rounds with a tracer, until Stage 5 brings the
game's weapons), never through a friend or a wall, and runs closer when you are out of range. Out of sight for 90 s
the alert becomes evasion (searching points around where you were last known, rifle ready, for 60 s), then caution
(back to their posts, rifle ready, quicker to notice, for 120 s), then sneak. Diamond Dogs (Mother Base staff) are on
the player's side. Console: `mgsv_ai_shoot 0|1`, `mgsv_ai_damage` (per hit, default 5), `mgsv_ai_radio` (metres,
default 120), `mgsv_ai_phase_scale` (multiplies the phase timers; 0.1 runs the whole cycle in about half a minute).

Squads (stage 3c, built 2026-12-20, not yet seen in s&box): soldiers on evasion or alert form squads of up to four of
their side within 40 m (`Code/Npc/Squad*.cs`, `SoldierSquad.cs`); the leader is the one flagged `SquadLeader`, else the
one furthest back. In a fight, whoever sees you fires from cover in the game's rhythm (down about 4 s, up 2 s: GZ's
threat rise/down times), over low cover or stepping out round high cover; cover is found on the navigation mesh by
tracing from your eye. At most two soldiers fire at one target at a time, nobody fires with a friend in the line, and
each reloads after 30 rounds. One who sees you keeps you pinned; the rest, after `mgsv_ai_bound_after` seconds (6) in
cover, take turns bounding to cover nearer you (one runs while his partner covers) until `mgsv_ai_bound_stop` metres
(10) off, a lone soldier too; after losing sight one keeps suppressing where you were for a few seconds. Out of sight
they turn and aim at where you were last seen, never where you are behind cover (`mgsv_ai_debug 1` draws each spotting
soldier's sight line: green while he sees you, red to where he last did). They only crouch behind real cover: cover is
searched up to 20 m away, and one caught with none fights standing, sidestepping out of the line of fire now and then,
and looks for cover again every `mgsv_ai_open_rethink` seconds (4) or at once when hit; hit behind cover that should
hide him, he moves. They don't bunch: when several go to check
one spot, the nearest walks up to it while the others stop `mgsv_ai_watch_distance` metres (8) short and cover him,
and on checks, hunts and searches each takes his own point at least `mgsv_ai_spread` metres (4) from where the others
are and are heading, on his own side where he can. If you stay in one place for 20 s, one goes round
your side (the game's behind-around: 20 m out, 90° off). Now and then one throws a grenade (the game's odds and waits;
the game's hand grenade model, bouncing on its own hull, and its blast). While searching quietly (evasion) they move in pairs, the follower covering his sector,
and the leader uses the game's hand signals: sending a pair with a point, calling one back, a raised fist when someone
hears something, then pointing his pair at it and the other round its side. Soldiers call out (contact, moving, cover
me, reloading, grenade, man down, orders ...) through `SoldierVoice`. TPP soldiers have the full set of signals; GZ
soldiers only point forward and hold. Console: `mgsv_ai_squads 0|1`, `mgsv_ai_debug_squad 1` (squad, leader, role,
fire turn, magazine, cover, last callout, signal), `mgsv_ai_fire_tokens`, `mgsv_ai_grenades 0|1`, `mgsv_ai_gestures
0|1`, and the cover, flank and grenade tunables (`mgsv_ai_cover_*`, `mgsv_ai_flank_*`, `mgsv_ai_grenade_*`).

Aiming and moving (stage 3c, built 2026-12-20, not yet seen in s&box): in a fight the soldier points his rifle at you
with the game's standing aim sheet (`enetasr_s_rdy_idl_w_aim_all`; GZ `enemasr_...`), eight held poses blended on a
2D space over where you are, each placed at the angle its hands point (measured against the ready idle), played from
the spine up in model space so the rifle holds its line whatever the legs do. Walking in a fight he keeps facing you
and his legs blend the eight ready walks (`rdywlk_f000`, `l045`, `l090_b`, `l135`, `b180`, `r135_f`, `r090_f`,
`r045`) on his own velocity, so he strafes and back-pedals; running, he turns his way. His head turns toward what he
watches (you, the spot he checks, the noise that startled him) through the graph's look-at chain on head and neck,
clamped and smoothed. Console: `mgsv_ai_aim 0|1`, `mgsv_ai_strafe 0|1`, `mgsv_ai_headlook 0|1`.

Crouching and idling (built 2026-12-20, not yet seen in s&box): TPP soldiers crouch-walk (`enetasr_q_rdy_wlk_lp`)
into cover within 5 m and back down from a peek; further, or in GZ (which has no crouched walk), they stand to move.
Pace of the clips (changed 2026-12-23, not yet seen in s&box): clips seemed to play fast at their start and end and at
the right speed between. Standing and walking no longer share a speed blend (it plays its clips in step, so the 10.8 s
idle was rushed at the 1.3 s walk's pace while a soldier sped up or stopped): they are two states with a 0.3 s fade.
One-shots fade in and out over 0.2 to 0.45 s, longer the further their first and last frames are from standing (hits
stay sudden), eased instead of linear. A routine's or knock-down's part is held till the next one takes over, where it
used to start back to standing first. `POSE=1 POSE_CLIP=none POSE_PACE=<character>` lists each clip's length, pace and
distance from the standing loops.

Patrols (built 2026-12-21, not yet seen in s&box): a soldier's Duty (inspector, Patrol group) is Sentry (stands his
post, as before), Patrol, or Auto, which patrols at `mgsv_ai_patrol_chance` (0.6). A patroller walks his
PatrolRoute's points in order, round and round, or with none wanders between random reachable points within
`mgsv_ai_patrol_radius` metres (20) of where he was put, stopping about `mgsv_ai_patrol_pause` seconds (6) at each;
on caution he walks at the ready. The game's own routes live in its maps, which s&box maps don't have.

At his post a relaxed soldier now and then plays one of the game's idle routines (`pat_idl_act_*`: smoking, shading
his eyes, stretching, rubbing his neck, wiping his brow, a yawn, checking his rifle or his watch, getting his breath
back); any alarm breaks it off. TPP only (GZ's soldiers have none). The names are read off the poses. The game has
no soldier cigarette, so the smoker holds Snake's Phantom Cigar (`/Assets/tpp/item/cig`) between his left fingers
once he has lit it, until he drops it; nothing is in his mouth while he lights up. Console: `mgsv_ai_crouch_move` (metres), `mgsv_ai_routines 0|1`, `mgsv_ai_routine_gap` (seconds).

Gear (built 2026-12-21, not yet seen in s&box; `MgsvSoldier.Gear.cs`, `SoldierGear.Roll`): most soldier models are
built bare-headed, since the game puts helmets, goggles, gas masks and armour on per soldier from its mission settings,
so each soldier spawns in random gear instead: a helmet (`mgsv_ai_gear_helmet`, 0.45) or else a cap
(`mgsv_ai_gear_cap`, 0.25), night-vision goggles (`mgsv_ai_gear_nvg`, 0.1), a gas mask (`mgsv_ai_gear_gasmask`, 0.1),
body armour (`mgsv_ai_gear_armour`, 0.2), any of his chest rigs and clothes looks. Gear a model is built in stays on
(XOF's helmets), and body groups already set (a saved scene) are kept. The host rolls it and every machine shows the
host's body groups, inspector changes included. `mgsv_ai_random_gear 0` spawns them as built.

Following (built 2026-12-23, not yet seen in s&box; `MgsvSoldier.Follow.cs`): Mother Base's soldiers have a "Follow"
prompt on the use key, like s&box's own friendly NPCs, and "Stop Following" once they come along; told to stop, one
stays where he is. This is ours, not the game's. Following, he

- keeps two to four metres from you at your pace, crouches when you do, makes room when you walk into him and, standing,
  watches a side you aren't looking at;
- fights whom he can reach from where he is, drops it when you get 20 m away, and calms down 10 s after he last saw
  anyone: he joins no squad, radios nothing and searches nowhere. He also knows of any soldier who has seen you or him,
  whichever way he looks. While you crouch he holds his fire at soldiers who aren't alerted, unless he's shot at;
- takes a free seat in whatever you sit in, from up to 40 m away while it's slow: at the guns first if they're free, never
  the driver's. Seats are s&box's own chairs, so other addons' vehicles count too. He gets out a second after you, once
  it's slow and there's ground beside it. Look at him in his seat for his prompt; told to stop, he stays as crew;
- at a vehicle's guns fires while you drive. Use the guns yourself and they're yours till 3 s after your last shot;
- in an open passenger seat (jeeps, truck beds, the Blackfoot's cabin) gets up on it and fires his own rifle.

Whether they follow anyone or not, Mother Base's soldiers man free gun emplacements in a fight, and the guns of parked,
empty vehicles. Friendly and enemy soldiers now also spot each other (up to 150 m; before, they only looked for
players), and friendly ones shoot Wanderers and animals that attack. They hold fire with a player in the line.

Being hit (stage 3d, built 2026-12-20, not yet seen in s&box; `MgsvSoldier.Damage.cs`, `SoldierHitboxes.cs`): the
game's soldier numbers from `Soldier2ParameterTables.lua` (life 2600, stamina 3000, helmet 500, out cold 50 s), with
the sandbox's damage scaled to the game's per-hit values (`mgsv_ai_damage_taken`, default 30: a rifle kills in about
five body hits). Each soldier model carries hitboxes on its ragdoll's capsules, tagged head, body, arm or leg: the
head kills (`mgsv_ai_headshot`), arms and legs take about half. Helmets are a metal hitbox over the crown, body armour
makes the chest metal, and the armoured soldiers (sva0, pfa0) are metal all over, one hitbox set per helmet and armour
combination so taking them off in the inspector makes those parts flesh again. Rounds lighter than
`mgsv_ai_armour_pierce` (default 60: of the sandbox's guns only the sniper) spark off metal and do nothing; plate
softens what gets through. As in the game the helmet takes the first round to the head and flies off (its own meshes
as a physics prop, `<soldier>.vmdl/helmet.vmdl`); a round under the same threshold leaves him alive, a heavier one
kills. Explosions hurt
as usual. Melee takes stamina instead (`mgsv_ai_melee_stamina`): with none he is knocked out for `mgsv_ai_faint_time`
seconds, then gets up groggy and wary. A hit turns him on whoever fired, with a grunt (the game's damage voices), and
plays the game's flinch for where he was hit, crouched or standing, front or back; a hit for over half his life, or
a blast, throws him off his feet (the game's blow clips, each ending on the first frame of its slow get-up). Death
leaves his ragdoll from the pose he was in. The soldiers' own rounds use the same hitboxes.

The UAV (stage 3e, built 2026-12-20, not yet seen in s&box; `Code/Npc/MgsvUav*.cs`, `Code/Formats/UavModel.cs`,
research in `docs/STAGE3E_UAV_RESEARCH.md`): TPP's enemy drone is an entry under Machines on the NPCs page. Its model
(`characters/machines/uav0_main0_def`, which replaces the static prop on the Props page) is skinned to its 15 bones and
loops the game's idle (`Uav_layers.mtar`: rotor, hover bob; the side legs' fixed turns are folded into the mesh, since
the model has them pointing forward). One weapon shows at a time through a "weapon" body group (machine gun, grenade
launcher, unarmed), with the four other paint jobs as material groups and metal hitboxes from the game's `.tgt` boxes.
It hovers 8 m up on the engine's flying layer, patrolling points round where it was put while its camera sweeps the
ground; someone in the camera's cone fills a notice meter (faster close up), and once spotted it calls every MGSV
soldier of its side in radio range to alert at where they are, keeps them in its camera and follows at a distance.
The head turns and the camera and gun pitch in code, over the idle. Variants: the machine gun fires bursts of
placeholder hitscan rounds from its muzzle point; the launcher fires smoke shells (the cloud blocks every Fox Engine
NPC's sight through it) or sleep-gas shells (soldiers inside lose stamina and are knocked out; on a player it is only
something to see). Battery drain is a level shown on the debug overlay and does nothing: s&box players have no
batteries. The camera counts triple; shot down, it spins down and explodes where it lands, leaving its wreck. Its
health, sight, speed and rate of fire aren't in the game's data (C++), so they are our tuning. Console:
`mgsv_uav_variant lethal|smoke|sleep|unarmed`, `mgsv_uav_emp 0-3`, `mgsv_uav_height`, `mgsv_uav_radius`,
`mgsv_uav_sight`, `mgsv_uav_health`, `mgsv_uav_weakpoint`, `mgsv_uav_shoot 0|1` and the rest of `mgsv_uav_*`;
`mgsv_ai_debug 1` shows its state, meter and camera cone.

Effects (built 2026-12-20, not yet seen in s&box; `Code/Effects/MgsvEffects.cs`): the soldiers and the UAV play the
game's own `.vfx` effects through the effects runtime the Survive mount brought (`FoxEffect`), from the TPP mount
(GZ soldiers too, when TPP is mounted), named by the game's `.parts` files. A soldier's round flashes with the rifles'
muzzle flash (`fx_tpp_mzf00_s0`) where it leaves him (he has no rifle model yet), and his grenade goes off with the hand
grenade's blast (`fx_tpp_wepgreexp01_s2LG`, the tr01 grenade's). The UAV flashes from its gun or launcher muzzle, its
camera lamp and light glow and follow the camera, smoke shells pop with the smoke grenade's effect, it trails smoke as it
falls, and it blows up with its own burst and the ground explosion its `.parts` names (the explosion's "Mch" variation
isn't supported yet: the base effect plays). Rounds from either that hit metal ricochet with the game's iron ricochet.
The host broadcasts each moment and every machine plays it locally. The sounds those effects name play from the game's
own banks where the effect starts (the grenade and ground explosion's blast, the smoke pop, the falling UAV's damage
smoke); the muzzle flashes, the ricochet and the camera lamp name none, so they stay silent (the game's gunshots come
from its weapon code, not the effects). Console: `mgsv_effects 0|1`, `mgsv_effects_volume 0-1`.

Animation sounds (built 2026-12-20, not yet heard in s&box; `Code/Npc/MgsvSoldier.Sounds.cs`): soldiers play the sound
events stored in the game's own clips, from TPP's banks: footsteps (heel and toe) and the suit's rattle on every walk,
run, turn and crouched walk, and the one-shots' foley (reloads, radio, hand signals, routines, hit reactions, a
knockdown's body fall). The events ride inside the clips of his animation graph, so the graph fires them as it plays
them (`SoldierSoundCue`); playing clips by name instead, the renderer's playhead is followed. Footsteps take his gait
(walk, crouched walk, run) and the ground under him (the s&box surface mapped to the game's soil, rock, grass, gravel,
wood, iron, tin, cloth). Each machine plays what its own renderer samples; within 40 m of the listener, 24 sounds at
most. The UAV's clip carries no sound events. Console: `mgsv_soldier_sounds 0|1`, `mgsv_soldier_sounds_volume 0-1`,
`mgsv_soldier_sounds_debug 1`.

Known: the rates at which each cone fills the meter, and which movement makes which noise, are our tuning (the game
keeps them in C++).

### Animals

Built 2026-12-21, not yet seen in s&box. The Phantom Pain's animals on the NPCs page are `MgsvAnimal` NPCs
(`CharacterPrefab`), acting by their motion set's `AnimalProfile` (`AnimalProfiles`):

| Kind | Who (set) | What it does |
| --- | --- | --- |
| Grazer | goats and sheep (`tpp_goat`), zebras, donkeys, okapi, wild horses (`tpp_zebra`), horses (`tpp_horse`) | Rests, fidgets, grazes (start, loop, end), wanders about where it was put. Watches whoever it half-notices; bolts from gunfire, from players and soldiers who come close or are watched too long, and from a hit (startled first: a goat's dash start, a horse rearing). |
| Critter | rats (`tpp_rat`; Ground Zeroes' `gz_rat`) | Scurries a few metres and bolts from anything close. |
| Predator | wolves, jackals, African wild dogs (`tpp_dog`), the bear (`tpp_bear`) | Roams and sniffs about; notices a player (sight grows a notice meter; close by it knows at once), threatens (a wolf's crouch and snarl, the bear rearing up), chases and attacks. A wolf lunges 4.3 m (its clip's root motion) and, if it lands, holds on and mauls; the bear swipes (two clips) or charges in from a run. After an attack it backs off and goes in again; a gunshot draws it to look; a hit turns it on whoever did it; a dog badly hurt runs. |
| Bird | ravens and small birds (`tpp_raven`, `gz_raven`), eagles and vultures (`tpp_eagle`), storks (`tpp_stork`) | Perches and fidgets (Ground Zeroes' raven also hops). Someone close, a shot or a hit puts it up: it climbs away along its take-off clip as far and as high as the clip's root goes (a raven 10 m, a stork 13 m on and 2 m up), circles its zone banking into the turn, and once nothing has scared it for a while glides back and lands where it was put, its landing clip carrying it the last stretch. No navigation mesh: it flies by hand. |
| Companion | D-Dog (`tpp_ddog`), the puppy (`tpp_puppy`) | Follows the nearest player (walking, running when far behind), sniffs and fidgets when it stops, barks at enemy soldiers in sight within 25 m; D-Dog goes for a soldier that hurts it. Friendly to the player, an enemy of the soldiers. |

Clips: each set's own from its archive (`MotionCatalog`, `AnimalRoles`): idle, walk, run, fidgets, grazing (sniffing,
for dogs), startle, threat, bark, attacks, maul, hit, and the birds' flight, fast flight, hover, take-off and landing.
Walk and run play at the rate that keeps the feet on the ground (the clip's own ground speed from its stored root
travel, `AnimalPaces`); one-shots are timed by their length. Rats' and birds' archives ship no `.frig`: a rig is made from
each clip (`SkeletonRig`): its units are named by the bone they drive, rotations parent-relative; the birds' right wing
units, stored under other names, pair with the bones that mirror the left wing's, and the vulture's and stork's clips
that store only the left half of the body get the right half mirrored from it. Death goes straight to the ragdoll.

Sounds, as `SoundTppAnimal.lua` sets them up: a clip's foot events post `sfx_m_Anml_Foot_Grd_L/R` (hind),
`sfx_m_Anml_Arm_Grd_L/R` (fore) and `sfx_m_Anml_Rtl_Suit` (rattle) through `anml_type_switch` (the class: dog for
the dogs and D-Dog, ber the bear, bor goats, loc zebras and donkeys, ppy the puppy, hrs_vol horses),
`anml_foot_switch` (the ground's symbol and the gait: `SOILA_Tr`, `GRASA_Gp` ...) and `anml_suit_switch` (the gait);
the clips' own sound events (cries, growls, bites, snorts) post as they are. Rats and birds have no foot events. Hits
show the game's blood (`fx_tpp_splbld01_s1LG`) or, on birds, feathers (`fx_tpp_splbrdwng01_s1`, TppCritterBird's
`vfxFiles`).

Numbers, by where they come from:

| Number | Value | Source |
| --- | --- | --- |
| How far it roams from where it was put | goats 25 m, zebras 30 m, horses 30 m, jackals and wolves 45 m, bear 40 m, rats 5 m | Game: the median `radius` of its type's `TppAnimalLocatorParameter` over every animal `.fox2` (TppGoat 25, TppNubian 35, TppZebra 30, TppJackal 45, TppWolf 50, TppBear 40); rats' locators have none (ours) |
| Bird zone | 50 m across, 10 m up; we circle a quarter to a half of that out, at 80-130 % of the height | Game: the bird locators' `radius` (median 50) and `height` (median 10) |
| Gait speeds | e.g. goat walk 0.8, run 6.0 m/s; wolf 2.1 / 8.7; bear 1.1 / 7.6; horse gallop 14.5; zebra 10.5; rat 0.44 / 2.4 | Game: each clip's stored root travel; ours where a clip doesn't travel (the horse's walk 1.2 m/s, the birds' flight: raven 9, eagle and stork 11 m/s) |
| Take-off, landing, lunge and charge distances | raven take-off 9.6 m on, 0.8 m up; vulture 14.6 m; stork 12.7 m on, 2.1 m up; landings 0.3-17 m; jackal lunge 4.3 m, bear charge 3 m | Game: the clips' root travel |
| Sound class, grounds and gaits | as above | Game: `SoundTppAnimal.lua` |
| Life | rat and raven 100, eagle and stork 300, puppy 600, goat 900, wolf 1200, zebra 1500, horse 1800, D-Dog 2600, bear 6000 (sandbox damage times `mgsv_ai_damage_taken`, as the soldiers' 2600) | Ours |
| Sight, alarm distance, gunshot reach | e.g. goat 18 / 8 / 80 m, wolf 30 / 10 / 60 m, bear 25 / 12 / 50 m, raven 25 / 7 / 90 m | Ours (the game's are in its C++) |
| Attacks | wolf lunge 12 and 4 a bite while mauling (2 s); bear swipes 30, charge 40 (throws you back); D-Dog 10 and 6 | Ours (damage scaled by `mgsv_ai_attack_damage`) |

Debug: `mgsv_ai_debug 1` shows each animal's state, routine step, attack, notice meter and health. Probe:
`ANIMALS=1` (GAME=tpp) decodes every animal set's clips for one character of it (paces, root travel, sound events),
resolves its foot and rattle events through its class on every ground and gait and its clips' own events in the
game's banks, and checks the hit effects; `ANIMALS_FOX2=1` counts the game's own animal placements.

Known: Ground Zeroes' rat and raven act too, but their sounds aren't checked (the probe is The Phantom Pain's). Birds
always land back on the ground where they were put (the game's perch points sit on its own map's ledges). Animals
don't fight each other, and soldiers don't shoot them (except D-Dog, which they treat as the player's, and Mother
Base's soldiers, who shoot those that attack). The bear and
wolves go only for players.

### Weapons

Stages 5a, 5b and 5c (built 2026-12-21; the 5a models and the soldiers' guns seen in s&box, the player guns not yet;
research and plan in `docs/STAGE5_WEAPONS_RESEARCH.md`).

- **Which:** The Phantom Pain's are read from its tables (`WeaponCatalog`): 411 in all, and the items (see "Items").
  - Every ready-assembled gun of the equip table, one per model (85: soldiers', buddies' and pickup guns, missiles,
    the shield).
  - Every support weapon of the equip table (85, in the Throwing and Placed groups): the hand, smoke, sleep, stun and
    flare grenades, the petrol bomb, the magazine, the bait bottle, the mines, C-4, the decoys, the cage, the
    generators, each of their grades an entry of its own (see "Support weapons"). Titled by the R&D menu's names.
  - Every R&D weapon built from customisation parts, one per distinct look (241): grades and ammunition that only
    change the stats share one.
  - Ground Zeroes' 10 ready-assembled guns, found by path.
  - Survive's own player weapons are registered by the Survive mount (stage S5; see "Metal Gear Survive", "Player weapons").
- **Where:** on the Props page under `weapons/<group>/` (assault rifles, handguns, submachine guns, shotguns, sniper
  rifles, machine guns, grenade launchers, missiles).
- **Names:** the game's own names (`tpp_weapon.eng.lng2`). A name the game gives several looks gets the R&D grade
  ("SVG-76 grade 3") or the model ("SVG-76 (ar01_main1_aw0)"). Guns the game never names are named from their equip
  id. GZ's are named by file. These titles name the resources and never change, so saved spawns keep working.
- **Names shown and icons** (`WeaponCatalog.NameAndIcon`): a player weapon is shown by the name the game shows
  (hotbar, pickup line, kill feed, the inspector, and the spawn menu tile once built). Its icon is the game's R&D menu
  drawing (`EquipIcon/...ui_wp_*.ftex`, 256x128), read from the game files when first drawn (`MgsvWeaponIcon`).
  - A weapon with an R&D row takes that row's name and icon. R&D grades that share a name keep their grade
    ("M2000-D grade 3"). Ready-made guns drop the model ("AM D114"), so a few enemy variants share a name; their
    icons differ.
  - A weapon without its own row (enemy and FOB variants, the placed petrol bomb) takes the name and icon of the R&D
    row firing the same gun, else built on the same receiver (its faction first), else whose equip id begins its own.
    Quiet's rifles are named among the items (`tpp_item`).
  - Counts: 406 of 411 named; 410 with an icon. Without a name: the four Pr_*_010 guns and the walker gatling, which
    also has no icon.
  - Ground Zeroes: the GZ names ("S1000 SHOTGUN", `gz_weapon.lng`, a string-keyed lang file) and icons, matched to each
    .parts by `CollectibleIdTable.lua`. 9 of 10 are named and 8 have their own icon. The rest take their Phantom
    Pain stand-in's.
  - A launcher's rounds credit the launcher, so its icon shows on a blast kill too.
- **Equip menu facts** (`MgsvEquipInfo`, `EquipRules`; since 2026-12-24, checked offline only, not yet seen in s&box):
  every gun, support weapon, shield and item prefab carries what the game's equip menu shows of it, for player addons
  drawing that menu: its slot (handguns and SMGs SECONDARY; assault rifles, shotguns and grenade launchers PRIMARY (HIP);
  sniper rifles, machine guns, missiles and shields PRIMARY (BACK); thrown and placed weapons SUPPORT; items the item
  arm), equip id, R&D grade, name without its grade, damage tag (DMG, STN or ZZZ from its attack row, a sleep or stun
  round's own for a launcher firing one), suppressor (how many shots it lasts; -1 built in) and the lang ids of its name
  and description (`MgsvLang.Text`). The Phantom Pain: 411 weapons, 143 hip, 96 back, 87 secondary, 85 support (each
  grade its own); 306 DMG, 40 STN, 31 ZZZ; 406 with a name and description. A Ground Zeroes gun takes its tag and suppressor from its
  stand-in and has grade 0; without The Phantom Pain mounted it's a prop and has none. Probe `WEAPONS_EQUIP=1`.
- **Assembly** (`WeaponAssembly`): each part's `.parts` names its model and connection points. The receiver sits at the
  origin (the grip, where the right hand holds it). Each other part hangs by its origin on a point of a part before
  it:
  - barrel on CNP_BARREL, magazine on CNP_AMMO, stock on CNP_STOCK;
  - muzzle device and suppressor on CNP_MUZZLE_OPTION;
  - sights on CNP_SIGHT_RECEIVER and CNP_SIGHT_BARREL;
  - launchers on CNP_UNDER_BARREL, grips on CNP_SYSTEM_GRIP, lights on CNP_SYSTEM_LIGHT, lasers on CNP_SYSTEM_LASER.

  The receiver's hidden rails ("MESH_RAIL_SHORT_IV", "MESH_RAIL_LONG_IV", "MESH_RAIL_IV", "MESH_RAIL_OPTION_IV") are
  shown under the sights, lights and grips mounted on them. Parts with nowhere to hang (a revolver's shells, a
  launcher's drum) are left out. Each part wears its default finish. Checked in offline renders: the customised
  SVG-76 matches its ready-assembled model; a few launchers' and a revolver's scopes sit slightly high.
- **Points:** one per connection point, in model space, named without "CNP_" and in lower case, kept by the mount
  (`WeaponLoader.InfoOf`) rather than as model attachments (s&box makes each attachment a bone, and a prop with bones
  spawns as a ragdoll, which left the guns without collision):
  - `muzzle`: where shots leave (the last muzzle flash point, a suppressor's over the barrel's);
  - `muzzle_flash`, `eject`, `left_hand`, `flash_point`, `beam_point`, `rear_sight`, `front_sight`, `gun_stock`;
  - `grip`: the origin.

  The effects the game hangs on them (muzzle flash, ejection smoke, flashlight beam) are listed per weapon for the next
  steps (`WeaponLoader.InfoOf`).
- **Paint** (R&D weapons): 12 of the game's 120 paint colours, spread over its list, as material groups. The
  camouflage patterns take the game's names ("olive drab", "woodland", "desert ambush", ...): a pattern's code (c10 in
  `wfv_camo_c10.fv2`) is the one the R&D menu's suit of that pattern shows in its icon (`ui_st_sna0_c10`), whose name
  (`tpp_item.eng.lng2`) it takes; codes no suit wears stay "camo c80". The solid colours keep their files' names
  ("scol c05", "scol c15"). Each lays the pattern on the parts' camo-ready finish. "default" is the factory finish.
- **Collision:** one hull of the solid surface, as props, with the weight from its volume. Each hull is tried on a throwaway model first
  (`SafeHulls`): s&box's hull builder silently drops some (the Burkov's came out with only its trace mesh and fell
  through the floor); a dropped one is replaced by the points welded to a 1/8 in grid, then the extremes in 26
  directions, then the box round it, and the log says which.
- **Soldiers' guns** (stage 5b, built 2026-12-21; the gun lying right in his hand through his animations seen in
  s&box, the flash, gunshot and drop not yet confirmed; `SoldierArms`, `MgsvSoldier.Gun.cs`): each
  MGSV soldier carries the ready-assembled gun the game gives his side and role (TppEnemy.lua's normal tier): Soviets
  Eastern guns, the PF Western ones, the Skulls and Diamond Dogs their own; "_mcg" bodies a machine gun, "_snp" a
  sniper rifle, every other body the side's rifle. It sits at CNP_RIGHT_HAND on his hand bone (0.08 m along
  `SKL_023_RHAND`, as every soldier body's .fcnp has it), turned so the barrel runs along the fingers and the top
  faces the back of the hand (measured from the rifle ready pose: the point itself has no turn), and follows his
  animation. The sandbox inspector's "Gun"
  dropdown (`GunChoice`: Auto for his side and role, None, or one of 21 named guns) sets it; underneath it is his
  `Gun` property, an equip id (synced; "none" leaves him unarmed); every machine builds the gun itself as a
  local object. Rounds leave from its `muzzle` point with its own MuzzleFlash effect, and its gunshot: the enemy's fire
  event of its sound root (`sfx_w_e_<root>_m_active`, or `_active` for handguns, `_sup_active` for a suppressed gun; the root from the receiver's row in
  `receiverParamSetsSound`, `WeaponTables.FireSound`), from TPP's banks. Killed, he drops it as a loose prop (not yet seen in s&box; the gun in the hand, its flash and
  gunshot were, 2026-12-21). The inspector's "Gun" dropdown picks it. The UAV's machine gun also plays a gunshot per round (a rifle's,
  `sfx_w_e_ar00_m_active`: the game posts the UAV's own from code, under a name not known here).
  Their rounds, spread and damage stay the placeholder hitscan (5c's stats are the player's guns'). Console: `mgsv_soldier_guns 0|1`,
  `mgsv_soldier_gun auto|none|<equip id>` (for soldiers spawned after), `mgsv_soldier_gun_volume`.
- **Player guns** (stage 5c, `GunPrefab`, `MgsvGun`, `GunStats`; built 2026-12-21, not yet seen in s&box): every
  Phantom Pain weapon with stats (one per model and R&D look) is a sandbox weapon on the spawn menu's Weapons page
  under the mount, grouped as the props are, at `entities/weapons/<group>/<name>.prefab`. `GunStats` reads its numbers:
  the receiver row's pools in `EquipParameters.lua` (rate, effective range, reload speed, spread, trigger), the
  magazine and its bullet, and the receiver's attack row in `DamageParameterTables.lua` (life, stamina, impact, a
  dart's sleep). They become the engine's:
  - **Rate and trigger:** 60 / rounds a minute between shots; full-auto guns fire while held, the rest a pull each.
  - **Ammo:** the magazine, plus the rounds the game carries as a reserve shared by every gun of that bullet
    (`ammo/mgsv_<bullet>.ammo`).
  - **Damage:** the game's life points over the soldiers' scale (`mgsv_ai_damage_taken`, 30: a rifle's 600 is 20, five
    body hits). Darts and rubber rounds tire instead (their stamina, or a dart's sleep four times over, carried as the
    soldiers' melee stamina: one dart knocks out). Shotguns fire 8 pellets.
  - **Launcher rounds** (`MgsvProjectile`; built 2026-12-21, not yet seen in s&box): a grenade launcher's, the grenade
    pistol's, a rocket launcher's or a missile launcher's round flies as the game's own model (the rocket's grade from
    its magazine part, `ms00_ammo1_def`; the family's missile, `ms01_ammo0_def` / `ms03_ammo0_def`; the 40 mm grenade
    `bu01_main0_def`) at its bullet row's speed (grenades 90 m/s, Grom-11 125, FB MR 250) and falling at its gravity
    (9.8 m/s², the 20 mm rocket grenade 4.5). It bursts where it hits with its blast row's radius
    (`EquipParameterTables.lua` BlastParameter: grenades 7 m, rockets 11, FB MR's F rounds 13 and 17) and its own
    effect (the magazine part's Active effect, else the RPG's or the grenade's), trailing the magazine part's tail smoke,
    and the launcher puffs its BackFire from the back of the tube. Rockets and missiles burst on their own at the
    launcher's longest range (its base row's fifth number: 200 m, the Honey Bee 250); grenades fly until they land.
    The round's bullet decides what it does: smoke rounds pop the smoke grenade's cloud and hurt nobody, stun, sleep and
    Fulton rounds knock out (stamina; a Fulton round doesn't lift anyone away), the rest blast.
  - **Lock-on:** the CGM 25 and the Honey Bee (the missiles whose system row lacks the straight-flight flag, their
    bullets launching at 12 m/s) lock on to what the aim is held on for a second while raised (an NPC, a player or
    anything heavy that moves, within 4° and the launcher's range, in sight). The missile leaves the tube slowly, then
    its motor takes it to 80 m/s and it turns for the target (140° a second). The Honey Bee fires a salvo of four
    missiles a pull, fanned out, each after the next of up to four locks (the tables don't give a count; four is
    this mount's pick). The CGM 25 has no gunBasic row of its own: it takes the Honey Bee's receiver numbers with its
    own BL_ms01 missiles, one in the tube and eight carried.
  - **Iron sights:** raised, the gun is held so the line from its `rear_sight` to its `front_sight` point (the sight
    part's when it has one: a dot sight's or a scope's) runs straight out of the eye, the rear sight 13 units ahead of
    it for handguns and 5.5 for long guns.
  - **Crosshairs and scopes** (`MgsvHud`, `UifFile`, `UifRaster`, `UifTextures`, `DdsDecoder`; built 2026-12-21): the
    game's own HUD layouts (`.uif`, its 2D scene format: a node tree of sprites, each a few triangles with a base and a
    mask texture) are read and drawn into textures on first use, off the main thread. At the hip each gun shows the
    crosshair its receiver's system row names (RETICLE_UI_ASSAULT → `UI_rtcl_aslt`, and the handgun, tranquiliser
    pistol, SMG, machine gun, shotgun, sniper, grenade launcher and missile ones); its arms spread out with the bloom
    and it fades while the gun can't fire. Raised, a scope (a sight with zoom, SCOPE_UI_DEFAULT) shows its own reticle
    (`UI_wpscope_st09` ..., the one packed with the sight part, or with the ready-made gun or launcher: ms00 to ms03)
    inside the black lens frame (the binocular layout's lens mask, made round, 83 layout units across: 72 to the screen's
    height), the gun hidden; a dot or holographic sight (SCOPE_UI_DOT, _HOLO) draws its red dot over the raised gun, and
    iron sights draw nothing. A scope's zoom is its sight row's first that magnifies (a 1x/4x scope zooms 4x). The
    CGM 25's and Honey Bee's locks show the lock-on marker (`UI_hud_mrkr_lkon`) on each target, closing in while a
    lock builds.
  - **Spread:** the game's least and most, degrees, blooming with each shot and settling in the time its recovery
    rate takes.
  - **First person** (`PlayerArms`, `PlayerArmsLoader`; built 2026-12-21, not yet seen in s&box): Snake's arms and
    hands (his body and bionic arm cut down to the forearms and hands, from just above the elbows, each cut closed with a
    rounded cap so a near elbow doesn't show an open sleeve) hold the gun, playing the
    game's own player clips for its family. The receiver model's code names the archive
    (`/Assets/tpp/motion/mtar/player2/Receiver/pl_rcvr_<family>.mtar`: ar00, hg01, sr02 ...), which holds the shot
    (`snap<family>_s_fre`; bolt and pump guns take `_s_fre2`, which also works the action) and the reload (`_s_fre_rld`,
    `_s_fre_emp_rld`, or the game's pieces of one in a row). The game's first person is these full-body clips with
    the camera at his eyes: each clip is placed so his eyes are at the camera and the barrel points at the crosshair,
    then moved forward so the hands sit in view (`PlayerArms.RestingGrip`). The aim (the shot's first frame) holds
    still, a shot plays its recoil (hurried to the rate), a reload plays over the gun's reload time; raised to the
    eye the arms move so the gun is under the eye. The Wu revolvers (hg06) have only their shot named: their reload is
    a start, one round and an end found among clips they share with hg02 by their events and where each pose meets the
    next (`PlayerArms.UnnamedReloads`), placed by the gun rather than the eyes (its stance is moved) so it starts and
    ends at the aim. 36 families have clips; 8 more borrow a close family's (`PlayerArms.StandIns`: the standalone
    grenade launchers ss00 on gl00 and ss01 on gl04, sr06 on sr04, sr07 on sr02, hg12 on hg01, gl05 on gl00, the
    training rifle ar99 on ar01, Skull Face's pistol hg05 on hg00); traps, throwables and the shield show the item
    alone at the hip. One model per family, `player/arms_<family>.vmdl`, built the first time a gun of
    that family is held. The gun sits on the game's right-hand point (CNP_RIGHT_HAND), moved about an inch left so its
    grip runs through the middle of Snake's fist (measured per family), then 1.5 in forward and 1 in up in the hand
    (`PlayerArms.GripNudge`). Handguns rest out in front (`PlayerArms.RestingGrip`); every other gun closer and to the
    right, held to the shoulder (`PlayerArms.LongGunGrip`), machine guns 2 in lower again (`PlayerArms.MachineGunGrip`). The bionic arm's fingers curl as the left hand's do. On top of the clips the view sways:
    breathing at rest, a bob walking and running, a lag behind the look, a lift in the air and a dip on landing, nearly
    still when raised to the eye (`mgsv_gun_sway`, 0 to turn it off). The muzzle flash points where he looks.
  - **Ammunition belts** (`WeaponBelt`; built 2026-12-21, not yet seen in s&box): the machine guns (mg01, mg02, mg03:
    27 weapons) wear their belt, which no `.parts` lists: the game's 12-round belt
    (`/Assets/tpp/weapon/bul/Scenes/bu11_main0_def.fmdl`, a chain of 12 bones) is bent along a smooth curve from the
    ammo box's CNP_BANDOLIER_AMMO, where it runs up out of the box, to the feed tray's CNP_BANDOLIER_BODY, where it
    runs across the receiver, the rounds pointing forward and the rounds left over sunk into the box. It is part of
    the magazine: in first person it goes out with the box on a reload. In first person each round has a bone of its
    own: the last 12 rounds in the box go from the box's end as they're fired (a fresh box brings a full belt), and the
    length hanging between box and gun swings with turning, jumping and shooting (a spring, held at both ends).
  - **Moving parts in first person** (`GunMotion`, `GunViewLoader`; built 2026-12-21, not yet seen in s&box): the gun
    in view is its own model, `player/<weapon id>.vmdl`, built with its parts' bones (slide, bolt, charging handle,
    hammer, cylinder; each vertex on the bone leading it), playing the arms' clip of the same name at the same speed.
    A shot plays the receiver's procedural moves from `EquipMotionDataForChimera.lua` (by the gunBasic row's receiver
    id: the slide or bolt back and forward, the hammer re-cocked, a revolver's cylinder turned 60°), over the gun
    clip as long as Snake's shot when there is one (a bolt-action rifle's bolt worked). A reload plays, piece by
    piece, the gun clip as long as Snake's (the archive from `EquipMotionData.lua` for a ready-assembled weapon, else
    the receiver's: `/Assets/tpp/motion/mtar/equip/chimera/{assemble,receiver}/`; the clips are unnamed, so they are
    matched by length, which pairs them exactly where checked: hg00 105, ar01 180, mg01 280 frames). At rest the
    receiver's ready pose holds (a cocked hammer). On a reload the magazine comes out with Snake's left hand: it rides
    in the hand from the frame of the reload clip's magazine event (an unnamed motion event, StrCode32 `ec0ddeb1`,
    carried twice by each magazine reload) until the hand next brings it back to the gun, then eases into place over
    6 frames; the magazine is the gun's magazine part, or in a ready-assembled model its mesh group `…41b84e943dfc`
    (an unknown name; the magazine in every model checked) on a bone of its own. The same magazine goes out and comes
    back (the game's fresh one from the pouch isn't drawn apart). A rocket launcher's round (its magazine part) leaves
    the tube with the shot and is back when the reload's hand brings the new one (the second frame of its magazine
    event, else a little past halfway; `GunMotion.Spend`). While a
    bolt-action rifle's bolt is worked after the shot (sr01, sr02, sr04: the right hand leaves the grip), the rifle
    stays with the left hand (`PlayerArms.GunShift`: placed by each hand, the left's wins where the two part and it
    keeps the gun nearer the aim). The gun is moved off the hand frame by frame as the arms play the shot (and the
    reload from empty, which works the bolt too) (`PlayerArmsLoader.GunMovesOf`, `MgsvGun`); baked into the model's
    root bone, the move never showed (the engine takes a root's move as the clip's root motion). The shot that empties the
    magazine plays the receiver's last-shot moves and holds the action open (`EquipMotionDataForChimera.lua`'s
    lastshot and empty rows, clips `lastshot` and `empty`: a pistol's slide stays back) until the reload. A reload
    from an empty magazine plays the family's own empty reload where it has one apart (`_s_fre_emp_rld`: hg01, the
    bolt-action rifles sr01, sr02, sr04 working the bolt with the rifle in the left hand, sr05), its gun clip matched
    by length, the reload lengthened by as much as that clip is longer (at most twice). Snake's
    clips play their own sounds (`PlayerArms.Sounds`: the clips' `sd` motion events, Wwise events mostly in
    `common_bank_01`: the magazine out and in, the slide let go, the bolt worked) in step with the arms, at the gun
    (console `mgsv_gun_handling_volume`). A reload piece with no gun clip of its length takes the nearest within 15%
    that no other clip of Snake's has the length of, stretched (sg01, sg02); a reload in pieces takes, for each, the
    gun clip doing its part (`GunMotion.RoleOf`: from rest to open, open to open, open back nearer rest), stretched:
    the Wu revolvers' cylinder swings out, turns and swings back. Not covered: sg03 has no gun clips; the bolt-action
    rifles' ordinary reload (a magazine swap) moves only the magazine.
  - **Reload:** a length per kind (the game's come from animations not played here), over its reload speed.
  The gun shows in the right hand (`hold_r`) and, in first person, in front of the camera at the hip; the secondary
  button raises it to the eye (a scoped gun zooms by its scope). Each shot plays its MuzzleFlash at its muzzle point and
  the player's fire event (`sfx_w_p_<root>[_m]_active`, else the enemy's; a suppressed gun's `sfx_w_p_<root>_sup_active`,
  heard less far, where the banks have one). Its layers play as the event's actions shape
  them (`WwiseActions`, `MgsvSoundEnvelopes`): late starts, Stop actions, and Set Volume and Set Pitch ramps (a grenade
  launcher's launch hiss starts 100 ms in and drops 40 dB within half a second; a rifle's crack is cut at 120 ms). The
  same goes for every shot and vehicle sound. At most 32 gunshot sounds play at once; past that the oldest fade out.
  Console: `mgsv_gun_volume`. Ground Zeroes'
  ten ready-made guns (`GzGunPrefab`) are player guns too: Ground Zeroes has no weapon tables, so each borrows the
  numbers, Snake's arms and the first-person gun of The Phantom Pain's first ready-made gun of its family (ar00 the AM
  MRS-4, hg00 the AM D114, sm00 the Sz.-336, sg01 the S1000 ...), shown with its own model; the Ground Zeroes mount
  loads The Phantom Pain first for that, and without it they are props.
- **Support weapons** (`SupportPrefab`, `MgsvSupportWeapon`, `MgsvSupportItem`, `SupportWeaponStats`; built 2026-12-21,
  not yet seen in s&box): the equip table's throwables and placed weapons are usable from the Weapons page too, each
  with the game's numbers from `EquipParameterTables.lua` (SupportWeaponParameter: how many are carried and the fuse or
  arming time, a cloud's seconds; BlastParameter: the blast's radius) and its `ATK_` damage row, and its own effects
  (the .parts' Active effect where it goes off, its ActiveLamp blinking while armed). The item is held up in view
  (Snake has no clips for them). Primary throws (held longer, further) or puts it down where the eye is on within 3 m.
  Each weapon id the game has is offered, also those drawn with another's model: the sleep grenade (the smoke
  grenade's), the supply flare (the flare grenade's), the active and E-Stun decoys (the decoy's); they act as their
  kind does (the supply drop isn't there yet). The placed
  petrol bomb, which has no R&D row of its own and borrows the thrown one's name, is listed as "(PLACED)".
  - Grades (since 2026-12-25, checked offline only): each grade the game has is an equip id of its own, and each is
    an entry of its own: 85 in all, the 23 first ones and their 62 later grades. Every grade of a line is named with the
    R&D menu's grade ("HAND GRENADE grade 1" to "HAND GRENADE grade 11"); the first keeps its resource path, so saved
    spawns keep working. A grade's count, fuse or arming time, cloud, net or burning time and a decoy's durability are
    its own table row's; its model, icon and description are the line's.
  - A grade's damage row: the tables name the rows (ATK_Grenade, _G1, _G2, _G5 to _G8 for the hand grenade's eight
    grades) but not which grade takes which, so the mount reads it from the R&D menu's ability lines (inferred). A row
    named for the grade itself is its own (ATK_DarkMatter_G01). In a line with Stopping Power Up grades only those move
    on, each to the row of its number, else the next one; a grade that only adds Portable Ammo Up keeps the one before's.
    In a line without, every grade moves on while there are rows (the E-Stun decoy's last two keep _G2). So the hand
    grenade does 4500, then 6500 at grades 2 and 3, 8500 at 4 and 5, and 24000 from grade 8; C-4 18000, then 24000 and
    28000. The stun and sleep grenades', the D-mine's, the LLG and ATB mines' grades each have their own row; the
    EMN mine's grades differ only in the net's time (5, 10, 20 s). The bigger radius of the sleep
    grenade's and LLG mine's Effect Radius Up grades isn't in any file: they keep the first's.
  - What soldiers hear, at the game's hearing ranges for its noise classes (Soldier2ParameterTables, cut by rain and
    sandstorm for the quiet classes; the class per item is the best supported reading, the game sets them in its
    executable): an explosion (grenade, C-4, mines) brings those within 60 m running and makes those within 160 m
    cautious, looking that way; the stun bang brings those within 60 m; the empty magazine's clatter those within 30 m
    (its panel's effective range) to check; a smoke, sleep or flare pop those within 15 m (ours). The petrol bomb, the
    bait bottle and a decoy popping make none.
  - Hand grenade: bursts after 3 s, 7 m. Smoke grenade: after 3 s an 8 m cloud for 30 s that hides (the UAV's smoke
    cloud). Stun grenade: knocks out within 10 m. Sleep grenade: an 8 m cloud of gas. The empty magazine: endless, as
    in the game (nothing is counted), and a noise soldiers come to check.
  - Flare grenades: after 3 s the game's burst, then a column of yellow-green smoke (the game's burst colour) for their
    30 s; soldiers who can see it within 70 m go to Caution. The can goes when the smoke does. (The helicopter and the
    supply drop they call aren't there yet. The smoke is drawn with s&box's sprites: the game's own smoke effects can't
    be tinted from the mount.)
  - Petrol bomb (thrown or placed): silent, as in the game. It bursts where it lands (the game's ATK_MolotovCocktail
    within 1 m) and leaves a
    2.5 m pool of burning fuel for 20 s (the game's fire effect, which runs 20 s and spreads about 5 m, plus s&box's own
    fire emitter over it). Whoever stands in it burns (ATK_MolotovCocktailFire, 1000 life a second, about 33 sandbox
    damage a second: a soldier lasts 2 to 3 s in it) and anyone but a player who stays in it catches: s&box's own fire on
    the body (core ignite.prefab, so the Sandbox's extinguish puts it out) for 10 s, at the game's ATK_FireBurn every 0.2 s.
    The kill is the thrower's. A flammable prop in it catches (Prop.Ignite). It dies down over its last 4 s. Animals
    run from it (and from being burnt) and won't go to a bait in it.
  - Bait bottle: no damage. Where it breaks (s&box's glass sound and a puff of ochre smoke), the larger wild animals
    within 30 m (the game's: its panel's effective range) smell it for its time (the game's 60 s): grazers and predators
    leave what they were doing (a chase too, not a bite under way), come to it slowly, and feed at a spot round it
    (graze, or sniff and fidget). While they feed they mind nobody: people walking up, being seen and footsteps don't
    move them, and a predator goes for no one (ours, as asked: in the game they still run if you come close). A gunshot
    still bolts a grazer, and a hit breaks it (it runs, or turns on whoever hit it, and keeps off bait for 20 s). Rats,
    birds, D-Dog and the puppy aren't drawn, and soldiers don't come to it.
  - C-4 and the dark matter generators stick where they're put (C-4 flat on walls); secondary sets off one of yours a
    press, the first put down first (the game's Ready + Action).
  - The D-mine (2.5 m) and the LLG sleep mine (4 m) arm after their time and then go off when anyone comes within
    1.5 m, their placer too (the game's mines spare no one). The anti-tank and net mines only for a vehicle being driven
    over them (not people, animals, a parked vehicle or the UAV).
  - The placed decoys (since 2026-12-25, checked offline only) go down as the equip table's folded pack and lie there
    inert. Secondary inflates the pack its holder put down last (the game's Ready + Action): it becomes Snake's balloon
    (pt07_main0_def_v00.parts, the player's decoy; pt07_main2/3/4 are the enemies'), facing where the holder looks, with
    the balloon's puff (its Active effect, fx_tpp_itmdcysmk01_s2) and the inflating sound (sfx_m_decoy_on_01), and
    whoever is within 1.2 m is knocked over (the game's ATK_DecoyRaise; the reach is ours). It stands up in 0.6 s (the
    game's 70-frame inflation clip is for a skeleton the weapon models don't keep). Once up, it draws soldiers who can
    see it within 40 m and stands until it is shot or blasted down. Its durability (the table's 300, 500, 700 by grade)
    is game life, taken as the soldiers take damage. Hits play sfx_m_decoy_dmg_01/02, and at none it plays the pop (the
    balloon's BreakGimmick, fx_tpp_itmdcybrk01_s2, and sfx_m_decoy_break_01).
    - The active decoy's speaker plays Snake's two decoy lines in turn every 5 to 8 s: dialogue event DD_Player,
      character SNAK, labels PLM0020_001 and PLM0040, 8 kHz. They are read from vox_ddm_a.sbp; every DD player bank has
      both. The game's decoy sound table names them, and they have no subtitles. Each line also brings the two nearest
      soldiers within 40 m to look, line of sight or not. The repeat time and the pair are ours.
    - The E-Stun decoy buzzes as it inflates (sfx_m_decoy_elec_set). When it pops it knocks out anyone within 2 m, or 3
      and 4 m at its Effect Range Up grades, with sfx_m_decoy_elec_spark. The reaches are ours; the game's are in no file.
    - The FOM decoy is thrown and lasts its time (60, 80 and 100 s by grade).
  - The capture cage and the wormhole generator are only put down.
- **Shields** (`ShieldPrefab`, `MgsvShield`; built 2026-12-21, not yet seen in s&box): the PB shield is usable from the
  Weapons page. Held, it stands in front of the holder and stops rounds (a slab its model's size on the host, its own
  object, so a hit reaches nobody and rings off its metal); lowered it covers the left of the body, the secondary
  button brings it round to the middle. Primary bashes with its edge: the game's `ATK_ShieldSlash` stamina (1600) to
  whoever is within 1.6 m in front, and a shove.

- **Items** (`ItemPrefab`, `MgsvItem`, `WeaponCatalog.AddItems`; since 2026-12-24, The Phantom Pain only, checked offline
  only, not yet seen in s&box): the equip menu's item arm on the Weapons page, group Items, after the support weapons: the nine cardboard
  boxes (desert, waterproof, smoke, forest, red, city, A.P.D., rocky, wetland: each in its own camo, the box's `.fv2`),
  the NVG, both stealth camos, the Phantom Cigar, Pentazemin, Noctocyanin and Acceleramin. Each has the game's name,
  description, icon and grades (EquipDevelopFlowSetting) and lies in the world as its model where the game has one. A
  first set: carried, shown and dropped, not used. A held box is worn over its holder, the cigar held in the right hand;
  the NVG, camos and drugs are their icon only. Counts are the mount's (the game keeps them in its executable). Left
  out: the Parasites, the Energy Wall, the TDG, the limited and DLC boxes, and the tools (Int-Scope, iDroid, Fulton).
  Using them is the player addon's (it does the NVG view, camo look, cigar time and drugs); the mount gives it what it
  can't make: hiding in a box or camo (`MgsvStealthProfile`), and the NVG's colour lookups as textures. Those are 16 x 16
  x 16 volumes in the game, served as the 256 x 16 strip s&box's `ColorGrading` takes as its LookupTexture (slices side
  by side), at their own paths: `Assets/tpp/effect/gr_pic/lut/common_nvg_a_FILTERLUT.vtex` (every game) and, in Ground
  Zeroes, `Assets/fox/effect/gr_pic/lut/nv_and_thermal_16_FILTERLUT.vtex` (since 2026-12-24, checked offline only).

### Vehicles

Stage 6, started 2026-12-21; built but not yet seen in s&box.

- **Wheeled vehicles** (`VehicleCatalog`, `VehicleLoader`, `VehiclePrefab`, `MgsvVehicleDrive`, `MgsvVehicle`): the
  Phantom Pain's ten vehicle bodies are on the Entities page under the game, under their in-game names: ZaAZ-S84/4W
  and APE T-41LV (4WDs), Zi-GRA 6T and BOAR-53CT (trucks), ZHUK BR-3 and ZHUK RS-ZO, STOUT IFV-SC and STOUT IFV-FS
  (APCs), and TT77 NOSOROG and M84A MAGLOADER (tanks).
  - Each is the body's model with its bones under the files' names and every connection point of its `.fcnp` as an
    attachment. It collides as its own shape: a convex hull per loose piece of the body (panels, cab, seats, the bed;
    a hollow piece is halved across whichever axis leaves least hull, again while it's hollow, so an open tub or a bed
    isn't filled in), leaving out the wheels, the gun barrels and anything below the axles (`PieceHulls`), with the
    body's exact surface for bullets. That's a bone-less collision model of its own (`VehicleCollisionLoader`): a
    skinned model's own collision doesn't hold on a rigid body. The `.ph` gives the mass and centre of mass. The STOUTs' turrets and the
    ZHUK RS-ZO's rocket pod are rigged models of their own, fitted at their points. Wheels, turrets and barrels are
    posed bone by bone (`MgsvVehiclePose`), each bone under its parent, so a turret takes its barrel, hatches and the
    seats on them round with it.
  - It drives on its own component, as the Halo mount drives its vehicles, not the sandbox's buggy (a four-wheel car
    only). Each wheel of the `.veh` is a ray holding the body up on a spring and damper. Its tyre drives, brakes and
    holds sideways up to the axle's `friction`, taking out part of its slide each physics step (all of it at once, every
    wheel at its own corner, set the hull shaking). The engine follows the `.veh` torque curve's shape, split by its
    `torqueDistributions` (evenly when there are none).
  - The gearing and top speeds are not in the files, so they are set by kind. Peak push is 4 m/s² for the 4WDs, 2.4 for
    the trucks, 2.6 for the APCs and 2.2 for the tanks. Top speeds are 50-55 mph, 42, 45 and 30-32.
  - Tanks drive their two tracks apart to steer, and turn on the spot.
  - Seats are the `CNP_ppos_*` points. The one nearest the steering wheel drives; the rest ride. Looking at the body
    and pressing Use takes the free seat nearest the look (`MgsvVehicleSeats`); each seat's chair counts only whoever
    sits in it. At the wheel your own weapon is put away. Passengers keep theirs out and can shoot where they ride in the
    open (the 4WDs, the trucks, the Blackfoot's cabin); inside an APC, a tank or the Krokodil theirs is put away too. Forward/back and
    left/right drive, Jump is the handbrake, Run boosts, Reload sounds the horn, the flashlight key switches the lights.
    In third person a chase camera follows.
  - Damage: life and resistance are the game's (body life 2300 for the 4WDs and trucks, 2800 for the APCs, 4500 for
    the tanks). Resistance is 510 for the 4WDs, 2500 for the trucks, 15300 for the APCs and 20400 for the tanks, as
    the Metal Gear Wiki records them from the executable.
  - A hit deals its game damage times its impact over the resistance (an explosion 5500, a bullet 300), and bullets on
    the APCs' and tanks' armour 1.75 times less. The `.parts`' DamageSmoke rises below half life and BrokenSmoke below
    a quarter: then it's on fire and blows up 6 s later (`mgsv_vehicle_burn_seconds`) unless finished first. At none
    it blows up: occupants are thrown out, there's a 6 m blast, and the vehicle stays a dark,
    undrivable wreck.
  - **Guns** (`MgsvVehicleGun`): the game's weapons for each body (TppVehicle2WeaponParameter), on whichever model
    has their bones. The driver aims with the view (the camera's composed view, so in third person the guns go where
    the chase camera looks): in third person the camera keeps its own heading as the hull turns. Each gun swings round at the game's turning speed within its elevation limits and fires where its barrel
    points, with its crosshair there (the game's `UI_rtcl_*`, dim while it reloads). Primary fires the first gun,
    secondary the second.
    - Tanks: the main gun (one shot every 5 s, 22° a second) and the cupola's 12.7 mm HMG (the `hw03`/`hw01` gun
      model hung on the hatch, 8 rounds a second).
    - ZHUK BR-3: the 30 mm autocannon. ZHUK RS-ZO: the autocannon and the rocket pod, which only elevates; each shot
      is a salvo, a rocket from each of its 12 tubes, then 15 s.
    - STOUT IFV-SC: the 20 mm autocannon. STOUT IFV-FS: the 105 mm gun and the cupola's HMG.
    - Numbers from the game's tables: the bullet row's speed and fall, the blast row's radius (7.5 m for the cannons
      and rockets, 2 m for the autocannons), and the attack row's damage. People take its lethal damage (20000 for a
      tank shell) as the soldiers' guns turn theirs. Vehicles take its vehicle columns: a tank shell 3900 at impact
      5500, an autocannon round 1200 at 2000, a 12.7 mm round 1100 at 200.
    - Shells, autocannon rounds and rockets fly (`MgsvProjectile`) and are lobbed for their fall; the HMG's rounds are
      traces. The muzzle and blast effects aren't named in the files (the executable picks them), so they're the
      game's nearest: the mortar's flash and the RPG blast for the cannons, the grenade launcher's flash and the small
      blast for the autocannons, the M2's flash for the HMG, and the RPG's flash, trail and blast for the rockets.
    - In first person an armed vehicle's driver looks through the primary gun's sight (the model's `CNP_FPSV`, else
      above the barrel), zoomed, under the game's vehicle reticle (`hud_bino`'s `UI_wpscope_vehicle_mbt0_a`,
      `nbt0_a`, `sav0_b`, `wav0_b`, with `_common`'s brackets), and can look all round. After the secondary trigger
      it looks through the secondary gun's sight instead (the ZHUK RS-ZO's rocket pod has its own,
      `UI_wpscope_vehicle_sav0_wepn0`).
    - A walker or the Battle Gear turns its body to face the view, so its first-person view keeps its own heading
      as the third-person camera does, rather than turning with the seat (where it chased itself round). So does a
      driver whose seat rides the turret (the ZHUKs' hatch on the turret, the tanks' cupola): the turret turns to
      follow the view, and a view turning with it chased it round.
  - **Sounds** (`MgsvVehicleSounds`): the vehicle bank (`vehicle_000_resident.sbp`) names them per body. The engine
    (`Play_sfx_c_<body>_engine`) starts when someone takes the wheel and dies (`_engine_kill`) when they leave or it's
    wrecked. Its event plays a start and three or four loops the game blends by engine speed; the bank's blend
    curves aren't read, so the sounds tell which is which (a start dies away, a loop doesn't) and the loops blend from
    the dullest to the brightest as the revs rise, rising in pitch. Also the horn (Reload, held; the 4WDs', trucks' and
    armour's own), the tyres' skid when they slide, a knock on a hard hit, the cannons' shot and reload, the
    autocannons' fire and the main turret's whine as it turns. `mgsv_vehicle_volume` sets their volume.
  - **Lights and exhaust** (`MgsvVehicleLights`): the flashlight key switches the headlights, a shadowed spot light at
    each `CNP_light_l0`/`r0` with the game's glow where the `.parts` names one, and the tail lamps (`CNP_light_l1`/`r1`),
    which brighten under braking. The exhaust smokes while the engine runs. A wreck's headlights break.
  - **Tyres and treads**: hits on a wheel wear its tyre down by the game's numbers (damage times impact over the
    tyre's resistance, as for the body): 4WD tyres 1600 life at 510 resistance, trucks' 2000 at 1020, APCs' armoured
    2800 at 7650; a tank's tread on one side takes its hits together, 4500 at 20400, so it takes explosives. A spent
    tyre goes flat with a bang (`sfx_a_tire_hit`): it rides on its rim, grips about half as well and drags. As in the
    game, one flat slows a 4WD or truck and two stop it, two or three slow an APC and four stop it, and one broken
    tread stops a tank (its turret still turns).
  - The steering wheel turns with the steering, on the axis its rim's hand point leans away from.
  - **Crew** (`mgsv_vehicle_crew`): an armed vehicle comes with a soldier of its side at the guns (the east's
    vehicles Soviets, the west's PF). Seated, he keeps looking and listening as on foot (`MgsvSoldier.SeatedThink`);
    with no player driving, the guns swing to whom he has spotted and fire, in bursts for the machine guns, once
    they're on target and in reach. At 2 every vehicle also has a soldier at the wheel, who drives at whom he's spotted
    (or where he's hunting them) along the navmesh's path, steering for a point a few metres ahead on it (round
    buildings and walls; straight on where there's no path), and stops at a fighting distance; blocked, he backs off
    and tries again. A soldier piloting a Walker Gear walks the same paths. A player who takes the wheel throws out any crew hostile to them; 0 spawns
    them empty.
  - **Crewed vehicles as NPCs** (built 2026-12-22, checked offline only, not yet seen in s&box): the ten land vehicles,
    the Walker Gear and the Krokodil are also on the NPCs page (`npcs/vehicles/<id>`, "... (crewed)"), always with a
    driver and, armed, a gunner, whatever `mgsv_vehicle_crew` says. The land vehicles wait where they're put until the crew
    notice someone; there are no road patrols. Removed, they take those still aboard with them.
  - **How crews sit** (built 2026-12-22, checked offline only, not yet seen in s&box): on the game's own seated soldier
    clips (`MotionRoles.Seated`): at a 4WD's wheel, beside it and on its sideways rear seats (the left one's clip sits
    turned 111 degrees on its root and is turned back), at a truck's wheel and beside it, piloting a Walker Gear, at the
    anti-aircraft gun, and in the Blackfoot's cabin on Snake's own cabin loop (since 2026-12-24: before, every seat but
    the driver's played the 4WD passenger's), each moved to the mount's seat (`MotionClipRef.SeatAt`; `VEHICLES_BODIES=<dir>` writes the bodies and
    seats to check them against). Their gun is put away and nothing plays over the loop. No seated clip was found for
    tanks, APCs, the Krokodil or the Battle Gear, so there the crew isn't drawn and can't be hit through the hull
    (`MgsvVehicle.HidesCrew`): the hatch seats would leave them sitting on the roof, and the Krokodil's body has its two
    pilots modelled in. Thrown out, they're seen again.
  - What a crew sees: the game's own sight sets for them (`Soldier2ParameterTables`: `vehicle`, `armoredVehicle`,
    `walkerGear`), out through the vehicle they're in (its hull used to block their sight, so crews in closed ones saw
    nobody), the gunner along his gun. A hit on the vehicle alerts them.
- **Helicopters** (`VehicleCatalog.Helicopters`, `HeliPrefab`, `MgsvHeliFlight`): the UTH-66 BLACKFOOT (the Diamond
  Dogs' Pequod, `uth0_main0_def.parts`) and the HP-48 KROKODIL (the enemy's, `sbh0_main0_ene_v00.parts`), on the
  Entities page with the vehicles. Their `.parts` give the body, its points and its effects; the rest is set by hand.
  - The Blackfoot is put together as its TppHeli2Parameter lists it: the body, the door gun arms (`uth0_arms0`/`1`)
    with a minigun (`uth0_mgun0`) at each, and the stub wings (`uth0_wepn0`) with a rocket pod (`uth0_rckt0`) at
    each of their four stations.
  - Its cabin and cockpit inside are the game's interior model (`uth0_intr0`: seats, consoles, the cockpit's
    instruments), modelled in place on the body. The 15 of its 40 meshes the body already draws (the cabin shell,
    panels, seat frames: most of their points within 5 mm of the body's, `MeshOverlap`) are left out, or the two
    would flicker; 29,071 of its 32,957 triangles are kept.
  - Its cabin doors (`SKL_014_LDOORL`/`R`, shut in the model) are open by default, slid 72 in aft and 3.5 in out,
    which clears the fuselage's skin everywhere (`MgsvHeliFlight.DoorsOpen`, 1.5 s to slide when it changes).
    The game's own door animation couldn't be found. The body's collision is still the shut shape.
  - The rotors spin on their bones about their blur effects' points (`CNP_roter_f`/`_b`); the Krokodil's tail has two
    bones at its hub, both turned. The body collides as a hull per loose piece of what the rotors don't carry, as
    the ground vehicles do.
  - Flight is ours, after Rust's helicopters (as the Rust Vehicles addon flies them); the game keeps its own in the
    executable. The rotor takes 5 s to run up once someone's at the controls and runs down without them. Its thrust
    is along the body's up: enough to hold the height, more to climb, less to sink. Tilted, part of it pushes the
    helicopter along. Air drag holds it to its top speed at full tilt, and side-slip dies away so it flies the way it
    faces. Shot down, the rotor loses its drive and it spins as it falls.
  - Controls: forward/back tilts the nose down and up (22-24°, more with Run, which also climbs faster), left/right
    turns it and it banks into the turn at speed, Jump climbs and Duck sinks (about 10 m/s). Let go and it levels out
    and holds its height. The camera is the armed vehicles' free orbit; the guns aim at the view.
  - The guns, from the game's rows: the Blackfoot's door miniguns (BL_HeliChainGun, ATK_HeliMiniGun) are primary, each
    firing only on its side of the cabin. Its four rocket pods (BL/ATK_uth0_ammo1, 7.5 m blast) are secondary, a
    6-rocket salvo from each, then 6 s. The Krokodil's chin chain gun (ATK_HeliChainGun) turns and elevates on its
    bones; its rocket pods are part of its body (`CNP_MUZZLE_FLASH_LL` ...). The fire intervals aren't in the tables.
  - Seats: the Blackfoot's `CNP_pos_*`, its pilot in the right-hand seat (`psr`), eight riding. The game seats the
    Krokodil's pilot and gunner by animation, so their seats are placed by hand in its two canopies; five ride in the
    cabin. A Soviet soldier crews the Krokodil's guns (`mgsv_vehicle_crew`); the Blackfoot comes empty.
  - A soldier flying one (`MgsvVehicleDrive.CrewFly`, ours): up to 20 m over the ground or what's in his way, then roaming
    (`Roam`, checked offline only): one place after another within 90 m of where it took off, at up to 12 m/s, a few
    seconds' hover at each. He turns to whom the crew have spotted or are hunting, flies at them at up to 22 m/s and holds 35 m or so off.
    The rocket pods don't turn, so they fire only while the helicopter points at the target.
  - Life and resistance as the game's executable has them: 5600 and 9000 for the Blackfoot, 2800 and 6000 for the
    Krokodil. Masses (7000 and 8500 kg) and top speeds (120 and 135 mph) are set by hand. The heli damage smokes from
    their `.fpk` rise from the engines below half and a quarter of their life.
  - Effects and sounds: the downwash (`fx_tpp_mchuthdnwblr04_s5MG`, with its wind) on the ground under it, the
    `.parts`' position lights while the rotor turns, the searchlight on the flashlight key (the Blackfoot's on its
    wings, the Krokodil's at its chin), and the Blackfoot's flares (Reload, `fx_tpp_smkflr01_m1` and
    `sfx_m_heli_flare`). The rotor's sound is the cabin's rotor loop (`sfx_m_heli_rotate_int`), rising with the rotor;
    the banks name no outside engine event that could be found. The minigun plays its fire loop and run-down
    (`sfx_m_heli_minigun_fire`, `stop_sfx_m_heli_minigun_fire`); the chain gun plays the soldiers' heavy machine gun
    shot.
- **Walkers** (`VehicleCatalog.Walkers`, `WalkerPrefab`, `MgsvWalker`): the WALKER GEAR (the enemy's,
  TppCommonWalkerGear2) and the D-WALKER (Snake's buddy, TppWalkerGear2), both `mgm1_main0_def` on its own rig
  (`tpp_walkergear.frig`), on the Entities page with the vehicles.
  - The model carries the game's own clips (`walkergear2_layers.mtar`, the dictionary names them `wkrg_*`): its
    idle, the weapon-ready step and jog in eight directions (`rdywlk_*`, `rdyrun_*`: `f000`, `l045` ... `r135`; it
    takes the nearest to the way it's going, kept until the way is 10° into another's eighth so it doesn't flicker)
    and the roll on its feet's wheels
    (`rol_mov_lp`, `rol_mov_high_lp`, `rol_idl_lp`), baked in place (`MotionCatalog` set `tpp_walkergear`). They
    play through an animation graph built from the same clips (`VehicleGraphLoader`), fading 0.3 s from gait to
    gait.
  - Put together from the pieces its level files list: the Walker Gear with its front and side shields
    (`mgm1_shed0`, `mgm0_sids0/1`), the D-Walker with its head (`mgm1_head0`) and third arm (`mgm1_rarm0`). Each
    carries one weapon, as the game's walker code hangs it: a weapon post (`mgm0_attc0`, in both level files) on its
    left hip (`CNP_HP_L_A`), with the gatling (`mgm0_mgun0`, 0.18-0.66 m out to its left) or the missile pod
    (`mgm0_towm0`, 0.26-0.72 m) at the post's `CNP_WP`. Which one is picked at random when it's spawned, or set by
    `MgsvWalker.Loadout` in the inspector (Random, Gatling, Missiles; it can be changed while it plays). Either fires
    on the primary trigger; the other is stowed and hidden. Each piece rides its bone as the clips move it.
  - Walking is ours (the game's is in the executable), paced by the clips' own root travel: it jogs at 5.7 m/s,
    steps at 1.8 m/s and rolls flat out at 16.8 m/s. Its legs are a stiff spring that holds its feet on the ground, so
    it steps up kerbs and climbs slopes. Its body collides as a box round what is above its knees, kept upright. It is
    heavy: it gathers pace at 3.5 m/s², runs on when the stick is let go (3 m/s², a roll longer), digs in at 4.5 m/s²
    driven against its way, and its turns build up and die away. Every machine
    plays the clip for the gait the host picks, at the rate that keeps its feet with the ground.
  - Controls: it faces where the pilot looks and moves on the stick from there (forward, back, sideways). Duck
    steps slowly, Run drops it onto its wheels and rolls it ahead, turning less sharply. Primary fires the weapon it
    carries: the gatling, or a salvo of four missiles. The flashlight key switches its headlights.
  - The guns, from the game's rows: the gatling `BL_mgm0_mgun0` with `ATK_mgm0_mgun0` (the enemy's) or
    `ATK_WalkerGear_MiniGun` (the D-Walker's), and the missiles `BL_mgm0_ammo0` with `ATK_mgm0_ammo0` or
    `ATK_WalkerGear_Missile` and their 7.5 m blast. It pitches on its post; the walker turns to aim.
  - Life 6000, as the game's missions set it (s10070's `WALKERGEAR_LIFE`); the resistance (2500) is ours. Wrecked,
    its legs give and it falls over. The enemy's comes with a Soviet pilot (`mgsv_vehicle_crew`), who faces whom he's
    spotted, closes to 25 m and fires; the D-Walker comes empty.
  - Sounds: its feet and rattle are the soldiers' footstep and rattle events (`sfx_E_Fs_Grd_L`/`_R`,
    `sfx_E_Rtl_Suit`), which the bank plays as the walker's own with `soldier_type_switch` `mgm`, on the ground under
    it, at each footfall its clips mark. From its own bank (`se_b_mgm`, named by hashing guesses): the gatling's loop
    and stop (`sfx_w_wkrg_mg_lp`, `stop_sfx_w_wkrg_mg_lp`) and the landing thump (`sfx_e_wkrg_landing`). No engine or
    roller event could be named.
- **D-Horse** (`VehicleCatalog.Horses`, `HorsePrefab`, `MgsvHorse`): D-HORSE in the coats its buddy files dress it in
  (`buddy_horse2_00`-`05`: `hrs0` plain, `hrs2` military, `hrs4` western, `hrs5` parade, and `hrs3`), on the
  Entities page with the vehicles.
  - Its own ridden clips (`MotionCatalog` set `tpp_dhorse`, from `TppHorse2_layers.mtar`, clips `adsn_*`): idle and
    two idle fidgets, walk, walk back, turns on the spot, trot, canter and gallop with their leaning turns, rearing
    (`adsn_whiii`), dung, the jump and the fall. They are baked in place and paced by their own root travel (trot
    4.0, canter 6.3, gallop 14.5 m/s). They play through an animation graph built from the same clips
    (`VehicleGraphLoader`, `vehicle.ag` below the model, as the soldiers' is), fading 0.3 s from gait to gait
    rather than cutting; its footfalls keep to the gait's own clock. Without the graph it cuts from clip to clip.
  - Riding is ours (the game's is in the executable). The stick steers where the view looks: the horse turns that way,
    more slowly the faster it goes, and on the spot from a stand. It canters by default, walks with Duck and gallops
    with Run. Jump clears about a metre at a trot or faster, and Walk (Alt) drops dung (standing). The rider keeps
    their weapon out and shoots from the saddle, as in the game; empty-handed, Reload rears it with a whinny and
    secondary fire drops dung too. Its legs are a spring like the walker's; its body collides as a box round what is
    above its knees. The rider sits on the saddle, riding the horse's back as the clips move it, with a free orbit
    camera.
  - Sounds as the game's animal script sets them up (`SoundTppAnimal.lua`): hooves `sfx_m_Anml_Foot_Grd_*` (hind) and
    `sfx_m_Anml_Arm_Grd_*` (fore) through `anml_type_switch` `hrs_sdl` and `anml_foot_switch` (the ground's symbol and
    gait: `SOILA_Tr`, `ROCKAW_Gp`, the `_jp` landing), and the saddle's `sfx_m_Anml_Rtl_Suit` (`anml_suit_switch`).
    The breaths, snorts and whinnies its clips post outright come from its bank (`se_b_hrs`).
  - Life 3000, resistance 300 (ours; the files give none). Killed, it goes down without a blast and the rider is
    thrown off.
- **Battle Gear** (`BattleGearParts`, `BattleGearPrefab`, `MgsvBattleGear`): BATTLE GEAR on the Entities page with
  the vehicles. The game builds it in Mother Base's hangar but never lets anyone drive it.
  - Its model is the rigged machine of the hangar's development cutscenes (`btg0_hang0_def`, 66 bones). No animation
    outside those cutscenes moves it, so its two postures are posed here bone by bone:
    - running: low on its four pods with the front legs folded forward, as the hangar's finished static model
      (`btg0_main4_obj`) has it, fitted to that model piece by piece;
    - standing: tall on four legs as the machine's concept art draws it, the front legs straight down, the rear legs
      swung down and a little out (30°) onto their pods, and the turret raised on its neck.

    Changing posture takes 1.4 s. The body rises before the legs straighten and comes down after they fold. Each
    piece moves about its own middle, because some leg bones sit far from their pieces. The turret turns on its ring
    bone and the railgun pitches on its trunnion bone. It collides as six boxes (body, turret, four legs), one set per
    posture.
  - How it drives is ours, after the game's description of it: a maglev machine floating on its pods (a stiff spring
    over the ground), sliding a little sideways, turning tighter than a tank. Running (the default) steers from the
    view's heading like the horse: 16 m/s, 24 with Run. Duck switches to firing: it stands up, faces where the view
    looks and moves on the stick in its own frame at 6 m/s. The turret follows the view's aim on its own, quicker
    when standing. Wrecked, its lift dies and it settles onto its pods.
  - Weapons: the primary trigger fires the main gun, switched with the weapon keys (next / previous, 1 / 2):
    - the railgun, row `ATK_BattleGear_RailGun` (16000 lethal, 4500 to vehicles), with a 3 m blast. It charges like
      REX's in MGS4: hold the trigger and it charges a level a second, up to three, then release to fire. The
      shot's damage, impact and blast are 35 %, 65 % or all of the row's, by level. Each level shows the
      Sahelanthropus's railgun charge effect at the muzzle, and pips under the crosshair show the level. A soldier
      crewing it fires at full charge.
      - Its sounds are the Sahelanthropus railgun's (`se_e_mgs`; the Battle Gear's own bank is a cut-down copy of it).
        Pressing posts `sfx_e_btlg_rgun_ready`'s rising sweep once. A whine (wem 801164213, looped from
        `sfx_e_mgs_rgun_rdy`) fades in after half a second and rises 800 cents from 1 s to the full charge, as the
        game ramps it. Each level pings (the D-Walker's lock-on ping, `se_b_mgm` event 3776890950, louder each
        level). At full charge a ready tone (3009807724) plays and a hum (wem 4388010, from 2651428459) comes in
        under the whine. The shot grows with the level: the Battle Gear's own crack (`sfx_e_btlg_rgun_fire`), then
        with the Sahelanthropus's tail (`sfx_e_mgs_rgun_come`), then its full shot (`sfx_e_mgs_rgun_fre`) and heavier
        impact (`sfx_e_mgs_rgun_hit_impact`). Let die, the whine falls 1200 cents as it fades over 3 s, as the game's
        `sfx_e_mgs_rgun_none` does. The game's sound-object volumes and its ramps on single sounds aren't applied by
        the mount, so the whine and hum are driven by hand from those numbers;
    - a gatling: the M276 AA G-GUN's (`nad0_main0_def`, the bases' west-side anti-air gun) on the turret's left. The
      model is cut down to the barrel cluster, receiver and belt (`VehicleDef.Keep`: triangles whose corners are
      mostly on `SKL_005_GGUN`, the belt bones, or the cradle ahead of the seat). It's rolled onto its side, the
      receiver's flat bottom against the turret (set back by a third of its length, flush with the turret's wider rear, 0.6 in
      off it) and the belt hanging below. It pitches about its barrels' axis,
      fires from its own `CNP_mzf_20mm`, and its barrels spin up while it fires and run down after. It uses the
      D-Walker's gatling rows (`BL_mgm0_mgun0`, `ATK_WalkerGear_MiniGun`) at 20 rounds a second.

    The secondary trigger fires the Blackfoot's 4-missile pod (`uth0_miss0`, `ATK_WalkerGear_Missile`) on the
    turret's roof. The guns' places on it are ours.
  - Its hover engine, from its bank: `sfx_e_btlg_hov_idle_lp` hums while someone's at the controls,
    `sfx_e_btlg_hov_move_be_lp` spins up as it sets off (past 1.5 m/s) and `sfx_e_btlg_hov_move_ed_lp` spins down as it
    stops (under 0.75 m/s). The bank's moving loop is the idle hum some 9 dB louder and a fifth higher, so the hum
    rises to that with its speed. The mount plays each sound file whole, so looping the spin-up would replay its rise.
  - Life 12000, resistance 4000, 9 t (ours). Not built: the POWER-ARM and the P-WAVE shield.

### Maps

Stage 4, started 2026-12-22. First seen in s&box that day with one ground tile of 25 and every tent, door, lamp and soldier
heaped at the map's middle (positions read as zero, see the research notes); fixed since. Then with things breaking without
effects, the gate silent until it had shut and no soldiers. Since then seen working there: the soldiers appear, the lamps are on
at night, locks can be picked and soldiers open doors. Checked offline only: effects and pieces of what breaks, the gate's sound,
the power switch, the vehicles, the guns, the searchlights, the background sound, the placed effects, the rain, the wet surfaces, the lightning, the other hours, both Mother Bases, the Cyprus hospital, and Afghanistan and Africa with their streaming, soldiers, vehicles, sounds, effects, water and animals. See `docs/STAGE4_MAPS_RESEARCH.md`.

- **Camp Omega** (`mount://mgsvgz/maps/camp_omega.scene`) is on the maps page under Ground Zeroes: the whole camp at once,
  at two in the afternoon under cloud. You start on the cliffs where the main mission does.
- **Camp Omega (Night)** (`maps/camp_omega_night.scene`): the same camp at midnight, the main mission's hour, in its
  rain. The lamps burn, and the level's own light list (`LightArrayFile`, 346 lights, 130 of them with shadows) lights the
  camp. How a lumen compares to s&box's units is a guess: `mgsv_map_lamps 2` doubles the lamps while you play, 0 turns
  their light off. The afternoon's cloud picture stands in for the game's moving night cloud.
- **The other missions' hours**, each with that mission's people, vehicles, sounds and effects:
  **Dawn** (`camp_omega_dawn`, 05:31, lamps on, no sun yet), **Morning** (`camp_omega_morning`, 07:10, clear),
  **Dusk** (`camp_omega_dusk`, 18:00) and **Dry Night** (`camp_omega_night_dry`, midnight under cloud, 16 soldiers, two more
  searchlights and a helicopter to blow up). The colours come from the game's light tables; how bright each one is was picked by hand.
  The dawn mission sends its people by script, so the midnight's guards and vehicles stand in. The mission scripts can't
  be read, so which routes the soldiers of the others start on was picked by who stands nearest to what.
- **Mother Base** (`maps/mother_base.scene`): the platforms at sea as the main mission's ending shows them, on fire, by the light
  of 167 lamps and fires. The game only films it, so nobody is there, nothing breaks and there is no background sound; and as
  most of it has no collision of its own, that is as solid as it looks. Broken bridges mean most platforms can't be reached on foot.
- **Cyprus Hospital** (`mount://mgsvtpp/maps/cyprus_hospital.scene`, under The Phantom Pain): the first map of that game, whole and at night, as it is
  before the attack: every floor, the courtyard, the road and tunnels outside and the woods. You start in Snake's room. 173 lamps
  from the game's list, 74 doors (the hospital's own leaves, which the game only opens in its cutscenes, open here too), glass and other
  things that break. Nobody is there: the attack's people and wreckage belong to mission scripts and aren't there. The
  game draws its sky from tables, so this one is painted when the map loads (`SkyPainter`) from the game's own cloud and moon pictures; how
  bright it and the lamps are was picked by hand. The game's room sounds have four channels, which s&box can't play, so
  they are decoded here (`VorbisDecoder`) and folded down to two. A few exact copies of small stones and plants stand twice.
- **Mother Base** (`mount://mgsvtpp/maps/mother_base_command.scene` and `_combat`, `_rnd`, `_support`, `_medical`, `_intel`, `_base_dev`, under The
  Phantom Pain): a map for each group of platforms, fully built, on a clear day, and `mother_base_command_night`. The group is
  whole; the others and the long bridges stand in the distance as the game's far models. You start on a helipad. The game puts its
  base together from pieces (`MotherBase`): one of its layouts, every department's rooms where they belong and the sides that fit the bridges. That is
  not your own base: its colours, emblem and what you have built are in your save, which isn't read. 800 lamps burn at night, those
  over 150 m off without their light. Lamps, alarms, cameras, gas bottles and guns break; six to eight M276 guns a group
  can be manned, the other emplacements only stand there. Nobody is there yet (the game brings staff by script) and no door opens.
  Which layout, the hour, the colours and the painted sky were picked by hand. Two more of the kind: `mother_base_quarantine`, the
  Quarantine Platform from outside, and `mother_base_animals`, the Animal Conservation Platform with its cages, trees, signs and 42 animals.
- **Quarantine Facility** (`mount://mgsvtpp/maps/quarantine_facility.scene`): the hospital inside the Quarantine Platform, which the game keeps apart: five floors
  as they are before the outbreak, 24 doors, 77 lamps. Nobody is there; the blood, fire and water its mission turns on are left out. Which doors are locked is
  guessed from a number in the files.
- **Afghanistan** and **Africa** (`mount://mgsvtpp/maps/afghanistan.scene`, `maps/africa.scene`): the open worlds, each 8 km across, by a clear day whose sun, haze
  and sky were picked by hand. The scene holds only light, sky and start; `MgsvMapStream` builds the rest from your files as you play. While loading: all the land at 8 m
  under the game's pictures from above, its models for afar (391 and 354), and everything round the start, a road by a village (Afghanistan) or a base in the
  savannah (Africa). From then on, a few milliseconds a frame: fine ground at 2 m with its roads and collision, things, doors and breakables within `mgsv_map_distance`
  metres of you (350, saved, 150 to 1000; the ground 120 m more), grass and bushes within 130 m, and they go again 70 m further out. The fine ground fades into the picture from
  150 to 256 m. What was broken or opened stays so when you come back. The host also builds what is round the other players; ground under
  somebody who comes too fast is made at once. See "People and water of the open worlds" below.
- **Mother Base (Prologue)** (`mount://mgsurvive/maps/ombs.scene`): the old base after its fall, 23 broken platforms, some tilted and sinking, and what floats
  between them, on fire by night, from Survive's own files. The game only films it, so as in Ground Zeroes' it is as solid as it looks and lit by its fires;
  the painted sky, as dark as Ground Zeroes' picture (which Survive lacks), and the start, on three platforms that bridges still join, are picked by hand. No
  sound of its own and nobody on it; one crane material's textures aren't in Survive's files. Seen offline only.
- **Dite** (`mount://mgsurvive/maps/dite_afghanistan.scene`, `dite_africa`, `dite_savannah`, `dite_airport`, under Metal Gear Survive; `SurviveMaps`): Survive's land, which is
  The Phantom Pain's cut to the squares the game is played on and built over with its own ruins, crystals and base camp. The first two are its Afghanistan and Africa, the
  others two corners of Africa its co-op missions use. They stream as the open worlds above, by a dusty day picked by hand, with their things, doors, breakables, grass,
  water, collision, placed effects and background sound. Past the squares with fine ground (1,368, 884 and twice 81) the coarse ground goes on for the full 8 km under the picture from
  above. The Dust (`MapDust`, `MgsvMapDust`) lies where the game has it, everywhere but in its clearings (six in Afghanistan with the base camp's, four in Africa): the haze closes in to
  some 45 m as you leave one through its walls of drifting mist (`Assets/shaders/fox_mist.shader`). In it the sky is gone too, all of it the Dust's own colour. The two co-op corners have no clearing and a thinner Dust. How far one sees is a guess;
  `mgsv_map_dust` makes it thicker (above 1), thinner, or 0 none (saved). It doesn't hurt you. Wanderers, spiders, Mimics and Siren cameras (`MapCreatures`,
  `MgsvMapCreatures`) stand where the game's free roaming has them (358 in Afghanistan, 255 in Africa; the co-op corners have the 16 of one of their missions), out within 150 m of a player,
  at most `mgsv_map_creatures_most` (30) at once, the nearest first; one killed stays away until everyone has left. `mgsv_map_creatures`: 1 those, 2 also Gluttony, the Aerial and, in Afghanistan,
  the Lord of Dust, 0 none. It walks the game's own five rails across the land (`RailFile`), setting out from one of the places the game does, there or not
  while nobody is within 600 m, standing only for its attacks, its body laid along the way it came; where a rail ends it takes one that begins there, by chance.
  `mgsv_map_lord` (host) brings it to where its rails pass nearest to one. Both settings are saved. The **animals** (`SurviveAnimals`,
  `MgsvMapAnimals`) are the game's 72 in Afghanistan (sheep, goats, wolves, ravens, vultures, storks, rats, rabbits, hedgehogs) and 35 in Africa (zebras, goats, donkeys, okapi, jackals,
  wild dogs, birds, hedgehogs), out within 150 m; the co-op corners have none, and storks all have one plumage. `mgsv_map_animals` switches them. **Wormholes** (`MapWormholes`, `MgsvMapWormholes`) open in the air, 6 to 23 m up, where the
  game has them (99 places in Afghanistan, 59 in Africa, 15 on each co-op corner), as a player comes within their radius (45 m, a few 25): four times in five, on the co-op corners always. Each drops
  three pieces of scrap (co-op five) to within 5 m, ordinary props that are gone again once you are 180 m off. `mgsv_map_wormholes`: 1 those, 2 also the 30 places where wanderers come out,
  which the game has only while you bring someone home, 0 none (saved). `mgsv_map_wormhole` (host) opens one before you, `mgsv_map_wormhole 2` one with wanderers. Guesses: what each piece of scrap looks like (the game's list is
  encrypted), which of the game's effects the hole is, how fast things come out, and that a place opens again after ten minutes. The scrap can't be collected. Left out: chests, quests and waves. Checked offline only. See `docs/SURVIVE_MAPS_RESEARCH.md`.
- **People and water of the open worlds** (`OpenWorld.Soldiers`, `MgsvMapGarrison`): the soldiers of the free missions, 251 at 38 places in Afghanistan and 243
  at 32 in Africa, on their day routes and in the uniforms of the side that holds the place (which letter of uniform is whose, and who carries what, is guessed).
  They and the parked jeeps and trucks (19 and 21) come when a player is near and go again behind them; the dead stay away until everyone has left, a vehicle is
  found where it was left. Of the guns only the twin anti-aircraft gun can be manned. `mgsv_map_soldiers` and `mgsv_map_vehicles` work here too. Background sound and
  placed effects as on the other levels. Puddles and swamps (`Assets/shaders/fox_water.shader`; 14 and 153 pieces) fade out where they are shallow; you wade
  through them, and how they ripple is made up. Left out: patrols that drive between places, soldiers who only come with a side mission, night routes.
- **Animals** (`MapAnimals`, `MgsvMapAnimals`): the game's herds, packs and flocks where it has them, 116 animals in Afghanistan (goats, donkeys, wolves, two bears, ravens
  high up), 131 in Africa (goats, zebras, donkeys, okapi, jackals, wild dogs) and 42 on the Animal Conservation Platform, as the NPCs under "Animals", roaming as far as the
  game says. In the open worlds they come within 250 m and go again behind you. `mgsv_map_animals 0` keeps them away or removes them, 1 brings them back (saved; the
  host's counts). Left out: the game's routes for the herds, rats and birds at the bases, the puppy, coats other than each model's first.
- **Things** (`MapCatalog`, `MapPlacements`, `MapModel`): 7,590 of 337 models, placed by the level's DataSets. Copies that
  share a material are one `AggregateRenderer` (`MapWorld`); see-through ones are objects of their own. By day the
  lamps are off but for the few that always burn. Everything is drawn at full detail.
- **Ground** (`TerrainFile`, `TerrainMesh`, `Assets/shaders/fox_ground.shader`): the tiles joined into one mesh without cracks,
  up to eight of the game's ground materials mixed by the painted weights. Beyond them the coarse ground, in the level's
  picture from above.
- **Collision** (`GeomFile`): the game's own movement meshes, with footsteps and bullet marks by the game's surface names
  (`MapSurfaces`). Shots go through chain link and wire (tag "playerclip"); signs, lamps and litter stop shots but not
  people ("noclip"). Shots hit the movement mesh elsewhere, which is simpler than what is drawn.
- **What breaks** (`MapFixtures`, `MapFixtureModel`, `MgsvMapFixture`): 547 things stand as objects of their own, with the
  game's life points, broken look, broken collision and effect. Lamps and searchlights break from a hit and their
  lights go out; oil drums and hydrant tanks blow up and set off what is near; anti-aircraft guns and forklifts end up
  as smoking wrecks; wooden boxes and the 97 concrete barricades break from explosions or a vehicle, the 177 agaves from anything; the five wooden guard towers fall apart into the
  game's 41 pieces from explosions, taking the searchlight on top with them. How far the blasts reach (5 to 9 m) is ours:
  the files only name them. The effects are The Phantom Pain's, which the Ground Zeroes mount therefore
  loads first; without it things break without one. Splinters, glass and
  dents flying off boxes, lamps and drums are part of the effect; only the towers have pieces of their own.
- **The power switch**: press Use on the generator's switch to turn 28 lamps, and by night their 39 lights, off and on.
- **Doors** (`MapDoor`, `MgsvMapDoor`): all 40 of the game's, with its locks. Use opens a door away from you, or shuts it.
  23 are locked: hold Use for 3 seconds to pick one (that time is ours). Soldiers open any door in their way and shut it
  behind them. The big gate slides open from its switch only.
- **Door and switch sounds** (`MapSounds`, `MgsvMapSounds`) are the game's own, from Ground Zeroes' banks: metal, jail and
  fence doors each opening and shutting, the lock being picked and giving, the gate's motor and bell for as long as it moves (from
  the doorway, and through walls: the open leaf is behind some), the click of a switch, and the generator winding up or down. `mgsv_effects_volume` sets how loud.
- **Soldiers** (`MapRoutes`, `MgsvMapSoldiers`, `SoldierRouteSchedule`): 40 by day and 40 by night, at the places the
  game's missions give them, on the game's routes: they walk its points, stop as long and face the way it says. Who takes
  which route is worked out by the nearest one, not read from the missions' scripts. Alerted, they behave as every MGSV
  soldier here does, then go back to their route. They carry The Phantom Pain's nearest gun, so without it they have none.
  `mgsv_map_soldiers 0` keeps them off the map or removes them, 1 brings them all back (saved; the host's counts). At
  night they see less, as with `mgsv_ai_night 1`. Those on a tower out of reach of paths stand and look.
- **Vehicles** (`MgsvMapVehicles`): where the mission of that hour parks them: three jeeps, two trucks and a STOUT APC by day, one
  jeep, two trucks and a STOUT APC by night. They are The Phantom Pain's (stage 6), empty, for anyone to drive; without that game
  there are none. `mgsv_map_vehicles 0` keeps them and the guns away or removes them, 1 brings them all back (saved; the host's counts).
- **Anti-aircraft guns** (`EmplacementPrefab`, `MgsvVehicleDrive.Fixed`): the camp's four M276 can be manned. Press Use to
  sit down at one, aim and fire as with a vehicle's gun; first person looks over its iron sight. It is also on the
  Entities page. On alert, a soldier within 25 m runs to an empty one that can reach you, and gets up when the alert
  ends, you come close or he hasn't seen you for 15 seconds. Bullet, damage, life and tilt are the game's; how fast it
  turns and fires is a guess. In third person the camera stays behind it as you look up. Without The Phantom Pain they
  only stand there.
- **Searchlights** (`MgsvMapSearchlight`, `SoldierSearchlightTask`): by night five soldiers work the ones their routes put them
  at, sweeping the places the game gives them, with the game's beam, hum and a real light. Whoever is in the beam is
  seen by the soldier behind it, by the game's distances and angles, and by the others as by day. Something noticed, he
  turns it there; on alert he keeps it on you. Shoot the lamp or its soldier to be rid of it. No clip of a soldier
  working one was found, so he only stands behind it. The other seven stay dark, and players can't use them.
- **Background sound** (`MapAmbience`, `AmbientEvent`, `WwiseNodes`, `MgsvMapAmbience`): the level's wind and sea, by night its rain,
  the ground one stands on (mud, concrete, tents, by the game's 8 m grid), the 48 indoor areas, and what hums, drips and flaps at
  121 places by day and 218 by night, from Ground Zeroes' banks with their volumes, pitches, distances and pauses. Indoors the
  outside grows quieter and duller. How the wind changes is ours; 13 layers of wind noise that Wwise makes itself and echoes
  are left out. `mgsv_map_ambience` sets how loud (0 none, saved).
- **Effects and rain** (`MapEffects`, `RainLayer`, `MgsvMapEffects`): the camp's own, from Ground Zeroes: smoke and splashing water by
  day, and by night water running off roofs, sparks and the glare of lamps, which goes out with the lamp. The nearest 24 within
  40 m play. The night's rain is the game's 600 streaks in six boxes ahead of the camera, with its splashes and spray; it falls only
  where nothing is overhead (looked for every half metre). How clear a streak is is ours: `mgsv_map_rain` sets it (0 none), and
  `mgsv_map_effects 0` turns the placed effects off (both saved). In it soldiers hear and see as with `mgsv_ai_weather rain`.
  Drops hit the lens, more the further up you look, at the game's pace; they are a faint shine where the game bends the picture
  (`mgsv_map_lens`, 0 none). Left out: haze hundreds of metres wide.
- **Wet surfaces** (`Assets/shaders/fox_wet.slang`, `MapRoofs`): by night everything of the level that the sky is over is darker
  and glossier, walls a quarter as much, with standing water on flat ground and rings where drops fall in it. What a roof is over
  stays dry, from a picture of the level's solid things from above (half a metre a square). How much smoother rain makes a surface
  and how far off it is seen are the game's; the darkening, the puddles' places and the rings are ours. People, vehicles
  and guns stay dry, and so does the floor below anything that breaks or opens.
- **Lightning** (`MapThunder`, `MgsvMapLightning`): the sky, the moon's light and the light from all round flare up for the game's
  0.3 to 0.6 seconds, every 20 seconds or so, with the game's thunder after the stronger ones, sooner the brighter they were. How often,
  how bright and from where are ours, and each player sees their own. `mgsv_map_lightning` sets how bright (0 none and no thunder, saved).
- In a session the host decides what breaks, which doors are open and what the soldiers do; `MgsvMapState` tells everyone, also those who join later. Loose pieces
  fall on each machine by itself and go after about 12 seconds.
- **Sun, sky, haze and sea** (`MapScene`, `MgsvMapEnvironment`): the sun where it stood at that hour, the game's cloud
  picture, its haze, and the engine's sea at the game's height. The overall brightness is picked by hand.
- **Grass, bushes, trees and stones** (`MapPlants`, the `Sway` part of `fox.shader`): all 16,755 the game shows, some put together
  from several plants. Grass moves as far and as often as the game says; how gusts pass over it, and how bushes and trees move,
  is ours. Grass and small stones sink into the ground 50 to 100 m off, which is ours too. Only the 34 trees are solid.
- **Decals and roads** (`MapDecals`, `Assets/shaders/fox_decal.shader`): 735 decals (writing on signs and containers, markings, dirt,
  moss, puddles' beds) and the 80 roads and paths, cut out of the very surfaces the game puts them on when the level is built, in
  the game's order over each other. How a road's picture repeats along it is a guess (as long as it is wide).
- **Cones and signs** (`MgsvMapProps`): 69 road cones and 22 signs, ordinary props of the mount to be knocked over and carried,
  spawned by the host. `mgsv_map_props 0` keeps them away or removes them, 1 puts them all back (saved).
- **Invisible walls** (`MgsvMapWalls`): the game's own round the land it is played on. They stop people and vehicles, not shots.
  `mgsv_map_walls 0` takes them away (saved; the host's counts).
- **Missing so far:** six cable boxes, and ladders to climb.

### Metal Gear Survive

Survive props (stage S1, built 2026-12-19, offline only), on top of the S0 mount:
- When The Phantom Pain is installed, the 2,185 models Survive ships byte-identical to it stay off Survive's Props
  page (they are still loadable by path; `PropCatalog.IsSharedWithTpp`, a generated hash list). Survive then lists
  about 2,690 models, mostly `Assets/ssd/…` plus the Phantom Pain models it changed or added (mafr, gntn, ombs …).
- Models with nothing to draw, Survive's two fog walls and the distant-terrain tiles whose textures Survive doesn't
  ship are hidden.
- Glows (all games): the "constant" techniques now draw unlit as emission in the material's own colour: the Lord of
  Dust's blue, Wanderer crystals, boss and avatar glows, Phantom Pain lamps. The intensity (1-4) is a first guess.
- Textures in the bundles next to unnamed packages are found (npc18, walker-gear backpack); Survive's female hair
  borrows The Phantom Pain's colour maps as the game does; avatar face decals that only carry normals no longer draw
  as a white film.
- Collision weight: more words map to concrete, metal, wood, and Survive's crystals to glass (all games; 1,190 TPP
  models moved off the 150 kg/m³ default).

Characters (built 2026-12-19, offline only). Survive's people and creatures on the spawn menu's **NPCs** page under
**Metal Gear Survive**, grouped as below (offline: all 145 build with no failures, `GAME=survive CATALOG=1
CATALOG_BUILD=all`). Titles are "name (the .parts or variation they come from)".
- **Survivors** (34): the player, built as the game builds it: a base skeleton with the player's infected left arm,
  clothes from four slots (body, legs, right arm, head gear) and the avatar editor's first face and hair. "Survivor,
  male" / "Survivor, female" wear set 0 without head gear and with hair; "Survivor, male, outfit 0" to "outfit 15" (and
  female) wear every slot's item of that number, gas masks and helmets included.
- **Base staff** (14): "Crew member, shirt / vest / coveralls / lab coat / jacket / hoodie / fatigues / combat gear
  (and backpack), male / female", each with a face and hair from Survive's face table (`SsdNpcFaceAndBodyData.lua`).
  Their alternative colour sets are material groups ("coat npc0_main0_def_v01" ...).
- **Story characters** (8): Masked soldier, Masked officer, Officer, Boy, Nurse, Police officer, Engineer, Seth.
- **Wanderers** (49): Wanderer (two models), Bomber, Dasher, Shell wanderer, Armored wanderer, Armored gunner, Pack
  wanderer, WCS wanderer, XOF wanderer, Seth, infected (and Mk II); plus "Wanderer, outfit 1" to "outfit 37", the other
  clothes the game puts on the common Wanderer.
- **Creatures** (4): Mimic, Spider, Siren camera, Gecko (with its gatling on the right arm and 4-tube missile pod on
  the left: whole .parts the game hangs at `CNP_WP_R` and `CNP_WP_L` in code, which `CharacterAttachments` joins by a
  rule of its own; the poison-gas launchers the same package has for each arm aren't hung). **Bosses** (3): Gluttony, Aerial, Lord of Dust (the kaiju:
  four 35 m segments joined head to tail, about 200 m long, as the game links them). **Machines** (3): Metal Gear REX, Metal Gear RAY, Shagohod.
- The Phantom Pain's characters Survive ships again (23 animals, Snake, Miller, the male avatar body, two staff bodies, a
  Soviet soldier) are listed only when The Phantom Pain isn't installed; otherwise its own mount lists them.
- Ragdolls (all games): anything whose size says it weighs more than 2 t now weighs up to 50 t (kaiju, bosses, Metal
  Gears; in The Phantom Pain only the whale, 2 t before), with light parts raised to a thirtieth of the heaviest so the
  joints hold (then scaled back to 50 t if that took it over). Characters taller than 8 m (the whale too) spawn standing
  still, colliding with boxes on their bones that move with them, playing their idle when they have one (else in their bind pose), and turn into their ragdoll on
  the first hit, instead of folding up as they spawn. The Bomber weighs 75 kg (its sac
  made it 2 t), the Mimic's bodies follow its shape (its scythe arms get bodies).

Animation (stage S3, built 2026-12-19, offline only). Survive's characters are baked with looping clips the same way
as The Phantom Pain's (`MotionCatalog`, `MotionLibrary`; no animation graph, no soldier behaviour), from the archive the
game pairs with each of them:
- **Survivors**, the player outfits and Miller: the Survive player's unarmed set (`SsdPlayer_layers.mtar`, snapnon):
  idle, walk, run, crouched idle, weapon-ready idle.
- **Base staff and story characters**: the base-camp crew's own archive (`Crew_layers.mtar`, the one
  `SsdCrewParameter` names): standing idle, walk, run.
- **Wanderers** (`Zombie_layers.mtar`): the wanderer idle, shuffle and run (enetzmb); the Dasher runs with the Skulls'
  sprint; the Shell wanderer and the infected Seth use the Shell's own archive (`ZombieShell_layers.mtar`) and walk
  with Volgin's heavy walk.
- **Soviet soldier and Diamond Dogs staff**: the rifle set from Survive's copy of The Phantom Pain's soldier archive
  (patrol idle and walk, run, crouched and standing ready idles). They stay plain NPCs, not MGSV soldiers.
- **Creatures, bosses and Metal Gears**, each on its own rig: the Lord of Dust (Kaiju_layers' standing idle on each of its four segments, and walk), Gluttony, Spider and
  Gecko (idle, walk, run), Mimic (idle, walk; S3c adds its buried lure), Aerial (two hovering loops; S3c bakes it and the Siren camera as stored, for flying), Siren camera, REX and Shagohod (idle; S3c adds REX's attack clips, and Shagohod's drive and launcher raise);
  S3c adds their attack clips (see "Attacks" below).
  RAY's archive (Ray_layers, 18 clips: three summon moves, six copies of each) has no loop, and each move ends far
  from where it starts, so its idle is one still pose: the last frame of its arrival (#0), crouched and settled, baked
  as a held frame (`MotionClipRef.HeldFrame`, `MotionLibrary.Hold`); S3c adds its roar (#2) as an attack.
- **Animals**: The Phantom Pain's dog, bear, goat and zebra sets, whose archives Survive ships at the same paths; its
  rats and birds get sets too. Without The Phantom Pain installed they act as its animals do (see "Animals"), silently: Survive's
  banks don't have their sounds. Checked offline only.
- The community clip dictionary names the player, wanderer, soldier and some kaiju clips; the creature, machine and crew
  clips are unnamed, so the catalogue names them by their stored hash ("0x…") and they were picked by loop flag, root
  travel and how much they move, then checked by posing them offline.
- Creatures whose clips aren't placed on the ground are lifted so their first frame stands on the floor
  (`CharacterPose.LiftAboveFloor`, creature rigs only; no Phantom Pain clip is moved by it). The exceptions are baked
  as stored (`MotionClipRef.AsAuthored`): the Mimic's buried clips (S3c), the body under the floor
  (`MotionRoles.Underground`), its ground grab (#16) included (lifted out of the ground, that clip stands the body
  upright on its tail); and every clip of the flyers (S3c, `FlyerProfiles`: Aerial and the Siren camera), the body
  about the model's origin, which their flyer holds in the air. Lifted one clip at a time, each by its own first frame,
  they had put the body at a different height in each (Aerial's pierce 5.5 m above its hover, the Siren's wing-beat
  0.3 m below its idle).
- Avatar faces (all games): the second bone-weight set of the avatar face models is used only where the first leaves
  weight over; mixed in, it put half of every face vertex on the waist, so the face tore as soon as a clip played.

Known gaps: the Wanderer models draw a black low-poly body over their clothes (one mesh group whose material the
mount colours wrong; it needs a look in s&box before anything hides it); the female player's face has no colour map
(grey); huge characters aren't moved
clear of the spawn point (the Lord of Dust is 58 m across and 200 m long); each of the Lord of Dust's segments falls on
its own when hit (the game links them in code, which the mount follows only for walking, S3c). Animation: RAY's idle is a still pose; the Bomber's sac
and the Shell's armour carry extra bones whose extension archives have no rig, so they stay at rest; Shagohod (6.7 m)
is under the 8 m line, but as a machine that drives (S3c) it collides with boxes on its bones (the Gecko, 4.2 m, walks
with a hull capped at 5 m); the creature clips' roles
(idle against walk) are our reading of unnamed clips.

Wanderer behaviour (stage S3b, built 2026-12-19, offline only; Survive's counterpart of the soldiers' stage 3b). The
Wanderers (all 49, Dasher, Shell and the infected Seth included) and the creatures that walk (Spider, Mimic, Gecko) spawn
as `SurviveWanderer` NPCs on the engine's NPC parts (navigation mesh, schedules), as the MGSV soldier does. The game
keeps its wanderers' behaviour in C++ (their parameter files only point at parts and archives), so the sight cones,
hearing ranges and weather rates are the game's and the rest is ours (`WandererProfiles`, research in
`docs/SURVIVE_RESEARCH.md`, section "Wanderer behaviour"):
- **Sight**: Survive's own `Soldier2ParameterTables.lua` has a wanderer ("zombie") sight set: 7 m (48x36 degrees),
  14 m and 31.5 m (80x60), no far cone. The Gecko sees by Survive's boss table (`BossParameterTables.lua`: 7 / 14 /
  30 m). Survive's tables are kept apart from the soldiers' (`WandererSettings`): Survive changed the night set and fog
  (x0.8 for soldiers and wanderers, x0.5 in the boss table). At night (`mgsv_ai_night 1`) each set shrinks by Survive's
  night-to-day ratios: 4.9 / 10.5 / 28 m and narrower. A notice meter fills by cone (4, 1 and 0.35 a second; crouching
  and keeping still slow it), slower than a soldier's.
- **Hearing**: the soldiers' footstep classes (crouch-walk 4.5 m, walk 5.5 m, run 9 m, sprint 15 m) and gunshots from
  the engine's stimulus bus (160 m), muted by rain and sandstorm as the table says. No listening for thrown props (a
  per-NPC physics poll, too dear for a crowd).
- **Calm**: stands 4 to 12 s, then shambles to a random point within 6 m of where it was put (a stand-in for the game's
  routes); after losing interest it drifts back there the same way. The Mimic doesn't wander: out of the ground it
  only stirs for what comes inside its middle cone or makes a noise, and it waits buried (S3c, see "Attacks").
- **Curious** (meter at 0.3, or a noise): turns toward it (there is no notice clip for wanderers), shambles over
  (hurries for a gunshot), stands swaying for 6 to 10 s (the wanderers' livelier idle, `enetzmb_s_idl_non_b`, as a new
  look-around clip; the Shell has none and keeps its idle), and loses interest. A spot it finds no path to it looks
  at from where it stands; someone it finds no path to it faces for a second before trying again.
- **Hunting** (meter full): goes for you at its run (2.5 m/s; the Dasher, which shambles like the others until then,
  sprints at 8.5 m/s) and stands facing you 1.5 m away. It hurries at the same pace to a gunshot or to where it lost you. Seeing or hearing you keeps it on you; 4 s without (2 s at night) sends it to where it last knew you
  were. Speeds are each set's clips' own root travel (walk 0.53 m/s, Shell 1.37, its 0.97 scaled with its longer legs, Spider 3, Mimic 0.75, Gecko 1.9 / 4.3).
- Each looks four times a second at its own moment, so a crowd doesn't scan on one frame, and its engine senses
  layer scans players only (not the other NPCs). The engine turns an NPC into its path only above 20 in/s, so a
  wanderer shambling at 21 turns itself below that. `mgsv_ai_debug 1` shows its
  mood, meter and cone, and the spot it is going to look at; `mgsv_ai_weather` applies to it too. It drops as a ragdoll
  when its life runs out (see "Health and weak points" below).

Known gaps (S3b): no reactions or limb loss (3d); the Metal Gears stay as they were; no lying wanderers that rise;
the wanderers don't alert each other (only the Siren camera does, S3c); each one carries a navigation agent and the
engine's senses layer (for gunshots), so a crowd of 40 or more has to be timed in s&box; meter rates, timers, the
wander radius and which sight the insects use are our tuning.

Attacks (stage S3c, built 2026-12-20, offline only; Survive's counterpart of the soldiers' stage 3c). The game picks
its wanderers' attacks in C++ (`SsdZombie*AnimationTrackPool.lua` lists only walk, run, turn and damage pieces), so
the clips and their timing are the game's and the numbers are ours (`WandererProfiles`, `BossProfiles`,
`SurviveAttack`). Each attack clip carries motion events whose "Normal" track marks a windup, an active window and a
recovery; the hit frames below come from those windows and from posing the clips offline. Damage is for the sandbox
player's 100 health (an MGSV soldier's round does 5):

Ranges are from its centre to yours. The human-sized wanderers close in to about 0.8 m and land a blow only within about 1.4 m; the moves that carry them in (charging blow, dash blow, slams) start further out and stop 0.7 m short of you.

| Who | Attack | Clip (archive #, frames) | Range | Hit | Damage | Cooldown |
|---|---|---|---|---|---|---|
| Wanderer (all common types) | swipe: arm up, flung across | Zombie_layers #462, 56 | 0-1 m | f44 | 10 | 1.4 s |
| | charging blow: runs 2.5 m in, arm comes down | `enetzmb_s_atk_blw_b`, 168 | 1.6-3 m | f51 | 14 | 3 s |
| | grab: lunges arms wide, holds on and bites | `enetzmb_s_atk_st_f`, 90, then `atk_lp` (loop) | 0-1 m | f56, then every 0.75 s for up to 3 s | 4 a bite | 5 s |
| Dasher | dash blow from its sprint (5 m) | `enetzmb_s_atk_blw_a`, 172 | 2-5.5 m | f50 | 18 | 3 s |
| | swipe | as the wanderer | | | 10 | |
| Shell, infected Seth | swipe | ZombieShell_layers #444 | 0-1 m | f44 | 12 | 1.4 s |
| | crystal sweep, low and wide (140 degrees) | ZombieShell_layers #356, 290 | 0-1.2 m | f140 | 25 | 4 s |
| | jump into a two-armed crystal slam, 2.2 m circle, throws you back | ZombieShell_layers #440, 300 | 1.2-2.7 m | f132 | 35 | 5 s |
| Bomber | swipe | as the wanderer | | | 10 | |
| | rears back, walks in, slams head and sac down (1.8 m circle, throws you back) | Zombie_layers #341, 420 | 0-1.5 m | f160 | 20 | 4 s |
| | blows up when hurt: 5 m, falling off to nothing at the edge, walls shield | none | | | 60 | |
| Spider | rears both front legs and slams them down | Spider_layers #39, 104 | 0-1.6 m | f50 | 8 | 1.5 s |
| | pounce: scuttles 2.3 m, hops up | Spider_layers #41, 46 | 2.5-4.5 m | f44 | 10 | 4 s |
| Mimic | buried only: ground grab, a tendril 2.2 m along the floor from its hole (40 degrees); holds on, biting every 0.8 s for up to 2.4 s | Mimic_layers #16, 25 | 0-2.3 m | f22 | 5 a bite | 6 s |
| | tail stab: whips its tail over its back into the floor 0.5-1.2 m in front | Mimic_layers #8, 69 | 0-1.7 m | f26 | 8 | 2.5 s |
| | leap, 6 m | Mimic_layers #2, 90 | 4-7 m | f72 | 12 | 8 s |
| Gecko | kick, either leg, 3.8 m, throws you back | Gecko_layers #0 / #68, 160 | 0-3.5 m | f30 | 30 | 3 s |
| | crouched charge, 7.3 m, throws you back | Gecko_layers #79, 132 | 6-12 m | f30, 50, 70 | 35 | 10 s |
| | gatling: 0.8 s spin-up, 15 rounds at 10 a second, from the barrel on its right arm | none (its idle) | 8-35 m | | 3 a round | 3 s |
| | missile pod: 1 s windup, 4 missiles 0.3 s apart from the left arm's tubes A-D, 22 m/s, homing 70 degrees a second, 3 m blast | none (its idle) | 12-45 m | | 30 at the centre | 14 s |
| Siren camera | unfolds (#0) and follows you 8 m off in its wing-beat hover (#12) with a red sight line on you; after 1.5 s, and every 5 s, every wanderer and creature within 40 m goes for you; 3-round bursts | SirenCamera_layers #0, #12 | 0-30 m | | 2 a round | 2 s |
| Gluttony | lunging bite, 60 degrees in front (walking, it is carried the clip's 6.5 m; as a statue it bites in place) | Gluttony_layers #37, 219 | 0-10 m | f78 | 45 | 6 s |
| | tail sweep, beside and behind, throws you back | Gluttony_layers #6, 220 | 0-8 m | f100, 140 | 30 | 8 s |
| Aerial | swoops down to 8 m and in to 9 m, then a tentacle pierce along a line 14 m ahead, its body pitched down to aim it | Aerial_layers #30, 60 | 0-13 m | f24 | 35 | 4 s |
| | frost breath: 1.5 s windup, 2.5 s in a 30-degree cone | none | 8-25 m | | 10 a second | 10 s |
| | icicles: 1 s windup, 3 from its mouth (`CNP_MOUTH`) 0.3 s apart, thrown 35 degrees down, 16 m/s, homing 60 degrees a second, 2 m burst | none (its hover) | 4-35 m | | 18 at the centre | 7 s |
| Lord of Dust | dust breath from the head: 2 s windup, 3 s in a 35-degree cone | none | 0-35 m | | 12 a second | 15 s |
| | stamp: 1 s warning, everyone within 10 m of any segment, throws you back | none | 0-10 m | | 25 | 8 s |
| Metal Gear REX | laser sweep from under the cockpit (`CNP_LAS`), swung 17 degrees right and 12 left by the clip, 0.5 m either side of the beam, up to 45 m | Rex_layers #1, 240 | 8-40 m | f50-190 | 40 a second | 12 s |
| | twin vulcans from the sides of its head (`CNP_bal_def_a`/`b`): 0.8 s windup, 20 rounds at 12 a second, taking turns | none (its idle) | 6-35 m | | 3 a round | 5 s |
| | rears up; 6 missiles 0.2 s apart from the leg pods (`CNP_mis_def_a`-`l`), lofted 30 degrees, 20 m/s, homing 45 degrees a second, 3 m blast | Rex_layers #3, 240 | 12-50 m | f90 | 12 at the centre | 14 s |
| | rears up higher; 8 missiles 0.15 s apart straight up from the cells on its back (`CNP_mis_def_p`-`w`), lofted 70 degrees, 18 m/s, homing 90 degrees a second, 4 m blast | Rex_layers #4, 250 | 15-60 m | f100 | 10 at the centre | 18 s |
| | stomp: 1.2 s warning, everyone within 8 m, throws you back | none | 0-8 m | | 30 | 7 s |
| | 4 missiles 0.3 s apart, two from each leg (tubes of ours on the thigh plates, left and right in turn): 1.2 s windup, lofted 45 degrees, 22 m/s, homing 60 degrees a second, 3.5 m blast | none (its idle) | 12-60 m | | 12 at the centre | 12 s |
| | landing shockwave: 1.2 s warning, everyone within 10 m, throws you back | none | 0-10 m | | 30 | 8 s |
| Shagohod | two machine guns at the front (`CNP_MZF_L`/`R`), fixed to fire ahead, as it drives: 0.6 s windup, 24 rounds at 14 a second, taking turns | none (its drive or idle) | 4-45 m | | 3 a round | 5 s |
| | jet ram: 1.2 s lining up with the jets lit (`CNP_JET_L`/`R`), then a charge at 30 m/s for up to 3 s at where you stood; its front (its width, 1.5 m ahead) hits each one once and throws them aside | its drive, faster | 15-70 m | on contact | 45 | 15 s |
| | launcher raise, standing (a taunt: hurts no one) | Shagohod_layers #0, 239 | 15-80 m | | 0 | 25 s |

- **How an attack runs** (`SurviveWanderer.Combat`, `WandererFightTask`): it runs at you and starts whichever attack
  is ready and in range on the way (each has its own cooldown, plus 0.3 s between any two), picked by weight; it turns
  to you through the windup and is committed after it, so stepping aside makes it miss. The blow lands at the hit
  frame on everyone hostile in its reach and arc with nothing solid in between, each once. A clip's root travel is left
  out by the baker, so the mover covers it over the clip's travel frames, stopping short of you. Between attacks it
  stands facing you about a step away (1.2 m; Shell and Bomber 1.4, Gecko 2.8).
- **Damage** goes to the target's `IDamageable` as the soldier's rounds do (`SurviveDamage`), tagged "melee"; a blow
  that throws you back is also tagged "explosion", which the sandbox player is pushed away by. Only the player's side
  is hurt (players, Diamond Dogs staff and other NPCs a wanderer is hostile to), never another wanderer or creature,
  and the Bomber's blast neither. Gunfire rounds, missile launches and the blast are heard by other NPCs like a gunshot.
- **A grab pins you** (`SurviveWanderer.Hold`, `GrabSettings`), much as the sandbox's barnacles hold their prey: the
  host keeps who is held, how far in front (where they were caught, 0.8 m up to the grab's reach) and the grab's
  longest hold, all synced, and the held player's own machine (their movement is simulated there) stops their walking,
  jumping and falling every physics tick and pulls them to that point in front of the grabber, at the height they were
  caught (no higher than the grabber's feet when caught mid-jump; 8 times the offset a second, at most 160 inches a
  second). Their look and their weapon are left alone, so
  they can shoot or hit the grabber, and any hurt makes it let go. Pressing Jump, Use or Attack 6 times
  (`mgsv_ai_grab_escape`, 0: no struggling free) breaks free: their machine counts the presses and tells the host,
  which lets go; the grabber then makes no attack for 1.5 s (`mgsv_ai_grab_stagger`) and no grab for 2.5 s. Both are
  the host's values. Every end of a hold goes through one release (`ReleaseHold`): held long enough, struggled free,
  hurt, the schedule ended, the victim dead or out of reach (teleported, respawned), the grabber disabled, removed or
  dropped as a ragdoll. The pin is only applied while the synced hold says so, so it needs no undoing, and the held
  machine also stops on its own a second past the grab's longest hold. An NPC victim (a Diamond Dogs soldier) is
  carried (`BaseNpc.StartCarry`, which lets go of its mover) and pulled to the same point by the host through its
  body's velocity, as the barnacles pull theirs, until the hold ends. `mgsv_ai_debug 1` logs each hold and why it ended.
- **Guns and launchers** (`SurviveGuns`, `MuzzlePoint`): a burst or a missile attack fires from muzzle points on the
  model's bones, taking turns, so the animation carries them. A weapon hung on the body is a chain of connection
  points: the Gecko's gatling (`gec0_rgun0`) and missile pod (`gec0_ltwo0`) are separate parts at its arms' `CNP_WP_R`
  and `CNP_WP_L`, and their muzzles are those points plus the part's own `CNP_MUZZLE_FLASH` (on the gatling's gun bone)
  and `CNP_MUZZLE_FLASH_A`-`D` (on the pod's root). The offsets are written into the profiles; the senses check
  recomputes each from the .fcnp and .fmdl files. With no muzzle points a round leaves from the front of the body
  about its eyes (a statue's: the front of its head). A missile (`SurviveMissile`, a host-only object with no model)
  leaves along its tube's way swung toward you and lofted 12 degrees, turns toward you at its homing rate, and bursts
  on the first solid thing it crosses, within a metre of you, or when its flight time is up; the burst is the Bomber's
  (`SurviveDamage.Blast`: falling off to nothing at the edge, walls shield, throws you back).
- **The Mimic waits buried** (`SurviveWanderer.Burrow`): it spawns playing its lure loop (Mimic_layers #3, 600 f),
  baked where the game puts it, the body upright under the floor and only the leafy top and its stalks showing (0.86 m
  up), with its box shrunk to the lure (0.9 m). Buried it sees nothing, doesn't move and doesn't stir for footsteps:
  the lure waits for someone to come close. Someone stepping within 2.3 m (across the ground, about level) is grabbed
  from under the floor: it turns unseen to face them and a tendril shoots 2.2 m along the floor from the hole (#16,
  25 f, baked where the game puts it, as the lure is; its end held while it holds on). Caught, they are pinned where
  the tendril caught them and bitten every 0.8 s until they struggle free, it is hurt or 2.4 s pass; caught or missed, it then flips up out of its hole (#4, 40 f) and
  pulls its tail out (#21, 34 f) and goes for them. Someone lingering within 3 m out of reach for 2 s, a gunshot within
  6 m, a Siren camera's alarm or a hit brings it out without grabbing (a hit also lets go of whoever it holds), facing
  what woke it, then it goes for whoever came close or hit it, or to look at the noise; a hit while buried, grabbing
  (or in the last 1.5 s of going under) brings it out rather than dropping it. The grab waits out its 6 s cooldown
  before the next one; buried again before then, it comes out for someone within 3 m as it did before it had a grab,
  and with attacks off (`mgsv_ai_attack 0`) footsteps within 6 m wake it too. Out of the ground it never plays the
  grab: close in it stabs its tail over its back into the floor in front (#8), further off it leaps (#2), standing
  facing you 1.2 m away between blows. Back home, calm and with nobody within 4.5 m, it burrows head first until
  nothing shows (#27, 150 f), the lure pushes up (#10, 52 f) and it waits again. `mgsv_ai_debug 1` shows "(buried)",
  "(grabbing)", "(emerging)" or "(burying)" after its mood. The ranges and the
  clips' roles are ours (the game's rules are C++; the clips are unnamed and were read from posed renders).
- **The Siren camera** is an NPC that doesn't walk (`WandererKind.Sentinel`): it sees by the wanderers' cones, turns
  to what it notices, and watches whoever it has seen (`WandererWatchSchedule`). It flies (`SurviveFlyer`, no
  navigation agent): 2.5-3.5 m above the ground (a new height for each leg), it patrols points within 8 m of where it was
  put at 1.5 m/s, pausing at each, in its wing-beat loop (#12; its idle #1, wings folded, only shows before it moves);
  curious, it drifts over to what it noticed; watching someone, it faces them and keeps 5.5-10.5 m from them (4.5 m/s),
  sounding its alarm and firing. Its box sits about its body. Shot, it drops as a ragdoll from where it flies.
- **The flyers** (`SurviveFlyer`, `FlyerProfiles`) hold the model's origin (the body) a hover height above whatever a
  ray down meets, and keep the body's reach above it under any ceiling a ray up meets (even if that brings the body
  low). They fly straight, never on the navigation mesh, sweeping a box as wide as the body (from half its reach below
  to most of its reach above) ahead for walls and NPCs, trying headings up to 135 degrees to either side, and giving up
  a leg stuck 3 s. They speed up and slow down smoothly (3 m/s2, curving into a new way), turn toward where they look
  (or fly), lean a little into their speed and bob (the Siren 0.12 m every 1.6 s, Aerial 0.6 m every 5 s). Where there
  is no room to fly about (floor to ceiling less than the body needs, or walls all round within half its patrol), a
  flyer hovers in place, turning only. `mgsv_ai_debug 1` shows its state, speed and hover height, and its patrol leg.
- **Aerial flies** (`SurviveFlyer` beside its `SurviveBoss`): 13 m tall as stored, its tentacles hanging 9 m below the
  body, it hovers 13.5-15 m up and circles 18 m out from where it was put at 5 m/s in its calm hover (#20). Seeing
  someone within 60 m, it circles them facing them in its busier hover (#5), where its frost breath and icicles reach;
  3 s after first seeing them, and about every 9 s after, it swoops at 9 m/s down to 8 m (the busier hover's tentacles
  just clear the ground) and in to 9 m from them, holding there until its pierce has played (or 6 s), pitching its body
  down (up to 40 degrees) so the tentacle, which shoots out 2 m below the body, points at them; then it climbs back.
- **The statues** (`SurviveBoss`, a component on the root with no collider or body, so each part still drops as its
  own ragdoll) look by distance, facing and a line-of-sight trace, not the wanderers' cones. A one-part statue plays
  its attack clip and turns slowly (25 degrees a second) toward whoever is nearest; the Lord of Dust plays none, since
  its four segments must keep playing one loop (idle or walk) to stay joined. It stops when its first part (the head) is down.
  Windups, breath cones and the stamp's reach are drawn as debug lines. A statue can also fire bursts and missiles
  (from muzzle points on its head part's bones; it keeps turning toward you until the last round, a faint line marks
  whom it aims at through the windup, and it aims at anyone in its arc at any height). A beam (REX's laser) shows a faint line where it will fall until a pair of hit frames begins, then burns along its muzzle's
  heading as the clip swings it until the pair ends, dipped to come down
  at the target's distance, hurting everyone within its width by the tenth of a second.
- **Metal Gear REX** is a support summon on the player's side in Survive, so its attacks are ours, built on its own
  clips (Rex_layers: the crouched head sweep #1 and the two rear-ups #3 and #4, each from and back to its idle stance)
  and its body's connection points (`rex0_main0_def.fcnp`: the laser, the two vulcans, the twelve leg-pod tubes and the
  eight cells on its back). It turns toward its target as a one-part statue does; each attack alone, all of it landing,
  leaves a player at 100 HP alive.
- **Shagohod drives** (`SurviveMover`, `MachineProfiles`): 22 m long and 8 m wide, far too big for the navigation mesh
  (baked for a 1 m agent), it drives itself in straight lines over open ground at 8 m/s. It sweeps a box as wide as
  its hull ahead of it (from 1.8 m up, so it drives over anything lower; people don't stop it, NPCs and walls do) and
  checks the ground there (no drop deeper than 3 m); when the way is shut it tries headings up to 180 degrees to
  either side and pivots, and stuck for 20 s it stops for good. It turns by itself, 25 degrees a second on the move and
  12 standing, follows the ground's height and stays level. It goes for the nearest one of the player's side it sees
  within 120 m, stops 25 m short and faces them, keeps driving (slower) through a burst and stands for its taunt; with
  no one in sight it drives 60 m legs within 150 m of where it was put, pausing between them. It plays its drive loop
  while it moves or pivots (a third of the clip's own speed at a cruise, faster in a ram), its idle when it stands.
  Put where there is no ground under it or no 30 m of open ground in any of eight directions, it stands as a statue
  (the boss turns it; no ram). Its attacks are ours (it is a summon on the player's side in Survive): its machine guns,
  a jet ram (its jets drawn as flickering debug flames back from `CNP_JET_L`/`R`, the points the game hangs its Jet
  effects on) and the launcher raise as a taunt. The ram hurts only the player's side; another monster in its way
  stops it. `mgsv_ai_debug 1` shows its state and speed, its wander leg and where a ram aims.
- **Gluttony and the Lord of Dust walk** (`SurviveMover` with `MachineProfile.Walks`): too big for the navigation mesh
  too, they go over open ground as the Shagohod drives (the same box traces ahead, ground following, detours, and a
  statue where there is no room or after 20 s stuck), but stand for each attack, and play their walk or run at the
  speed over the clip's own root travel, so the feet keep pace with the ground (`MachineProfile.Gaits`; the loop that
  plays is synced as `SurviveMover.Gait`).
  - Gluttony: walk #16 (6.0 m in 159 frames, 2.26 m/s), run #29 (5.5 m in 119, 2.77 m/s). It ambles at 1.8 m/s within
    60 m of where it was put, walks at whoever it sees within 60 m at 2.26 m/s and runs at one further than 25 m at
    4.2 m/s (the run at 1.5 times its speed), turning 40 degrees a second (30 standing), and stops 8 m short (its jaws
    are 7 m ahead of its middle). Its lunging bite carries it the clip's 6.5 m forward (the clip is baked in place; the
    mover covers the travel at the clip's own pace over the whole clip, steering a little at you until the bite).
  - Lord of Dust: the head segment walks (#3, 18.0 m in 579 frames, 1.87 m/s), wandering at 1.5 m/s within 300 m and
    going for whoever it sees within 150 m at 2.4 m/s; it stops 30 m short, breathes and stamps as before. It never turns
    on the spot, only as it walks, on a circle no tighter than 70 m (to turn round it creeps on at 0.75 m/s), so the
    segments behind never fold into it. The other three follow its trail (`SurviveChain`, on every machine): each hangs
    its front joint (`CNP_FRONT`, 2.27 m ahead of `SKL_109_SPINE`) on the back joint before it (`CNP_BACK`, 2.27 m behind
    `SKL_104_TAIL`), both where the animation has them now, and turns so its own back joint lies on the head's path a
    segment's length (about 49 m) behind. Simulated offline on an S-bend at walk frames 0 to 460, the joints meet within
    a millimetre on the level; in height they part by -1.6 to +2.6 m through the walk (+2.2 to +2.8 m in the idle, as
    the clips have them), and each segment's middle stays within 5 m of the head's path. A segment that drops (hit)
    leaves those behind it standing where they are, idling (taken off the moving root, removed with the character).
  - Both: they hurt only the player's side; their per-bone boxes follow the bones as the root moves; Gluttony drops as its
    ragdoll when its life runs out, the Lord of Dust can't be hurt (see "Health and weak points" below). `mgsv_ai_debug 1` shows the state and speed.
- **Shagohod's clips**: its archive holds summon clips only (Shagohod_layers: idle #3, its only loop, with the launcher
  raised; launcher raise #0; rampage runs #2 and #5; arrival and departure #1 and #4), so its drive is a stretch of the
  rampage run #5, frames 609-705 (the screws turning at speed, launcher down, the two ends 6 cm apart), baked as a loop
  (`MotionClipRef.RangeStart`/`RangeEnd`, `MotionLibrary.Cut`). Every one of its clips turns the root to the right of
  the model's front (65 degrees in the idle and the raise; the run weaves between 122 and 133), so it would drive and
  aim crabwise: each is turned back by its mean heading (`MotionClipRef.FaceForward`, `MotionLibrary.FaceForward`), and
  posed offline the body, the guns and the travel all point ahead (headings within 5 degrees in the drive, 0 in the rest).
- **Console variables**: `mgsv_ai_attack 0` turns every Survive attack off (they go for you and stand facing you, as
  in S3b), `mgsv_ai_attack_damage` scales the damage (1), `mgsv_ai_alarm_range` sets the Siren camera's reach (40 m).
  `mgsv_ai_debug 1` adds the attack under way (or the last one) to the overlay and draws each blow's reach.
- **New clips** baked for it: Shagohod's drive (`run`, a stretch of a longer clip) and launcher raise (`attack`), all three
  of its clips turned to face the front; the roles `attack`, `attack2`, `attack3` (REX), `lunge`, `slam`, `grab` and `alarm` (played once) and
  `grab_hold` (a loop), only in Survive's sets, and the Mimic's `lure` (a loop), `emerge`, `emerge_end`, `bury`,
  `lure_up` and `ground_grab` (played once, baked unlifted); the Bomber has its own set (`ssd_bomber`, the wanderer's clips plus its
  slam), and RAY a new one (`ssd_ray`: the held idle). The Phantom Pain's and Ground Zeroes' output is unchanged.

- **Creature sounds** (`CreatureSounds`, `CreatureSoundLoader`, `SoundLibrary`, `WwiseEventPlayer`, `MotionEvents`;
  notes in `docs/SURVIVE_AUDIO.md`). Survive's clips carry sound events at their frames (`.mtar` motion events, "sd"
  units): either a Wwise event id with the bone or locator it sounds at, or a named anim event (FOOT_GROUND_L,
  RATTLE_SUIT ...). They are read with the clip and baked beside it (frames past a cut clip's end dropped). The anim
  events go where the game sends them: a wanderer's through `SoundTppSoldier.lua` (FOOT_GROUND_L to `sfx_E_Fs_Grd_L`,
  by its soldier type), the rest through `setup.lua`'s registrations (FOOT_GROUND_L to `Ref_P_Fs_Ground_L`).
  - The banks: 147 packages under `/Assets/ssd/sound/asset/` (not the voice or music ones) are indexed when a creature is
    first heard, reading only each bank's tables and object hierarchy (about 4 MB, ~40 ms); a sound's audio is read
    from the archive when it is first wanted. Survive's Wwise version (118) splits a container across banks, each
    bank listing only its own children and switch cases: every bank's share is merged.
  - An event plays its play actions; random containers pick by weight (sequence ones in turn; "continuous" ones play
    their whole list, a footstep's heel and toe); switch containers follow the creature's values: its wanderer type
    (`soldier_type_switch`, `zmb_movement`: zmb4 for plain wanderers, zmb1 the Shell, zmb5 the Dasher, zmb2 the Bomber,
    or the model's own code), the walking or running step by its clip, soil underfoot; else the switch's default.
  - Each machine plays the events its own renderers pass (no network messages: the creature's animation already
    plays on every machine from its synced state; the Lord of Dust's segments, one model on one clip, post once), at
    the bone (its offset from the creature's root when posted, then moving with the creature), heard to 45 m for people-sized
    creatures and farther for big ones (Gecko 100 m, Gluttony and Aerial 150 m, the kaiju and Metal Gears 250 m), at
    most 24 creature sounds at once (4 per creature). Loops sound every pass; a clip's rate is followed.
  - Console variables: `survive_sounds 0` silences them, `survive_sounds_volume` (1), `survive_sounds_debug 1` logs
    each event a creature within 30 m posts (clip, frame, event, bone, sounds played). Event names show in that log
    only when an optional local list was present at build time (`Assets/dictionary/local/survive_wwnames.txt`, the
    wwiser-utils list for Survive, git-ignored).

Known gaps (S3c): no hit reactions (3d): a shot it lives through only stops its swing; a held player is pulled
to the grab point but neither turned to face the grabber nor shown a struggle prompt, and nothing plays on the player's
body; the Mimic's tendril holds still while it holds on (no hold loop is known), and
the emerge clip starts from the lure pose, so the tendril snaps back as it comes out; the Mimic
only goes back under at the spot it was put (where it can find a path to it), and something waking it while it burrows
cuts straight to the emerge clips; no Gecko poison gas, no summoned wanderers;
Aerial's breath still comes from the front of its model's bounds (well ahead of its mouth, and its icicles fly as the
same plain balls as missiles), its hanging tentacles pass through low ground and roofs as it swoops, and indoors under
a low ceiling it hovers with them through the floor; the flyers set their position (they don't push the player) and
their box doesn't turn with the pitch of a pierce; the Gecko fires its gatling and pod standing in its idle (no
firing clip is known), and the gatling's barrel doesn't spin; REX's vulcans fire with no clip and its missiles fly as the same plain balls; RAY's idle is a still pose; the tracers,
the missiles' flight and the statues' warnings are debug lines drawn on the host only (with mgsv_ai_debug, or with
survive_effects 0; their bursts, muzzle flashes, REX's laser and the Siren's sight line are now the game's effects; the
Aerial's icicles have no effect, so their flight and burst stay debug lines);
Shagohod's jets are debug lines too (drawn wherever the overlay shows), it drives level (no pitch or roll on slopes),
passes through anything lower than 1.8 m, moves by setting its position (it doesn't push the player; the ram's
knockback does), its drive loop is a slowing stretch of a run played at a third of its speed, and it pops between
the drive (launcher down) and the idle (raised) unless the taunt raises it first; it can't be hurt, as in the game;
Gluttony and the Lord of Dust walk level (no pitch on slopes) and set their position (they push the player only through
their bone boxes); the Lord of Dust's segments are placed on each machine from the head's movement (not synced), its
segments cut corners a little on bends (straight 49 m chords of a curved path), it can't turn to face anyone it has
walked past without circling, and its hanging joints still part in height through the walk as the clip has them; the
Bomber's head sac bursts but its body drops whole as a ragdoll, and it isn't spared by a stab in the back; no fence or barricade attacks (the in-place pounding
clips exist); every number above is our tuning (no data file carries them).

Health and weak points (built 2026-12-21, offline only). Survive's wanderers, creatures and bosses have the game's own
life and defence, from its `SsdNpcLevelParameters.param` (`SurviveVitals`; values and sources in
`docs/SURVIVE_RESEARCH.md`, "Health and weak points"): a plain wanderer 240 at level 1, the Dasher 480, the Bomber 720,
the armoured wanderers 600 with five times the defence, the Shell 960 and the infected Seth 6000 (their crystal arms
ten and fifty times as hard), the Spider 100, the Mimic and Siren camera 160, Gluttony and Aerial 20000 (three times
the defence). Life grows with `survive_npc_level` (1-99) as the game's does: 3% a level for wanderers, 5% for the
rest. The Gecko has no entry and gets a guessed 4000; the Lord of Dust, REX and the Shagohod have no life in the game
and can't be hurt. The sandbox's damage is scaled by `survive_damage_taken` (6: a rifle round does 96, three body hits
for a wanderer), and on Gluttony and Aerial also by `survive_boss_damage` (4: Gluttony takes about 156 rifle rounds on
the body rather than 625). Wanderers and the Gecko are shot on hitboxes built from their ragdoll bodies, as the soldiers
are (`SurviveHitboxes`): the head is weak (x1.5, `survive_weak_damage`), and the glowing crystals on a wanderer's head
and back, the Bomber's head sac and the Gecko's head are very weak (x2, `survive_very_weak_damage`); the crystals are
found in each model's own glowing meshes, so every wanderer type's sit where its model has them. The creatures with
no weak point (the Spider, the Mimic, the Siren camera) are shot on their box as a whole, as before. A hit it lives
through stops its attack and turns it on whoever fired. The Bomber goes off from its head sac (the bone the game plays
its "EXP_Head" on), which bursts: the sac's meshes are split into a body group of their own and hidden on every
machine, in the ragdoll too. Gluttony's head and Aerial's four glowing dome quarters (from their `.tgt` files) are
weak points found by where a hit lands on their bone boxes; at no life a boss stops, dissolves and drops as its
ragdoll. Not done: limb and part life (breaking a Shell's arm, Aerial's films over its weak points), hit reactions.

Player weapons (stage S5, built 2026-12-21, offline only). Survive's hand-held weapons are spawnable from the spawn
menu's Weapons page under the `mgsurvive` mount, each also a model on the Props page under `weapons/<group>/` built from
its own `.parts` (with its form variation dressing it). 94 in all, read from the game's equipment and weapon tables
(`SsdEquipParameters`, `SsdWeaponParameters`, `SsdDamageParameter`; the numbers are written into
`Code/Formats/SurviveWeaponTable.cs` by a generator kept outside the repository, values and inferences in
`docs/SURVIVE_RESEARCH.md`, "S5 Weapons"): 14 one-handed, 11 two-handed, 11 spears, 8 hammers, 6 bows, 32 guns
(handguns, assault rifles, shotguns, sniper rifles, submachine guns, a grenade launcher and four missile launchers),
6 throwables and 6 placed items, including the downloadable weapons the table leaves out (the Flame, Stun and Frost
Blades, Glaives and Jet Hammers, the Jet Axe, the Crossline Bow). Names are the game's own, read from its production lang files
when the mount loads (86 named; the rest, mostly the launchers and submachine guns, named from their ids).
- **Melee** (`SurviveMelee`): the primary button swings the game's three-blow combo, the secondary held charges and let
  go brings down the charged strike. Each blow lands a moment after the click (0.12 s with a blade or spear,
  0.15 s with a bat or two-handed axe, 0.2 s with a hammer) and the next can follow after 0.4, 0.53 and 0.7 s, at the
  move's speed (`survive_melee_speed` scales it); a click during a blow is kept for the next. This is the mount's own
  timing: the game's third-person clips wind up for 0.3-2.7 s before each blow. A blow does the
  weapon's attack × the move's damage rate (a Rusty Machete 82, 98, 107 and 139 charged), reaching as far as the arm
  and the weapon and the move's length, with the move's hit radius around the aim. Blows go through hitboxes, so a
  head or crystal multiplies them as it does bullets, and they are tagged by their kind (`ssd_melee` plus slash,
  strike, thrust or their element), not "melee", so a blade kills an MGSV soldier rather than tiring him. The game's
  swing, hit and charge sounds play (by the weapon's class, damage kind and material), with the weapon's recoil
  sound on a wall and its own swing and charged-strike effects; the Flame Blade's flame burns while it's held.
- **Bows** (`SurviveBow`, `SurviveProjectile`): held, the primary button draws over the draw clip's length; let go,
  the arrow flies with the game's arrow model at its shell's 90 m/s and falls, for the bow's attack × the arrow's
  share (a Composite Bow 178); one loosed early is slower and weaker. It sticks where it lands in the world for 10 s.
  Arrows come from a shared reserve (`ammo/survive_arrows.ammo`); only the normal arrow is offered.
- **Guns** (`SurviveGun`): the game's rate, trigger, magazine and reload rate, its wobble as the engine's spread, and
  its round's damage falling off with distance as its bullet row says (an AM D114 handgun 244 a round, half of it
  past 76 m). Shotguns fire 8 pellets sharing the shot's damage. The grenade launcher and missile launchers fire their shell as a round in flight
  that bursts with the game's blast radius; the slingshot's stone only knocks. Each plays the game's player fire and
  reload sounds and its own muzzle flash; the secondary button raises it toward the eye (a sniper rifle zooms 4x).
  Guns of one ammunition share a reserve (`ammo/survive_<kind>.ammo`).
- **Throwables and placed items**: the MGSV support weapon with Survive's numbers: the grenade (3 s fuse, 5 m, 2600),
  the Molotov and petrol bomb (bursting where they land for the whole of the burning the game's hit starts), the lure
  and Kuban crystal (heard where they land), the chemical light, C-4 (set off with the secondary button), the D-mine
  and net mine, and the decoys.
- **Damage**: the game's numbers over `survive_damage_taken`, which Survive's creatures multiply back, so a blow takes
  the game's life points off a wanderer (before weak points and defence).
- **First person** (`SurviveArmsLoader`, `SurviveArms`, `SurviveFirstPerson`, `SurviveGrip`; built 2026-12-21, grips reworked and
  the melee blows remade fast and wide 2026-12-22, the new blows not yet seen in s&box): the survivor's own arms hold the weapon: the avatar's base body, bare arm and
  first outfit's sleeve, cut down to the arms as Snake's are (`survive_arms` picks male, the default, female, or none
  for the weapon alone). The melee classes and the bow are animated in code for a first-person view (the game's own
  clips are third-person, made for a camera behind the body): each clip is keyframes of the weapon's grip in view,
  eased between, with the arms reaching it by two-bone IK (the right hand on the grip, the left on a two-handed
  weapon's own `left_hand` point or the bow's grip, the elbows out and down, the wrists bent and twisted least, each
  elbow carried smoothly into the next clip, the elbows kept out of the view, the weapon's edge rolled to ease the
  wrists, the rolls and elbow swings chosen over each whole clip so the hands never flip between frames). Every hand
  that holds a handle closes a fist round it: the handle through the fist across the palm, as a hand grips (no more
  than about 17° off the knuckles' line), the fingers curled until they lie on it without passing into it, the thumb
  over them; one handle size per class, the bow's riser through the left fist. Melee
  keeps the arms up to the shoulder, so an elbow in the view shows an arm, not a cut end. The
  swung weapons (one-handed, two-handed, hammers) move as s&box's own first-person crowbar does (`SurviveFpMotion`):
  its rest, draw, three swings and their hits are read from the installed s&box when the arms load, not kept in the
  mount, and the survivor's arms follow them. The weapon rests low and upright at the right; a swing flicks up, cuts
  down through the middle and out of the view, and comes up again from below; one that will land stops on what it
  strikes and recoils. Heavier weapons play them slower, with the left hand below the right. Where the sandbox's
  crowbar isn't there (another game) the mount's own keyed swings play instead. The spear points at the crosshair at rest, with its charge held and all through its thrusts: one
  from the hip, one from over the shoulder, then a sweep across the view, each straight back to rest; its charged strike is a lunge from over the
  shoulder. The bow stands upright in the left hand at the
  left; drawing raises it at arm's length (about 27 in out), canted with its top to the left so the riser stays left
  of the crosshair, while the right hand takes the string (the arrow appears on it then) and pulls it to under the
  chin; the arrow runs past the riser's right side to its head by the crosshair. The release springs the hand open
  off the string, out through the lower right, with a small kick of the bow. The nocked arrow and the string's nock
  (its bone, the bow's model built with its bones) follow the right hand back.
  Guns play the player gun clips Survive ships again from The Phantom Pain (the slingshot its own) through Snake's
  arms pipeline: the aim, the shot and the reload fitted to the reload time, raised to the eye by moving the arms.
  A reload keeps the gun in view (the arms follow 15% of the gun's drop to the chest; the revolver's as it is), a
  heavy handgun's kick is held back, a bolt or pump worked by the right hand leaves the gun in the left (as Snake's
  first-person gun does), and launchers rest lower and further right, clear of the crosshair.
  Each arms model is built the first time a weapon of its kind or gun family is taken out; if it can't be, the weapon
  shows alone, swung, drawn and kicked by its own procedural motion timed from the game's clips. A light sway either way.

Known gaps (player weapons): first person: the guns' moving parts and magazines stay still, the holster clip isn't
played (switching is instant), the Jet Axe's left hand is 20 in from its grip, a two-handed weapon's head rests
above the view, the arrow passes every bow's riser the same 2.4 in off its middle (a gap beside the slimmer risers),
throwables show no arms, and only the first outfit's sleeve is worn; no third-person swing clips (the body's hold is
the sandbox's nearest); one combo and the charged strike (no dash, step, roll or
falling attacks, no element switch in the swing sound); weapon durability and level are in the table but not used;
special arrows and ammunition aren't selectable; the throwables' bursts play The Phantom Pain's effects (unseen with
the Survive mount alone), the lures don't lure the wanderers, the net mine and shock decoy don't stun; no scope
overlays; burst fire fires single shots.

Known gaps (sounds): only the creatures' own animation sounds: no weapon, impact, explosion, ambience or music
sounds, no voice lines (the effects post their own few sounds; the "fx" motion events are read past, not played); footsteps
always sound as soil (the ground's material isn't read); a continuous container's sounds play together rather than one
after another; two events the Shell's walk posts are in no bank (the game plays nothing there either), and three play
only Wwise's synthesised sources (nothing); 6-channel Vorbis isn't folded to mono (none of the creatures' sounds is).

- **Particle effects** (`FoxEffect`, `FoxEffectLibrary`, `SurviveEffects`; `VfxFile`, `VfxEffect`, `VfxPlayback`,
  `VfxCatalog`, `DdsCells`; notes in `docs/SURVIVE_EFFECTS.md`). A .vfx is a graph of nodes: shapes (sprites, ground
  planes, point lights, model debris, trails ...) fed by emitters, lives, materials and value nodes (constants, colours,
  randoms, keyframe curves, sums and products, spreads, velocities, drag) for each particle's position, size, rotation,
  colour and texture cell. The files store no property names or layouts; the layouts of all 95 node classes were
  worked out from the data, and every effect of Survive and The Phantom Pain reads to its last byte. An effect is played
  by working out its emission and every particle's values on the main thread each frame; s&box particle effects only
  draw them, shared by every effect playing (made once per scene, not per effect): one sprite renderer per texture
  cell (flipbooks are cut into cells without decoding them, and a particle moves to the next cell's renderer as it
  plays), one light renderer for point lights, one model renderer per debris model. Sprites face the camera; planes
  are placed by their pivot and turned by their own rotation (a sight line or beam lies along its length). Glowing
  materials draw additive, the rest alpha-blended (lit for the game's light-influenced smoke), all softened where they
  meet the ground; the liquids' normal maps are drawn white through their alpha, tinted by the particle's colour. When
  an effect would have more particles than its cap, each shape gets a fair share. Its Wwise events play at its
  position from the creature banks. Shown:
  - a wanderer, Dasher or Mimic hit: the game's hit splash where the blow or round landed, facing back along it, and
    its dissolve as it drops (`fx_ssd_chrzomhit04_s0`, `fx_ssd_chrzomdst01_s0`);
  - the Bomber's blast (`fx_ssd_expbomzom02_s5`, with its explosion sound);
  - the Lord of Dust's breath, black smoke and sparks from its mouth down at whoever it is for, for as long as it breathes,
    and its stamp at each segment (`fx_ssd_smkchrkijbrt03_m1`, `fx_ssd_chrkijfotsmk02_m1`); Gluttony's bite and tail sweep
    (`fx_ssd_chrbossmk05_s4`, `fx_ssd_chrbosatk02_s5`), each as the boss's own `.parts` file names it;
  - muzzle flashes on every round of the Gecko's gatling, the Siren camera, REX's vulcans and Shagohod's guns
    (`fx_ssd_mzfgg01_s0`) and every launch of the Gecko's and REX's missiles (`fx_ssd_mzfmsl01_s1`); the bursts of the
    Gecko's missiles (`fx_ssd_expmsl01_s4`) and REX's (`fx_ssd_exprexmsl01_s2`);
  - REX's laser along the beam while it burns, swept with its head (`fx_ssd_mchrexplscan01_l1`);
  - the Siren camera's red sight line from its eye to whoever it watches, as long as the distance between them
    (`fx_tpp_weplgtlinred01_s0`, its "Range" input).

  A moment the host decides is broadcast once (unreliably, host only, and only for these effects' names) with where it
  happened and each machine plays it itself; the sight line follows the synced watching state and target; nothing is
  networked and a dedicated server makes no particles.
  `survive_effects 0` turns them off (the debug lines come back), `survive_effects_debug 1` logs each effect started with
  what it leaves out, `survive_effects_max` caps the particles of all effects together (1500; 160 per effect), and
  `survive_effects_volume` sets their sounds' volume.

Known gaps (effects): what most value nodes mean was worked out from the data, not from the game's code (see the notes:
sizes, rotations, the luminance of glowing materials and the frame rate are best guesses); trails, ribbons, decals,
lens flares, spot lights, 2D sprites, heat haze (distortion) and camera shakes are left out (each one noted, never an
error); the receive inputs a game script would pass in (a colour, a size) take their defaults, except the sight line's
range; a flipbook played over a long life shows every n-th of at most 16 cells and a random pick picks among the first
16, and a material's flipbook rate isn't used (its cells play over the particle's life); non-square cells are drawn
square; the order a plane's three rotation angles apply in and a sprite's pivot are unconfirmed (sprites are drawn
centred); a level-of-detail emitter plays at its nearest level; particles farther than 40 m from their effect aren't
drawn, sprites larger than 25 m and planes longer than 100 m are clamped; the Aerial's icicles have no effect (the
game's ice attack effects aren't hooked); an effect's first play loads it on a
worker and is missed if it isn't ready within 3 s (creatures load theirs as they spawn), and its sounds are missed the
first time their audio is still decoding; the Gluttony's and Lord of Dust's footsteps raise no dust, and no effect is
attached by .parts EffectDescriptions yet (they are read, see the VFX probe); the hit effect is the same for every
weapon and body part.
