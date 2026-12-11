# Lightmap binding, 5.0.5 recovery (stage E8)

Status: **textures, decode and graphics API are verified; the lightmap *binding*
is blocked by Unity 2021 itself.** Everything below is measured on the server
(Unity 2021.3.45f2, `-batchmode`), with the log or report file named for every
number.

## 1. What the APK says

| item | value | confidence | source |
|---|---|---|---|
| colour space | Gamma (`m_ActiveColorSpace: 0`) | verified | `LightmapSettings.m_BakedColorSpace = 0` in all 70 baked scenes (raw level bytes); RGB24 8-bit lightmaps; AssetRipper and the 2021 upgrader agree |
| lightmap mode | NonDirectional, one atlas per scene | verified | `m_LightmapsMode: 0`, exactly one `LightmapFar-0` per baked scene |
| atlas size/format | 1024x1024, RGB24, 11 mip levels, readable, no alpha | verified | `Texture2D` decode of `assets/bin/Data`, `completeImageSize 4194303` |
| far lightmap index | `254` = far slot 0; `255` = no lightmap | verified | 70 scenes, 517 renderers at 254, 7408 at 255 |
| ambient light | `(0.2, 0.2, 0.2, 1)`, skybox none | verified | `mainData` class 104, exact 88-byte decode; every scene's own `RenderSettings` matches the client with 0 diffs |
| fog | off by default (`fog: false`, colour 0.5, mode 3, density 0.01) | verified | same decode; per-scene values in `exports/lighting-audit.json` → `scenes[]` |
| shadows | `QualitySettings` single level "Normal": pixelLightCount 0, shadows 0, shadowDistance 40, lodBias 0.3, particleRaycastBudget 4 | verified | `mainData` class 47, exact 84-byte decode, 0 diffs vs client |
| GraphicsSettings (class 30) | 28 bytes, layout unpublished | unknown | cannot be named from the APK; the client file is an AssetRipper template |

Total manifest: 71 scenes (70 with one lightmap, 1 without), 5165 renderers,
70 lightmap entries, 69 unique PNG files (`50Traps` and `BoxRoad` share one
atlas, both scenes reference the same GUID).

## 2. Where Unity 2021 keeps the binding

In 2021 a `MeshRenderer` no longer serialises `m_LightmapIndex` /
`m_LightmapTilingOffset`; the scene only carries a reference:

```
m_LightingDataAsset: {fileID: 112000000, guid: ...}
```

and the per-renderer index/ST lives inside `LightingDataAsset` (class 1120),
together with the atlas list. The APK's own numbers stay authoritative and are
kept in `tools/lightmaps/manifest.json` (see `tools/build_lightmap_manifest.py`).

## 3. Binding method (in-editor tool)

`client/Assets/Editor/BSRecovery/LightingTool.cs`

Menu: `Tools/BS Recovery/Lightmaps/`
* `Import Textures` → `LightmapImport.Apply` + `Verify`
* `Author LightingData (all scenes)` → one `LightingData.asset` next to each scene
* `Verify (all scenes)` → `exports/lightmap-verify.json`
* `Revert` → clears the references, deletes the generated assets, restores `.meta`

Headless: `-executeMethod BSRecovery.LightingTool.HeadlessImport|HeadlessApplyAll|HeadlessVerify|HeadlessRevert`
(env `BS_E8_LIMIT` / `BS_E8_SCENE` limit the run).

Texture import (`exports/lightmap-import.json`): 69 textures, **0 failures**,
`Uncompressed`, sRGB on, mipmaps per APK, clamp, no NPOT rescale, no platform
override, readable. Two bugs were found and fixed on the way: platform
overrides were cleared *after* the settings were assigned (which silently
restored `Compressed`), and the 69/70 mismatch is only deduplication
(`50Traps` + `BoxRoad` share one PNG).

### Why the asset is generated as text

The class has no managed fields: `[E8A] fields=0`,
`isScriptableObject=False`, `Activator.CreateInstance -> null`,
`ScriptableObject.CreateInstance -> null`,
`CreateAsset threw ArgumentNullException` (`docs/logs/e8-authdiag2.log`, rc=5).
`SerializedObject` exposes only `m_Scene`. The field set therefore comes from the
type tree Unity itself wrote into a baked asset
(`docs/logs/e8-baketpl3.log`):

```
m_Scene, m_Lightmaps[ {m_Lightmap, m_DirLightmap, m_ShadowMask} ],
m_AOTextures, m_LightmapsCacheFiles, m_LightProbes, m_LightmapsMode,
m_BakedAmbientProbeInLinear{sh[0..26]},
m_LightmappedRendererData[ {uvMesh, terrainDynamicUVST, terrainChunkDynamicUVST,
  lightmapIndex, lightmapIndexDynamic, lightmapST, lightmapSTDynamic,
  explicitProbeSetHash{bytes[0..15]}} ],
m_LightmappedRendererDataIDs[ {targetObject, targetPrefab} ],
m_BakedLightOcclusion, m_EnlightenSceneMapping
```

The tool writes exactly these keys as YAML (class 1120) and the editor imports
it: the file loads, `m_Lightmaps` is parsed and the texture resolves to the APK
PNG. But the runtime rejects it:

```
isValid=False
msg='Lighting data asset is incompatible with the current Unity version.
     Please use Generate Lighting to rebuild the lighting data.
     Realtime Global Illumination cannot be used until the lighting data is rebuilt.'
docs/logs/e8-probe-lda.log
```

### Container and version: tested and ruled out

The "text has no version stamp" hypothesis was checked directly and is wrong.
`AssetDatabase.ImportAsset` alone already turns the generated text file into
Unity's own binary SerializedFile: 14384 bytes, head
`0000000000000000...16000000...2e9d0000`, string table with the full
`LightingDataAsset` type tree and the `2021.3.45f2` stamp. `isValid` stays
`False` (`docs/logs/e8-diag7.log`, `e8-diag13.log`).

Ruled out by measurement, on a scene with a genuine bake for comparison
(genuine: 18416 bytes, `isValid=True`, 2 sub-objects `LightingDataAsset` +
`LightProbes` localId `25800002`, name `LightingData`):

* `EditorSettings.serializationMode = ForceBinary` +
  `ForceReserializeAssets(ReserializeAssetsAndMetadata)` + `SaveAssets`:
  file already binary, byte-identical size and head, `isValid=False`.
  Mode restored to `ForceText` afterwards (`docs/logs/e8-diag7.log`).
* `m_LightmapsMode` 0 vs 1 — no change (`e8-diag9.log`).
* non-zero `m_BakedAmbientProbeInLinear` (`sh[0..2]`) — no change (`e8-diag9.log`).
* explicit `m_Name: LightingData` — no change (`e8-diag9.log`).
* `.meta mainObjectFileID` 0 -> 112000000 (as on a baked asset) — no change
  (`e8-diag12.log`).
* `m_LightProbes` PPtr to the baked probes asset, and a self-contained
  multi-document file with its own `LightProbes` object (20232 bytes, 3
  objects, probes strings present) — no change (`e8-diag13.log`).

Type-tree diff against the genuine asset: identical field names, the genuine
one additionally carries the embedded `LightProbes` / `LightProbeData` /
`ProbeSetTetrahedralization` / `LightProbeOcclusion` blocks. Adding them to the
YAML changed nothing.

### serializedVersion: checked, applied, not the discriminator

A text reference asset cannot be produced for class 1120: with
`serializationMode=ForceText` a bake still writes a binary file (18416 bytes,
head `0000...`) and `ForceReserializeAssets` on a copy leaves it binary too
(18404 bytes). The class is force-binary, so its `serializedVersion` directives
are not observable in any YAML file.

They are observable through their effect. Our generator writes zero
`serializedVersion` directives (measured: `svCount=0` on the generated text),
i.e. Unity reads the object as version 1. Adding `serializedVersion: v` at the
root for v=1..12 makes the imported asset grow from 14384 to 14736 bytes for
v>=2 and stay exactly at 14736 for v=2..12. The delta is 352 bytes = 22
renderers x 16 bytes, i.e. the versioned `explicitProbeSetHash` layout is
parsed only from v>=2. So the directive is read and applied, not ignored, and
12 is the top of any plausible version range for this class.

Result over those variants (`docs/logs/e8-ref2b.log`): 37 variants
(root v1..12, root+nested v1..12, `m_EnlightenDataVersion` 0..12) —
`isValid=False` in all of them, message unchanged, and no
"serializedVersion newer than supported" warning anywhere in the log.

We also supplied the value fields our generator never wrote, which a genuine
bake has: `m_EnlightenSceneMapping` (empty maps), `m_EnlightenSceneMappingRendererIDs`,
`m_EnlightenData`, `m_EnlightenDataVersion` 0..8, `m_Lights`/`m_LightBakingOutputs`,
`m_BakedReflectionProbe*` arrays. 14 further variants, all `isValid=False`
(`docs/logs/e8-ref3.log`). The lights struct does get stored (file grows
14384 -> 14420), so the fields are accepted.

### Control experiment: same data, our container still rejected

Owner-approved tie-breaker: bake a throwaway scene (`Assets/_E8Ctrl`, deleted
after the run), keep the honest asset, then feed **our** generator the same
data — same texture, same lightmap index, same scale/offset, same renderer —
and put our asset in its place (`docs/logs/e8-ctrl1.log`).

| | honest bake | our generator, same data |
|---|---|---|
| size | 18416 | 12368 |
| sha256 (first 16 hex) | `29af5c0a3e57964e` | `284db69c19480891` |
| `isValid` | **True** | **False** |
| lightmaps read | 1 | 1 |
| texture | `Lightmap-0_comp_light.exr` | the same one |
| renderer | id 1044219200, index 0, ST (0.9523577, 0.9523577, -0.00386254, -0.00386254) | identical values written |

Values are identical and the lightmap list still parses (`lightmaps=1`, the
texture resolves), yet the verdict is False. So the generator does not lose
values — it loses structure: the bake-internal part (embedded `LightProbes`
object, Enlighten data, light outputs) that only the baker writes.

Decision: stop authoring `LightingDataAsset`; bind the recovered atlases at
runtime instead (next section).

## 3b. Runtime binding (chosen route)

Editor side — `Assets/Editor/BSRecovery/LightmapBinderTool.cs`, menu items
`Tools/BS Recovery/Lightmaps/Build Runtime Binding`,
`... (selected scene)`, `... Verify Runtime Binding`; the same code paths are
reachable headless (`HeadlessBuildAll`, `HeadlessBuildOne`, `HeadlessVerify`).
Source of truth is `tools/lightmaps/manifest.json` and its `lightmapsMode`,
never guesses. For every scene with lightmaps it:

* resolves each manifest renderer through `GlobalObjectId.targetObjectId` and
  stores a stable hierarchy path (`Root/Child/Leaf`, `[n]` for same-named
  siblings), the renderer type, `lightmapIndex` and `lightmapScaleOffset`;
* writes `LightmapBinding.asset` next to the scene, holding the atlas textures
  in slot order — those texture references are what puts the atlases into the
  build;
* adds exactly one `LightmapBinder` object to the scene and saves it through
  `EditorSceneManager`; no existing component, scene object or GUID is touched.

Runtime side — `Assets/Binding/LightmapBinder.cs` (`Awake`, i.e. before the
first frame) sets `LightmapSettings.lightmapsMode` and
`LightmapSettings.lightmaps` from the asset, resolves each stored path and
assigns `lightmapIndex` / `lightmapScaleOffset`. With no binding it returns
immediately and logs nothing. One log line per scene:
`[LightmapBinder] <scene> atlases= renderers= applied= missing= badIndex= mismatched=0`.

Numbers, fresh sessions:

* build: `scenes=70 atlases=70 renderers=5165 errors=0`
  (`docs/logs/e8-bind-all.log`);
* verify: 70 scenes with a binding, atlases 70/70, `found=5165/5165`,
  `missing=0`, `indexBad=0`, `offsetBad=0`, `ok=True`
  (`exports/lightmap-bind-verify.json`, `docs/logs/e8-bind-verify2.log`);
* runtime code path executed on two real scenes: `ulXv8A==` 22/22 and
  `Maps/Others/Office/uFbn7N6M` 178/178 applied, `missing=0`, atlas =
  `LightmapFar-0.png` from the APK (`docs/logs/e8-bind-runtime-test.log`);
* Android: `-buildTarget Android`, `apis=OpenGLES3`, `gles3Only=True`, vulkan
  absent, 46 shaders / 328 passes / 0 errors, `error CS` 0
  (`exports/e8-pipeline.json`, `docs/logs/e8-bind-android-audit.log`).

Left open: whether the engine renders these atlases exactly as 5.x did — the
visual check is WS-11.

### Renderer mapping is already proven

`LightingTool.Verify` in a fresh session (`docs/logs/e8-verify-all.log`)
finds **5165 of 5165** manifest renderers in their scenes by
`GlobalObjectId.targetObjectId` (`found=5165 missing=0`), and every scene opens
with the manifest lightmap count expected. So only the asset write is missing,
not the data or the addressing.

Current state of the scenes: 0 of 70 atlases bound, `indexBad=5165` — the
truthful "before the blocker" number.

## 4. Decode convention, with numbers

Convention the shader must see, all verified by measurement:

* atlas pixels are gamma-encoded sRGB and must **not** be converted: sRGB on,
  uncompressed, no platform override, no POT rescale;
* PNG origin is top-left, texture rows are bottom-up: texel
  `(x, y)` in PNG = `(x, height - 1 - y)` in the texture;
* sampling is `tex2Dlod(level 0)` straight from the imported asset.

`LightmapProbe` samples 4 texels per atlas on the GPU and on the CPU and the same
texels are read from the source PNG by Pillow (`tools/sample_lightmaps.py`).
Result over all 69 atlases (`exports/lightmap-probe.json`,
`tools/compare_lightmap_probe.py`):

```
textures 69, max CPU diff 0, max GPU diff 0, Unity-PNG vs Pillow 0, failures 0
```

Examples (texel `[1,1]`, `[512,256]`, `[1023,1023]`, `[700,300]`, RGBA):

| scene | PNG (Pillow) | shader (GPU) | CPU |
|---|---|---|---|
| ShootingRange | 82,90,102 · 84,91,103 · 87,94,106 · 84,91,103 | same | same |
| Dust | 94,102,113 · 58,60,64 · 107,113,121 · 76,81,89 | same | same |
| ulXv8A== | 84,91,100 · … | same | same |

Before the import fix the same measurement showed 2–5/255 (Dust `[94,102,113]`
vs `[91,99,108]`), because the textures were still DXT-compressed; that is what
proved the fix.

## 5. Graphics API (Android)

`LightingPipeline.ApplyGraphicsApi` →
`PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, { OpenGLES3 })`;
`client/ProjectSettings/ProjectSettings.asset` now contains

```
  - m_BuildTarget: AndroidPlayer
    m_APIs: 0b000000        # OpenGLES3 only
    m_Automatic: 0          # not automatic
```

no Vulkan entry, `m_ActiveColorSpace: 0` (Gamma), `AndroidTargetArchitectures: 1`
(ARMv7 — unchanged, but the owner's phone is arm64-only, so a device build needs
arm64 as well).

Android validation (`-buildTarget Android`, `docs/logs/e8-android-audit.log`,
`exports/e8-pipeline.json`):

```
api      buildTarget=Android apis=[OpenGLES3] useDefault=False vulkanPresent=False
shaders  46 shaders, 145 materials, 328 passes, errors=0
errors   error CS = 0, Shader error = 0
ok       True
```

## 6. Per-scene table

`lightmaps` = atlases declared by the APK scene, `renderers` = renderers with a
bound lightmap in the manifest.

| scene | lightmaps | renderers |
|---|---|---|
| u1#m6g==.unity | 0 | 0 |
| ulXv8A==.unity | 1 | 22 |
| Maps/Tutorials/MainTutorial/ulHo6+mcmYbQf8WI.unity | 1 | 20 |
| Maps/Tutorials/ShootingRange/pFju6smAg46CRMWK#1Q=.unity | 1 | 67 |
| Maps/Others/Dust/s0Xy8Q==.unity | 1 | 144 |
| Maps/Others/Aim/tlns.unity | 1 | 6 |
| Maps/Others/3000/xACxtQ==.unity | 1 | 4 |
| Maps/Others/Office/uFbn7N6M.unity | 1 | 178 |
| Maps/Others/Snow/pF7u8g==.unity | 1 | 12 |
| Maps/Others/Rast/pVHy8Q==.unity | 1 | 17 |
| Maps/Others/Nauts/uVH08c4=.unity | 1 | 97 |
| Maps/DeathRun/Jacuda/vVHi8NmI.unity | 1 | 27 |
| Maps/DeathRun/Firati/sVnz5MmA.unity | 1 | 30 |
| Maps/DeathRun/Grade/sELg4dg=.unity | 1 | 37 |
| Maps/Hunter/Military Range/ulnt7MmIn5CCRMWK#1Q=.unity | 1 | 34 |
| Maps/Hunter/Hill/v1nt6Q==.unity | 1 | 43 |
| Maps/Others/Tecaza/o1Xi5MeI.unity | 1 | 71 |
| Maps/Others/100HP/xgCxze0=.unity | 1 | 6 |
| Maps/DeathRun/Ciald/tFng6dk=.unity | 1 | 39 |
| Maps/Others/Dust 2x2/s0Xy8Z3blds=.unity | 1 | 76 |
| Maps/Zombie/Battleforce/tVH18dGMi4bQdcE=.unity | 1 | 43 |
| Maps/DeathRun/Long/u1#v4g==.unity | 1 | 49 |
| Maps/Others/Pool/p1#u6Q==.unity | 1 | 41 |
| Maps/Others/Villa/oVnt6dw=.unity | 1 | 93 |
| Maps/BunnyHop/Trainer/o0Lg7NOMnw==.unity | 1 | 77 |
| Maps/BunnyHop/Speed/pEDk4Nk=.unity | 1 | 79 |
| Maps/Others/Skyline/pFv46dSHiA==.unity | 1 | 102 |
| Maps/BunnyHop/Fall/sVHt6Q==.unity | 1 | 77 |
| Maps/BunnyHop/Eazy/slH7#A==.unity | 1 | 107 |
| Maps/HungerGames/Pyramids/p0nz5NCAiZo=.unity | 1 | 178 |
| Maps/HungerGames/Coliseum/tF#t7M6MmIQ=.unity | 1 | 145 |
| Maps/BunnyHop/Stronger/pETz6tOOiJs=.unity | 1 | 98 |
| Maps/DeathRun/Stander/pETg69mMnw==.unity | 1 | 52 |
| Maps/BunnyHop/Jumpout/vUXs9dKcmQ==.unity | 1 | 114 |
| Maps/Others/Turbine/o0Xz59SHiA==.unity | 1 | 74 |
| Maps/Others/Compact/tF#s9dyKmQ==.unity | 1 | 26 |
| Maps/Others/Upload/okDt6tyN.unity | 1 | 23 |
| Maps/DeathRun/Fractal/sULg5smIgQ==.unity | 1 | 73 |
| Maps/Others/India/vl7l7Nw=.unity | 1 | 19 |
| Maps/HungerGames/Labyrinth/u1Hj#M+Ag53K.unity | 1 | 200 |
| Maps/Hunter/Rise/pVny4A==.unity | 1 | 51 |
| Maps/Others/Dust 2/s0Xy8Z3b.unity | 1 | 98 |
| Maps/Others/Apache/tkDg5tWM.unity | 1 | 31 |
| Maps/BunnyHop/Harder/v1Hz4dib.unity | 1 | 210 |
| Maps/DeathRun/Journey/vV#099OMlA==.unity | 1 | 94 |
| Maps/MiniGames/Football/Skyfield/pFv449SMgY0=.unity | 1 | 4 |
| Maps/Others/Harage/v1Hz5NqM.unity | 1 | 221 |
| Maps/MiniGames/Football/Sunshine/sV#u8d+IgYU=.unity | 1 | 2 |
| Maps/Others/Storage/pETu99yOiA==.unity | 1 | 27 |
| Maps/Zombie/Playground/p1zg#NqbgpzMcg==.unity | 1 | 153 |
| Maps/BunnyHop/Better/tVX18dib.unity | 1 | 178 |
| Maps/Surf/Jet/vVX1.unity | 1 | 75 |
| Maps/Others/Casta/tFHy8dw=.unity | 1 | 42 |
| Maps/Surf/Deep/s1Xk9Q==.unity | 1 | 35 |
| Maps/Others/Lenstown/u1Xv9smGmoc=.unity | 1 | 9 |
| Maps/Others/District/s1ny8c+Ajp0=.unity | 1 | 150 |
| Maps/BunnyHop/Various/oVHz7NKcng==.unity | 1 | 202 |
| Maps/MiniGames/50Traps/wgDV99yZng==.unity | 1 | 305 |
| Maps/DeathRun/Simple/pFns9dGM.unity | 1 | 121 |
| Maps/MiniGames/BoxRoad/tV#519KIiQ==.unity | 1 | 0 |
| Maps/MiniGames/Spleef/pEDt4NiP.unity | 1 | 1 |
| Maps/MiniGames/Push/p0Xy7Q==.unity | 1 | 1 |
| Maps/Others/Range/pVHv4tg=.unity | 1 | 58 |
| Maps/Others/Gravity/sELg89SdlA==.unity | 1 | 72 |
| Maps/Zombie/Upland/okDt5NON.unity | 1 | 44 |
| Maps/Zombie/Escape/skPi5M2M.unity | 1 | 54 |
| Maps/Others/Sector/pFXi8dKb.unity | 1 | 187 |
| Maps/Others/Carnage/tFHz69yOiA==.unity | 1 | 30 |
| Maps/MiniGames/BlockParty/tVzu5ta5jJvWbw==.unity | 1 | 2 |
| Maps/Meeting/ulXk8dSHig==.unity | 1 | 57 |
| Maps/MiniGames/Hot Knife/v1#1pfaHhI#H.unity | 1 | 51 |

## 7. Unknown / open

* `LightingDataAsset` cannot be authored by the editor (control experiment in
  §3), so binding goes through `LightmapBinding` + `LightmapBinder` (§3b); the
  engine never sees a `LightingDataAsset` for these scenes.
* Renderers whose APK `lightmapIndex` is 255 stay unbound by design.
* `BoxRoad` has one lightmap but 0 manifest renderers (the atlas is shared with
  `50Traps`); its renderers stay unbound.
* GraphicsSettings (class 30) is undecodable, so lightmap stripping/encoding
  settings come from the 2021 defaults.
* 7408 APK renderers carry `lightmapIndex 255` (no lightmap) and must stay
  unbound; with 2021's `-1`/`65535` sentinel, an index check must treat
  `< 0`, `255` and `65535` as "not lightmapped".
* The colour-space byte offset inside the 216-byte 4.7 `PlayerSettings` object is
  not pinned; the value is confirmed by three independent sources instead.

## Geometry/lightmap UV interaction (verified, 2026-12-11)

The initial runtime binding copied every APK `lightmapScaleOffset` unchanged. After
static-batch geometry recovery, that was wrong for recovered batch meshes: their UV2
already contains the atlas-space coordinates. Reapplying the original ST transforms the
atlas rectangle a second time and samples the wrong part of the lightmap.

Direct sample from Dust's combined mesh (`Building`, renderer 1869): APK ST is
`(0.1220703, 0.1220703, 0.4272461, 0.8530273)`, giving atlas bounds
`(0.4272461, 0.8530273)`–`(0.5493164, 0.9750977)`. The preserved UV2 bounds for its
submeshes are already within that rectangle (`0.4297–0.5474`, `0.8555–0.9736`). This
confirms UV2 carries the atlas placement for the recovered mesh; renderer ST must be
identity. The original APK ST remains in the manifest and binding asset for provenance.

`LightmapBinding.Entry.atlasUvEncoded` now records whether a renderer uses one of the
recovered meshes under `Assets/RecoveredGeometry/`. Runtime/editor binding applies
identity ST for those entries and original APK ST for untouched meshes. The distinction
matters: 4,553 of 5,165 lightmapped renderers use recovered geometry, while 612 use
untouched meshes. `LightmapBinder` also applies the binding when opening a scene in
Edit Mode, after hierarchy loading, so Scene View can preview the same atlases. It still
uses the same `Apply()` path in Play Mode.

Updated verification reopens all 70 scenes, calls the binder's `Apply()` and checks the
live renderer index/ST as well as atlas references, hierarchy mapping and the per-entry
UV classification. Verified report: `atlasUvBad=0`, `runtimeIndexBad=0`,
`runtimeOffsetBad=0`; see `exports/lightmap-bind-verify.json`.
Pixel parity against the original APK is still unknown until scene renders are compared.

## Scene View visual check (manual, 2026-12-11)

The project owner inspected the Unity Scene View after the editor-time binder was
enabled and confirmed the recovered map appearance was good. This verifies that the
Scene View is no longer missing the recovered baked lighting. It is not a pixel-by-pixel
comparison with the original APK; that comparison remains open.
