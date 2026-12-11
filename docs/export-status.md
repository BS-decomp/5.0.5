

### E1 notes and divergences

- `.splitN` chunk indices in this APK are **0-based** (`name.split0`, `name.split1`, ...),
  not 1-based as the plan text assumed. The tool accepts a 0 or 1 base but requires the
  same base for every group and contiguous indices; a gap or a mixed base is a hard
  failure (exit 2), never a truncated file. Verified: 87 groups, 407 parts, every group
  starts at `split0`, no gaps, and the sum of part sizes equals the merged size for all 87.
- `sharedassets2.assets` has **28** parts, so the 21 in the file-size table was wrong.
  28 chunks of 1 MiB merge to 28 937 968 bytes, matching the zip central directory sum.
- The TEA implementation follows the specification in the issue exactly and worked on the
  first variant, with no trial and error: 32-round TEA decrypt, `sum` starts at
  `0xC6EF3720`, `delta` `0x9E3779B9`, data words read big-endian (`>II`), key words used as
  `k2,k3` in the first half-round and `k0,k1` in the second - which is exactly what the
  3.7.0 literals `3,4,1,2` (1-based indices) meant. Result: `MZ`, `PE\0\0` at
  `e_lfanew` = 128, `BSJB` at 0x10DA9C, PE32 optional header; `file` reports
  `PE32 executable (DLL) ... Mono/.Net assembly, 3 sections`.
- Padding byte 8, plaintext length 2 176 000 = (2 176 032 - 24) - 8.
- The encrypted original is kept next to the decrypted file as
  `Assembly-CSharp.dll.enc` (2 176 032 bytes, sha256 `2ff506e1...feed5a`, tail `<J3Tech>`),
  so the ground truth inside `recovered/` is never lost. `recovered/` is not in git.
- Accept/reject behaviour was exercised: the first run rejected all 87 groups because the
  1-based assumption did not hold (`incomplete split groups (87)`), which is the intended
  loud failure. A missing part or a duplicated index raises the same exit 2.

### E0 repository structure and APK baseline (verified)

Organization convention, from `BS-decomp/.github` → `profile/README.md` (fetched
2026-12-08 via raw.githubusercontent.com): every version repository carries
`client/` (recovered Unity project), `original/` (reference material from the original
release), `tools/` (scripts and editor tools), `docs/` (technical notes), and, where
present, `AGENTS.md` with working rules in Russian. Repository names follow the game
version. The profile README contains no other structural requirement: no naming rules for
files inside `tools/` or `docs/`, no required docs set, no manifest format.

Reference implementation `BS-decomp/3.7.0` (read through the GitHub API, nothing cloned or
copied) matches this: `.gitignore`, `LICENSE`, `README.md`, `client/` (`Assets/`,
`Packages/`, `ProjectSettings/`), `docs/` (11 notes including `export-status.md`),
`original/apk/` with the APK committed (`com.rexetstudio.blockstrike-608.apk`,
65 315 106 bytes, plain git object, no Git LFS), `tools/` (Python + PowerShell recovery
scripts), and an extra `java/` directory that the convention does not mention. 3.7.0 has no
`AGENTS.md` and no `.gitattributes`.

Divergences found in this repository before the fix:

- `AGENTS.md` was missing (profile README lists it, 3.7.0 also lacks it).
- `README.md` was a thin stub: no "open the project" section, no `AGENTS.md` in the layout
  table, and it claimed the APK was not committed. fixed: README now documents the target
  editor 2021.3.45f2, how to open `client/`, the full layout, and the rights paragraph.
- `.gitignore` ignored `original/apk/*.apk`, so the ground truth was absent from the
  repository, while 3.7.0 commits its APK. fixed: the rule is gone; the APK is committed.
- `original/README.md` said "not committed yet". fixed: it now states the file is
  committed and why.
- Two directories exist here that the convention does not name: `exports/` (generated
  manifests, currently `manifest.json`, 116 823 bytes) and `recovered/` (unpacked APK
  tree, git-ignored). Kept: `exports/manifest.json` is the input for every later step and
  is reproducible from the APK, so it belongs in the repository; `recovered/` stays local.
  Deviation noted, not a violation of the documented layout.

Resulting top level: `AGENTS.md`, `README.md`, `LICENSE`, `.gitignore`, `client/`,
`docs/`, `exports/`, `original/`, `tools/`, `recovered/` (ignored), `tools-binaries/`
(ignored payloads).

APK, verified with `sha256sum` and `stat -c %s` in `original/apk/` before committing:

| check | value |
|---|---|
| size | 60 396 548 bytes |
| sha256 | `5139107c39a18757185d34d4e5aab62fa1e9545bc96190f55096e632144d6e23` |
| zip entries | 838 (`exports/manifest.json`) |
| Git limits | 50 MiB soft warning, 100 MiB hard reject per file — 57.6 MiB passes |

### E2: AssetRipper 2.0.0 export, counts vs inventory

Tool: AssetRipper `2.0.0`, asset `AssetRipper_linux_x64.tar.xz` (30 834 604 bytes,
sha256 `6f5d4352d36795b944243eb3ec790ec37dbca6d6756e52605bc8616e042d384e`, matches the
GitHub release digest), binary `tools-binaries/AssetRipper/AssetRipper.GUI.Free`,
reported version `AssetRipper.GUI.Web 2.0.0+1ac666f47d8e9dedf96afb0b914c70d7656151ea`.

2.0.0 ships only the web GUI: `--help` lists GUI options and no `--input`/`--output`, so the
export was driven over HTTP on `127.0.0.1:18999` (`POST /LoadFolder`, then
`POST /Export/UnityProject` with `Path=...`). No restart, no partial run: the log ends with
`Finished post-export` and the export directory is 243 144 639 bytes / 264 MB on disk,
10 322 files. Input `recovered/5.0.5/assets/bin/Data`, output
`recovered/5.0.5/ripper-export/ExportedProject`, 2026-12-08T04:50:26Z →
2026-12-08T04:51:40Z (74 s), 394 collections, 0 unparsed asset files.

Export modes left at defaults: `ShaderExportMode: Dummy`, `SpriteExportMode: Yaml`,
`ImageExportFormat: Png`, `ScriptExportMode: Hybrid`.

Counting rule (`tools/count_export.py`): files are classified by content, not by name —
`Mesh:`/`Sprite:` headers in the `.asset` YAML and importer type in the `.meta`
(`TextureImporter`, `AudioImporter`, `TrueTypeFontImporter`, `TextScriptImporter`,
`MonoImporter`). The rough `find` counts were wrong in three places: PNG-only textures,
`.lua/.json/.bytes` counted as TextAssets, and `.unity` counted against 71 instead of 72.

AssetRipper's own parse log matches the WS-2 inventory exactly before export: Mesh 3586,
Texture2D 337, Sprite 7, Shader 66, Material 148, AudioClip 29, Font 5, TextAsset 20,
MonoScript 799 assets / 796 unique names.

| metric | expected | actual | delta | cause |
|---|---|---|---|---|
| scenes | 71 | 72 | +1 | boot scene from `mainData` (see below) |
| meshes | 3586 | 3573 | −13 | 13 built-in meshes in `unity default resources` |
| textures | 337 | 286 | −51 | 45 built-in + 2 built-in-extra sprites + 4 `Font Texture` inside Roboto TTFs |
| sprites | 7 | 5 | −2 | built-in `UISprite`, `Background` |
| shaders | 66 | 44 | −22 | 18 built-in (`unity default resources`) + 4 (`unity_builtin_extra`) |
| materials | 148 | 141 | −7 | 6 built-in/embedded + 1 real loss (`Default-Diffuse`) |
| audio | 29 | 29 | 0 | 17 mp3 + 12 wav |
| fonts | 5 | 4 | −1 | built-in `Arial` |
| textassets | 20 | 20 | 0 | — |
| monoscript names | 796 | 681 | −115 | 109 DLL-backed types + 6 name-shadowed |

Built-in collections behind the deficits: `unity default resources` (84 assets: Texture2D
45, Shader 18, Mesh 13, Material 2 — `Font Material`, `Sprites-Default` — Font 1 (Arial),
MonoBehaviour 1, MonoScript 4; stamped `4.6.4p4` while the game is `4.7.2f1`),
`unity_builtin_extra` (4 shaders: `Normal-VertexLit`, `Normal-Diffuse`, `UI-Default`,
`UI-DefaultFont`), and bundle `0000000000000000f000000000000000` (2 Texture2D + 2 Sprite:
`UISprite`, `Background`).

One real loss: material `Default-Diffuse` (`sharedassets50.assets`, pathID 2, built-in
shader `Normal-Diffuse`). The log shows `Exporting 'Default-Diffuse'` (3245/4344), but no
`.mat` exists on disk and no error was logged. Everything else missing is a built-in or
embedded object that AssetRipper does not write as a project asset.

The 115 missing MonoScript names are not losses either: 109 are declared in plugin DLLs
(UnityEngine.UI, DOTween, …) and have no C# source anywhere in the APK, and 6 shadow a
same-named `.cs` (`AssemblyInfo`, `BetterList`, `CircularBuffer`, `HttpResponseMessage`,
`LeanClassPool`, `TaskCompletionSource`). All 223 script GUIDs referenced by the exported
scenes/prefabs/assets resolve to an exported `.cs`; the 460 unused `.cs.meta` come from
the hybrid script export.

#### Scenes: why 72, and what the 72nd file is

The export contains 72 `.unity` files and `ProjectSettings/EditorBuildSettings.asset` lists
72 entries. Entry 0 is `Assets/Levels/tkfg7ti6jozMcw==.unity` — the boot scene, which is
serialized inside `mainData` and has no `level*` file in `Data/`. Entries 1..71 map 1:1 and
in order to `level0`..`level70` (`level0` → `u1#m6g==`, `level1` → `ulXv8A==` (largest:
7740 YAML documents, 1998 GameObjects), `level70` → `Hot Knife/v1#1pfaHhI#H`). So the
inventory figure of 71 is the number of `level*` files, not the number of scenes: the game
has 72. Full mapping in `exports/ripper.json` → `level_map`.

Names are opaque/base64-like and contain `=`, `#`, `+`; they decode to binary, not text.
Folder names still carry the game mode (`Levels`, `Maps/BunnyHop`, `Maps/DeathRun`,
`Maps/MiniGames`, …). Conclusion for issue No. 2: there is no separate encryption layer over
the scene list — the obfuscation is in the asset file names themselves, and the build order
is intact. No decryption was attempted in this stage.

#### Shaders: 44 exported, 38 of them placeholders

44 exported shaders = 66 game shaders − 22 built-in. Of the 44, only 6 carry real
fixed-function text: `Mobile-Lightmap-Unlit`, `Mobile-Particle-Add`,
`Mobile-Particle-Alpha-VertexLit`, `Mobile-Particle-Alpha`,
`Particles Additive Culled`, `TextureSimple`. The other 38 (all of
`Assets/Resources/shaders/Unlit - *`, `MADFINGER-*`, `WFX_S*`, `pb_*`,
`Mobile-VertexLit*`, `DiffuseVertexColor`, `Unlit-Alpha`, `UnlitSolidColor`, `Shader.shader`)
are `DummyShaderTextExporter` stubs with no shader code.

This is the main WS-6 risk: those shaders exist in the APK only as compiled bytecode, and
AssetRipper cannot decompile shader programs. Recovering them needs a separate path —
decompiling the shader blobs from the bundles or substituting equivalent shaders by name.

## E3 — импорт в client/ и компиляция 2021.3.45f2

- Импортирована копия `recovered/5.0.5/ripper-export/ExportedProject` (10 305 файлов,
  5 020 `.meta`, 256 МиБ) в `client/`; `ProjectVersion.txt` переведён с `4.7.2f1`
  на `2021.3.45f2 (88f88f591b2e)` до первого запуска.
- Апгрейд/импорт: 2026-12-08 15:34–15:37, один проход (`-batchmode -quit`), затем
  отдельные прогоны компиляции (см. `docs/unity2021-port.md`, §4).
- Без libssl1.1 (Debian 13 → OpenSSL 3) Unity падает на Bee: `No usable version of
  libssl was found`, exit 134. Рабочий запуск — с
  `LD_LIBRARY_PATH=/home/vlal/libssl11/root/usr/lib/x86_64-linux-gnu`; система не менялась.
- Профиль скриптинга: Mono, `apiCompatibilityLevel: 3` (.NET Framework), `allowUnsafeCode: 0`.
- **`grep -c "error CS"` = 0** (лог `docs/logs/compile-final-20261208-1601.log`,
  0 строк `Scripts have compiler errors`, финал `Exiting batchmode successfully now!`,
  `Library/ScriptAssemblies/Assembly-CSharp.dll` 2 049 536 байт). Предупреждений 512 — не ошибки.
- Динамика: 815 → 1071 (подключение `ugui`/`androidjni` открыло следующий слой) →
  483 → 36 → 0. Триаж по категориям (a) артефакт / (b) удалённый API / (c) нет данных —
  в `docs/unity2021-port.md`.
- Ни один скрипт, компонент, коллайдер, GUID или `.meta` не удалён ради ошибки;
  игровая логика не переписывалась.

## E9 — восстановление геометрии static batch в локальном пространстве (verified)

При проверке сцен в Unity выяснилось, что старый экспорт оставлял batch/world-space
позиции мешей вместе с исходными Transform. Это повторно применяло трансформацию и
разбрасывало геометрию. Исправление сделано в Editor tool
`StaticBatchGeometryRecovery505`: позиция преобразуется полным `worldToLocalMatrix`,
сохраняются UV2/индексы/материалы, очищаются поля batch, ссылки сцен указывают на
восстановленные ассеты. Имена mesh-объектов теперь совпадают с именами `Renderer-*.asset`.

Команды, выполненные в Unity 2021.3.45f2 на изолированной копии актуальной ветки:

```text
Unity -batchmode -nographics -quit -projectPath client
  -executeMethod BSRecovery.StaticBatchGeometryRecovery505.RecoverAllHeadless
  -> 70 сцен, 6144 renderers, 374684 vertices, 0 errors

Unity -batchmode -nographics -quit -projectPath client
  -executeMethod BSRecovery.StaticBatchGeometryRecovery505.ValidateAllHeadless
  -> 70 сцен validated, 6144 renderers, 374684 vertices, 0 errors
```

Полный JSON-отчёт второй команды: `exports/geometry-recovery-20261211.json`.
Геометрическая проверка не доказывает совпадение освещения или изображения с APK;
освещение вынесено в [issue #3](https://github.com/BS-decomp/5.0.5/issues/3).

## E10 — корректный lightmap ST после восстановления static-batch геометрии (verified)

Проверка нескольких восстановленных UV2 напрямую в combined mesh обнаружила
двойное преобразование атласа. Для Dust / `Building` (renderer 1869) исходный APK ST
описывает rectangle `(0.4272461, 0.8530273)`–`(0.5493164, 0.9750977)`, а сохранённые
UV2 уже находятся внутри этих atlas bounds. Старый runtime binder повторно применял ST
и семплировал неправильный участок lightmap. Вдобавок он работал только из `Awake`,
так что Scene View вне Play Mode не получал binding.

Исправление:

- `LightmapBinding.Entry.atlasUvEncoded` помечает записи, у которых source mesh лежит в
  `Assets/RecoveredGeometry/`;
- binder использует identity ST для таких мешей и исходный APK ST для неизменённых
  mesh-ассетов;
- `[ExecuteAlways]` + отложенный Editor apply дают Scene View тот же runtime binding;
- генератор не пересохраняет сцены, когда ссылка binder уже актуальна.

Отчёт повторной проверки Unity 2021.3.45f2:

```text
Unity -batchmode -nographics -quit -projectPath client
  -executeMethod BSRecovery.LightmapBinderTool.HeadlessVerify
  -> scenes=70, atlases=70/70, renderers=5165, found=5165,
     missing=0, indexBad=0, offsetBad=0, atlasUvBad=0,
     runtimeIndexBad=0, runtimeOffsetBad=0, ok=True
```

Распределение: 4 553 atlas-encoded recovered renderers используют identity ST;
612 untouched renderers сохраняют исходный APK ST. Подтверждена логика восстановления
биндинга, но pixel parity с оригинальным APK остаётся `unknown` до визуального сравнения
в собранной Android-игре.

## E10 visual review (manual, verified by owner)

После открытия актуального проекта в Unity 2021.3.45f2 владелец просмотрел Scene View
и подтвердил, что освещение/тени сцены выглядят хорошо. Это подтверждает работу
editor preview после E10. Сравнение кадров с оригинальным APK и проверка в собранной
Android-игре не выполнялись; pixel parity остаётся `unknown`.

## E11 — offline gameplay startup triage (probable; fix not yet runtime-verified)

Unity's persistent diagnostic log records a normal boot through `Logo` into `MainTutorial`
at 2026-12-11 14:31. `GameManager.Awake()` did not report a missing room, but
`GameManager.Start()` then failed inside `PhotonNetwork.Instantiate` at
`NetworkingPeer.DoInstantiate`, reading the instantiate event's timestamp field. The
same log later records a separate editor run that started directly in `MainTutorial`;
that run had a null Photon room and produced `GetGameMode`/`GenerateEncryptKey`
exceptions. These are two distinct cases: the direct-scene errors do not establish that
Photon's offline room creation is broken.

The legacy Photon sources contain an in-memory offline room, but the first workaround
only substituted the absent timestamp. A fresh normal tutorial boot at 14:45 then passed
that read and failed at the next required field, view ID (key 7), proving that the offline
instantiate has multiple missing event fields. The offline branch now bypasses the
serialized Photon event and clones the local Resources prefab directly, assigning the
allocated `PhotonView` IDs and instantiation data. Online instantiation retains the original
Photon event path. This is a probable fix based on the observed failure; the new local path
has not yet been reproduced successfully or verified in a player build. The separate
direct-scene test still needs a room/bootstrap before gameplay `Awake` callbacks.

Evidence command:

```text
tail -n 160 "$HOME/.config/unity3d/byvlal/vlalStrike 5.0.5/bs505-diag.log"
-> Logo -> MainTutorial; NetworkingPeer.DoInstantiate / GameManager.Start NullReferenceException
-> after timestamp fallback: missing view ID field (key 7) at NetworkingPeer.DoInstantiate
-> later direct MainTutorial editor start; GetGameMode and GenerateEncryptKey null-room exceptions
```

## E12 — persistent offline account profile (probable; runtime not yet verified)

`AccountManager.Awake` now creates a device-local profile the first time the game starts:
it generates an ID and a `Player` + five-digit nickname, stores them under
`BS505.OfflineAccountId` and `BS505.OfflineAccountName` in Unity `PlayerPrefs`, and reuses
them on later launches. The local profile sets `AccountManager.isConnect`, so `mAccount`
skips Google Sign-In; tutorial and offline-server entry assign the same nickname and ID to
the local Photon player. Offline account edits and match-stat updates stay in local account
data. HTTP calls, reports, workshop uploads, purchases, and online Photon actions are blocked for
this profile so its generated ID is not treated as a real server account.

This source change has passed `git diff --check` only. It has not yet been imported,
compiled, or exercised in Unity; persistence and the full menu flow remain `unknown` until
a fresh run verifies the same nickname/ID after restart and starts tutorial/offline play.
