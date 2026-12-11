# E3 — импорт экспорта и компиляция в Unity 2021.3.45f2

Дата: 2026-12-08. Ветка `feature/export-5.0.5`, база `9954c52`.
Целевой редактор: `2021.3.45f2` (`88f88f591b2e`), модули Android/Windows/Linux, Mono.

## 1. Вход и импорт

- Источник: `recovered/5.0.5/ripper-export/ExportedProject` — 10 305 файлов,
  5 020 `.meta`, 256 МиБ (сырая выгрузка E2 не изменялась).
- Скопировано `rsync -a` в `client/` (`Assets`, `ProjectSettings`, `Packages`),
  `client/README.md` сохранён.
- `ProjectVersion.txt` до импорта: `m_EditorVersion: 4.7.2f1` (без revision-строки).
  Выставлено одним проходом: `2021.3.45f2` + `2021.3.45f2 (88f88f591b2e)`.
- Место/память перед стартом: 789 ГиБ свободно на `/`, available 5,4 ГиБ — порог
  (≥60 ГиБ, ≥3 ГиБ) пройден.
- После финального прогона: `client/Library` 491 МиБ, `client/Assets` 258 МиБ,
  свободно 788 ГиБ, available 3,3 ГиБ.

## 2. Окружение: libssl1.1 (иначе апгрейд не стартует)

Первый прогон (лог `docs/logs/upgrade-20261208-1534.log`) умер на шаге сборки
скриптов:

```
##### Output
No usable version of libssl was found
Aborted
*** Tundra build failed (6.87 seconds), 103 items updated, 121 evaluated
##### ExitCode
134
```

Причина: Debian 13 (trixie) несёт только OpenSSL 3 (`libssl.so.3`), а Mono внутри
Unity 2021.3 (Bee/Tundra) делает `dlopen("libssl.so.1.1")`. Лечение без изменения
системы: локально распакованный OpenSSL 1.1 уже лежал в
`/home/vlal/libssl11/root/usr/lib/x86_64-linux-gnu` (файлы от 2023-09-14); он
подаётся редактору через `LD_LIBRARY_PATH`. Пакеты не ставились, root не нужен.

Рабочая команда прогона (все прогоны ниже — с этим префиксом):

```sh
LD_LIBRARY_PATH=/home/vlal/libssl11/root/usr/lib/x86_64-linux-gnu \
xvfb-run -a ~/unity/2021.3.45f2/Editor/Unity -batchmode -quit \
  -projectPath ~/bs505/client -logFile ~/bs505/docs/logs/<log>
```

Лицензия: персонализированная (`Serial number assigned ... UnityPersXXXX`,
`Pro License: NO`) — предупреждения в логе нормальны, компиляцию не блокируют.

## 3. Профиль скриптинга (выбран и записан)

Из `client/ProjectSettings/ProjectSettings.asset` после апгрейда:

| параметр | значение | почему |
|---|---|---|
| `scriptingBackend` | `{}` (Mono) | в APK `libmono.so`, `libil2cpp.so` нет |
| `apiCompatibilityLevel` | `3` = .NET Framework (4.8 profile) | декомпилированный IL 4.7-эпохи шире всего компилируется на полном BCL |
| `scriptingRuntimeVersion` | `1` (4.x) | наследие 4.7, менять нечего |
| `allowUnsafeCode` | `0` (не включался) | единственный `unsafe`-артефакт переписан, флаг проекта не трогали |

## 4. Прогоны и числа `error CS`

| # | лог | что делали | error CS |
|---|---|---|---|
| 1 | `upgrade-20261208-1534.log` | импорт без libssl1.1 | сборка скриптов не дошла: exit 134 |
| 2 | `upgrade-20261208-1536.log` | импорт+апгрейд с libssl1.1 | **815** |
| 3 | `compile-20261208-1545.log` | чистый прогон (контроль) | **815** (совпало с #2) |
| 4 | `cycle2-20261208-1549.log` | + `com.unity.ugui`, `com.unity.modules.androidjni`, `using UnityEngine.AI`, артефакт `GameManager` | **1071** |
| 5 | `cycle3-20261208-1554.log` | `-accept-apiupdate` (Unity API Updater) | **483** |
| 6 | `cycle4-20261208-1557.log` | ещё один проход API Updater | **36** |
| 7 | `compile-final-20261208-1601.log` | ручные правки (см. §6) | **0** |

Рост 815 → 1071 в шаге 4 не регрессия: с подключёнными `UnityEngine.UI` и
`AndroidJNI` компилятор доходит до кода, который раньше падал на CS1069/CS0246,
и показывает следующий слой ошибок.

Итог шага 7: `grep -c "error CS"` = 0, `Scripts have compiler errors` = 0,
лог кончается `Exiting batchmode successfully now!`,
`Library/ScriptAssemblies/Assembly-CSharp.dll` собран (2 049 536 байт).
Предупреждений 512 (`CS0618` 454, `CS0219` 18, `CS0162` 18, `CS0414` 12, ...),
они не ошибки и оставлены как есть.

## 5. Триаж ошибок

### (a) Артефакты декомпиляции — чинились

| код | сколько | где | суть | что сделано |
|---|---:|---|---|---|
| CS1061 + CS0266 | 97 + 26 в базовом логе; 388 + 104 после подключения UI | 60 `.cs` | легаси-свойства `x.renderer/.collider/.camera/.audio/.rigidbody/.animation/.light/.particleSystem` декомпилированы как член базового `Component`, отсюда «`Component` не содержит `material/enabled/...`» и «неявное `Component` → `Collider`» | переписано Unity API Updater-ом на `GetComponent<T>()` (`UnityUpgradable`) |
| CS0227 + CS8812 | 4 + 1 | `GameManager.cs(422)` | `(IntPtr)(void*)(ulong)(UIntPtr/*delegate*<bool, void>*/)(&BalanceTeam)` — ILSpy не смог напечатать `ldftn`+`newobj Callback::.ctor(object, IntPtr)` | заменено на `new TimerManager.Callback(delegate { BalanceTeam(); })`, `unsafe` снят, `allowUnsafeCode` остался 0 |
| CS0104 | 6 (24 после UI) | `BasicTests.cs`, `LeaderboardTest.cs` | `AggregateException` неоднозначен между `U3D` и `System` (декомпилятор сохранил оба `using`) | явно указан `U3D.AggregateException` (исключение приходит из `U3D.Threading.Tasks.Task`) |
| CS1061 | 9 сайтов | `XLua/CSObjectWrap/UnityEngineComponentWrap.cs`, `UnityEngineGameObjectWrap.cs`, `UnityEngineRendererWrap.cs`, `UnityEngineWWWWrap.cs` | сгенерированные XLua-обёртки для `guiText`, `guiTexture`, `particleEmitter`, `Renderer.Render`, `WWW.InitWWW`, `WWW.LoadUnityWeb` — членов нет в 2021.3 | тела заменены на `Lua.luaL_error(...)` с текстом «удалено/внутреннее API»; имена биндингов и сигнатуры сохранены, молчаливого мусора нет |
| CS0103 | 4 | `PlayerAI.cs`, `FPSGraphC.cs`, `LeanFinger.cs`, `Prime31` | потерянные декомпилятором `using` при переезде типов | `using UnityEngine.AI` добавлен вручную; `UnityEngine.Profiling.Profiler` и `UnityEngine.EventSystems` дописал API Updater |

### (b) API, удалённый между 4.7 и 2021.3 — чинилось

CS0619 «obsolete + error», пик 543 сайта, все с пометкой `(UnityUpgradable)`:

- свойства-ярлыки `Component/GameObject.renderer|collider|collider2D|camera|audio|light|rigidbody|rigidbody2D|animation|particleSystem|hingeJoint|constantForce` → `GetComponent<T>()`;
- `Mesh.uv1` → `uv2`, `Camera.isOrthoGraphic` → `orthographic`, `BoxCollider2D.center` → `offset`, `Renderer.lightmapTilingOffset` → `lightmapScaleOffset`, `Renderer.lightProbeAnchor` → `probeAnchor`, `ParticleSystem.CollisionEvent` → `ParticleCollisionEvent`;
- `GameObject.AddComponent(string)` → `AddComponent<T>()`, `GameObject.SampleAnimation` → `AnimationClip.SampleAnimation`, `Application.CaptureScreenshot` → `ScreenCapture.CaptureScreenshot`, `Resources.LoadAssetAtPath` → `AssetDatabase.LoadAssetAtPath`, `WWW.audioClip` → `WWW.GetAudioClip()`.

Применено штатным механизмом Unity — прогон с `-accept-apiupdate` (в batchmode
updater без этого флага не работает). Два прохода: 543 → 189 → 0.
Изменено 63 `.cs`; логика не переписывалась, только вызовы API.

Отдельно, без правила апгрейда (`error`-obsolete, заменить нечем):

| код | сколько | где | что сделано |
|---|---:|---|---|
| CS0619 `RuntimePlatform.WindowsWebPlayer/OSXWebPlayer` | 3 сайта | `NGUITools.fileAccess`, `UIPanel.Awake` | платформы удалены в 5.4 и в 2021.3 недостижимы: `fileAccess` теперь `return true` с комментарием, из условия `mHalfPixelOffset` сравнение убрано; поведение на существующих платформах не изменилось |

### (c) Реально отсутствующие данные — добавлено

`client/Packages/manifest.json` нёс только 30 встроенных модулей из 4.7-проекта.
В 2021.3 `UnityEngine.UI` и Android JNI вынесены из `UnityEngine.dll`, и без
объявления пакетов компилятор их не видит:

- `CS1069` 502: `AndroidJavaClass`, `AndroidJavaObject`, `AndroidJavaProxy` → нужен `com.unity.modules.androidjni`;
- `CS0246` 124 + `CS0234` 36: `Text`, `Button`, `Slider`, `Image`, `RawImage`, `EventSystem`, `PointerEventData`, `RaycastResult`, `I*Handler`, `UnityEngine.UI`/`UnityEngine.EventSystems` → нужен `com.unity.ugui`;
- следствия: `CS1729` 10 (`AndroidJavaProxy` без конструктора), `CS0103` (`AndroidJNI`, `AndroidJNIHelper`, `EventSystem`).

Добавлены `com.unity.ugui: 1.0.0` и `com.unity.modules.androidjni: 1.0.0`,
манифест отсортирован. Пакеты встроенные, сеть не требуется.

## 6. Правки вручную (10 файлов)

| файл | правка | категория |
|---|---|---|
| `Packages/manifest.json` | + `com.unity.ugui`, + `com.unity.modules.androidjni` | (c) |
| `PlayerAI.cs` | `using UnityEngine.AI;` | (a) |
| `GameManager.cs` | артефакт указателя на метод → делегат | (a) |
| `BasicTests.cs`, `LeaderboardTest.cs` | `U3D.AggregateException` | (a) |
| `NGUITools.cs`, `UIPanel.cs` | удалённые `RuntimePlatform.*WebPlayer` | (b) |
| `XLua/CSObjectWrap/UnityEngineComponentWrap.cs`, `...GameObjectWrap.cs`, `...RendererWrap.cs`, `...WWWWrap.cs` | `luaL_error` вместо удалённых членов | (a) |

Остальные 53 изменённых `.cs` переписаны API Updater-ом Unity. Всего против сырой
выгрузки отличаются 349 файлов: 63 `.cs`, 286 `.meta` (переимпорт текстур/ассетов),
плюс 471 новый `.meta` на папки, которые Unity создала сама.

Ни один скрипт, компонент, коллайдер, GUID или `.meta` не удалён ради
исчезновения ошибки. Игровая логика не переписывалась.

## 7. Что не сделано (следующие этапы)

- Сцены не открывались, missing-script не считался — это E4.
- Шейдеры: 38 из 44 по-прежнему заглушки AssetRipper — E6.
- Геометрия статических батчей и лайтмапы — E5/E8.
- Build list и порядок сцен — E4.
- `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `docs/logs/` в git не идут.
