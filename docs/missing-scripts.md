# Missing scripts и пустые меши по сценам (E4)

Метка: **verified** — измерено редактором 2021.3.45f2 в batchmode, скрипт
`client/Assets/Editor/BSSceneAudit/SceneAudit.cs`, сырые данные
`exports/scene-audit.json`, лог `docs/logs/scene-audit-20261208.log`.

## 1. Что и как считалось

- Список сцен: `EditorBuildSettings.scenes` (72 записи) **и** скан `Assets/**/*.unity`
  (72 файла). Расхождений нет, сцен вне build list нет.
- Для каждой сцены `EditorSceneManager.OpenScene(path, Single)`, затем обход всех
  корневых объектов и потомков.
- `missingScripts` — сумма `GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go)`
  по всем GameObject, плюс отдельно число пустых слотов в `GetComponents<Component>()`.
- Параллельно тот же файл читается как текст: считаются документы `!u!1`/`!u!114`,
  `m_Script: {fileID: 0}` (скрипт вырезан в APK) и GUID'ы, которые не находятся в
  `AssetDatabase` (неразрешённые ссылки). Это контроль того, что редактор не выбросил
  объекты при загрузке.
- `emptyMeshes` — `MeshFilter.sharedMesh == null`; отдельно сколько из них с
  `MeshRenderer` (то есть геометрия ожидалась).
- Сцены не сохранялись: `SaveScene` не вызывается ни разу, `git status` после прогона
  чист (см. §7).

## 2. Итог

| показатель | значение |
|---|---:|
| сцен в build list / на диске | 72 / 72 |
| открылось | 72 |
| не открылось | 0 |
| GameObject | 53116 |
| компонентов (без Transform) | 103347 |
| renderers | 12894 |
| MonoBehaviour | 57723 |
| **missingScripts** | **0** |
| пустых слотов компонентов | 0 |
| `m_Script: {fileID: 0}` в YAML | 0 |
| неразрешённых GUID скриптов | 0 |
| пустых `MeshFilter.sharedMesh` | 332 |
| из них с MeshRenderer | 332 |
| время аудита | 19.1 с (сумма открытия 15.2 с) |

Контроль целостности: у всех 72 сцен число GameObject и MonoBehaviour после загрузки
совпало с числом документов `!u!1`/`!u!114` в YAML (`53116` / `57723`). То есть ни один
объект не потерялся при открытии и ни один не появился из ниоткуда.

## 3. Таблица по сценам

| запись | сцена | objects | компоненты | renderers | missing | пустые меши | открытие, с |
|---:|---|---:|---:|---:|---:|---:|---:|
| 0 | `Assets/Levels/tkfg7ti6jozMcw==.unity` | 3 | 10 | 0 | 0 | 0 | 0.19 |
| 1 | `Assets/Levels/u1#m6g==.unity` | 10 | 18 | 0 | 0 | 0 | 0.14 |
| 2 | `Assets/Levels/ulXv8A==.unity` | 1998 | 3738 | 532 | 0 | 327 | 0.89 |
| 3 | `Assets/Levels/Maps/Tutorials/MainTutorial/ulHo6+mcmYbQf8WI.unity` | 637 | 1129 | 107 | 0 | 0 | 0.21 |
| 4 | `Assets/Levels/Maps/Tutorials/ShootingRange/pFju6smAg46CRMWK#1Q=.unity` | 792 | 1533 | 195 | 0 | 0 | 0.21 |
| 5 | `Assets/Levels/Maps/Others/Dust/s0Xy8Q==.unity` | 832 | 1800 | 295 | 0 | 0 | 0.33 |
| 6 | `Assets/Levels/Maps/Others/Aim/tlns.unity` | 592 | 1030 | 72 | 0 | 0 | 0.15 |
| 7 | `Assets/Levels/Maps/Others/3000/xACxtQ==.unity` | 600 | 1048 | 68 | 0 | 0 | 0.14 |
| 8 | `Assets/Levels/Maps/Others/Office/uFbn7N6M.unity` | 1084 | 2136 | 385 | 0 | 0 | 0.30 |
| 9 | `Assets/Levels/Maps/Others/Snow/pF7u8g==.unity` | 590 | 1034 | 75 | 0 | 0 | 0.15 |
| 10 | `Assets/Levels/Maps/Others/Rast/pVHy8Q==.unity` | 611 | 1079 | 79 | 0 | 0 | 0.15 |
| 11 | `Assets/Levels/Maps/Others/Nauts/uVH08c4=.unity` | 827 | 1677 | 225 | 0 | 0 | 0.26 |
| 12 | `Assets/Levels/Maps/DeathRun/Jacuda/vVHi8NmI.unity` | 623 | 1120 | 100 | 0 | 0 | 0.16 |
| 13 | `Assets/Levels/Maps/DeathRun/Firati/sVnz5MmA.unity` | 624 | 1130 | 102 | 0 | 0 | 0.15 |
| 14 | `Assets/Levels/Maps/DeathRun/Grade/sELg4dg=.unity` | 640 | 1176 | 110 | 0 | 0 | 0.17 |
| 15 | `Assets/Levels/Maps/Hunter/Military Range/ulnt7MmIn5CCRMWK#1Q=.unity` | 607 | 1092 | 97 | 0 | 0 | 0.17 |
| 16 | `Assets/Levels/Maps/Hunter/Hill/v1nt6Q==.unity` | 616 | 1119 | 106 | 0 | 0 | 0.15 |
| 17 | `Assets/Levels/Maps/Others/Tecaza/o1Xi5MeI.unity` | 728 | 1349 | 157 | 0 | 0 | 0.19 |
| 18 | `Assets/Levels/Maps/Others/100HP/xgCxze0=.unity` | 593 | 1033 | 71 | 0 | 0 | 0.14 |
| 19 | `Assets/Levels/Maps/DeathRun/Ciald/tFng6dk=.unity` | 640 | 1164 | 113 | 0 | 0 | 0.16 |
| 20 | `Assets/Levels/Maps/Others/Dust 2x2/s0Xy8Z3blds=.unity` | 654 | 1221 | 141 | 0 | 0 | 0.19 |
| 21 | `Assets/Levels/Maps/Zombie/Battleforce/tVH18dGMi4bQdcE=.unity` | 703 | 1306 | 154 | 0 | 0 | 0.17 |
| 22 | `Assets/Levels/Maps/DeathRun/Long/u1#v4g==.unity` | 653 | 1208 | 126 | 0 | 0 | 0.17 |
| 23 | `Assets/Levels/Maps/Others/Pool/p1#u6Q==.unity` | 657 | 1160 | 120 | 0 | 0 | 0.16 |
| 24 | `Assets/Levels/Maps/Others/Villa/oVnt6dw=.unity` | 719 | 1375 | 183 | 0 | 0 | 0.21 |
| 25 | `Assets/Levels/Maps/BunnyHop/Trainer/o0Lg7NOMnw==.unity` | 727 | 1376 | 139 | 0 | 0 | 0.17 |
| 26 | `Assets/Levels/Maps/BunnyHop/Speed/pEDk4Nk=.unity` | 722 | 1368 | 141 | 0 | 0 | 0.35 |
| 27 | `Assets/Levels/Maps/Others/Skyline/pFv46dSHiA==.unity` | 775 | 1485 | 203 | 0 | 0 | 0.23 |
| 28 | `Assets/Levels/Maps/BunnyHop/Fall/sVHt6Q==.unity` | 726 | 1372 | 139 | 0 | 0 | 0.19 |
| 29 | `Assets/Levels/Maps/BunnyHop/Eazy/slH7#A==.unity` | 780 | 1504 | 169 | 0 | 0 | 0.17 |
| 30 | `Assets/Levels/Maps/HungerGames/Pyramids/p0nz5NCAiZo=.unity` | 797 | 1669 | 260 | 0 | 0 | 0.21 |
| 31 | `Assets/Levels/Maps/HungerGames/Coliseum/tF#t7M6MmIQ=.unity` | 795 | 1618 | 231 | 0 | 0 | 0.22 |
| 32 | `Assets/Levels/Maps/BunnyHop/Stronger/pETz6tOOiJs=.unity` | 768 | 1468 | 162 | 0 | 0 | 0.18 |
| 33 | `Assets/Levels/Maps/DeathRun/Stander/pETg69mMnw==.unity` | 666 | 1257 | 130 | 0 | 0 | 0.17 |
| 34 | `Assets/Levels/Maps/BunnyHop/Jumpout/vUXs9dKcmQ==.unity` | 826 | 1556 | 206 | 0 | 0 | 0.18 |
| 35 | `Assets/Levels/Maps/Others/Turbine/o0Xz59SHiA==.unity` | 820 | 1588 | 226 | 0 | 0 | 0.21 |
| 36 | `Assets/Levels/Maps/Others/Compact/tF#s9dyKmQ==.unity` | 637 | 1139 | 89 | 0 | 0 | 0.16 |
| 37 | `Assets/Levels/Maps/Others/Upload/okDt6tyN.unity` | 618 | 1107 | 94 | 0 | 0 | 0.16 |
| 38 | `Assets/Levels/Maps/DeathRun/Fractal/sULg5smIgQ==.unity` | 698 | 1334 | 148 | 0 | 0 | 0.18 |
| 39 | `Assets/Levels/Maps/Others/India/vl7l7Nw=.unity` | 605 | 1062 | 81 | 0 | 0 | 0.14 |
| 40 | `Assets/Levels/Maps/HungerGames/Labyrinth/u1Hj#M+Ag53K.unity` | 873 | 1780 | 310 | 0 | 0 | 0.24 |
| 41 | `Assets/Levels/Maps/Hunter/Rise/pVny4A==.unity` | 627 | 1151 | 117 | 0 | 0 | 0.18 |
| 42 | `Assets/Levels/Maps/Others/Dust 2/s0Xy8Z3b.unity` | 836 | 1571 | 198 | 0 | 0 | 0.24 |
| 43 | `Assets/Levels/Maps/Others/Apache/tkDg5tWM.unity` | 631 | 1131 | 95 | 0 | 0 | 0.17 |
| 44 | `Assets/Levels/Maps/BunnyHop/Harder/v1Hz4dib.unity` | 973 | 1986 | 278 | 0 | 0 | 0.22 |
| 45 | `Assets/Levels/Maps/DeathRun/Journey/vV#099OMlA==.unity` | 735 | 1387 | 169 | 0 | 0 | 0.19 |
| 46 | `Assets/Levels/Maps/MiniGames/Football/Skyfield/pFv449SMgY0=.unity` | 590 | 1022 | 69 | 0 | 0 | 0.15 |
| 47 | `Assets/Levels/Maps/Others/Harage/v1Hz5NqM.unity` | 947 | 1907 | 326 | 0 | 0 | 0.27 |
| 48 | `Assets/Levels/Maps/MiniGames/Football/Sunshine/sV#u8d+IgYU=.unity` | 583 | 1014 | 67 | 0 | 0 | 0.14 |
| 49 | `Assets/Levels/Maps/Others/Storage/pETu99yOiA==.unity` | 694 | 1240 | 117 | 0 | 0 | 0.17 |
| 50 | `Assets/Levels/Maps/Zombie/Playground/p1zg#NqbgpzMcg==.unity` | 898 | 1748 | 292 | 0 | 0 | 0.26 |
| 51 | `Assets/Levels/Maps/BunnyHop/Better/tVX18dib.unity` | 915 | 1845 | 242 | 0 | 0 | 0.20 |
| 52 | `Assets/Levels/Maps/Surf/Jet/vVX1.unity` | 962 | 1706 | 292 | 0 | 0 | 0.23 |
| 53 | `Assets/Levels/Maps/Others/Casta/tFHy8dw=.unity` | 661 | 1187 | 124 | 0 | 0 | 0.16 |
| 54 | `Assets/Levels/Maps/Surf/Deep/s1Xk9Q==.unity` | 609 | 1095 | 97 | 0 | 0 | 0.16 |
| 55 | `Assets/Levels/Maps/Others/Lenstown/u1Xv9smGmoc=.unity` | 585 | 1020 | 71 | 0 | 0 | 0.14 |
| 56 | `Assets/Levels/Maps/Others/District/s1ny8c+Ajp0=.unity` | 935 | 1832 | 293 | 0 | 0 | 0.29 |
| 57 | `Assets/Levels/Maps/BunnyHop/Various/oVHz7NKcng==.unity` | 950 | 1881 | 280 | 0 | 0 | 0.23 |
| 58 | `Assets/Levels/Maps/MiniGames/50Traps/wgDV99yZng==.unity` | 1160 | 3575 | 514 | 0 | 5 | 0.69 |
| 59 | `Assets/Levels/Maps/DeathRun/Simple/pFns9dGM.unity` | 754 | 1508 | 201 | 0 | 0 | 0.21 |
| 60 | `Assets/Levels/Maps/MiniGames/BoxRoad/tV#519KIiQ==.unity` | 572 | 992 | 64 | 0 | 0 | 0.14 |
| 61 | `Assets/Levels/Maps/MiniGames/Spleef/pEDt4NiP.unity` | 1317 | 3934 | 796 | 0 | 0 | 0.34 |
| 62 | `Assets/Levels/Maps/MiniGames/Push/p0Xy7Q==.unity` | 806 | 1669 | 285 | 0 | 0 | 0.19 |
| 63 | `Assets/Levels/Maps/Others/Range/pVHv4tg=.unity` | 726 | 1286 | 139 | 0 | 0 | 0.17 |
| 64 | `Assets/Levels/Maps/Others/Gravity/sELg89SdlA==.unity` | 645 | 1205 | 135 | 0 | 0 | 0.17 |
| 65 | `Assets/Levels/Maps/Zombie/Upland/okDt5NON.unity` | 688 | 1200 | 134 | 0 | 0 | 0.17 |
| 66 | `Assets/Levels/Maps/Zombie/Escape/skPi5M2M.unity` | 713 | 1255 | 154 | 0 | 0 | 0.17 |
| 67 | `Assets/Levels/Maps/Others/Sector/pFXi8dKb.unity` | 964 | 2094 | 337 | 0 | 0 | 0.28 |
| 68 | `Assets/Levels/Maps/Others/Carnage/tFHz69yOiA==.unity` | 627 | 1126 | 94 | 0 | 0 | 0.16 |
| 69 | `Assets/Levels/Maps/MiniGames/BlockParty/tVzu5ta5jJvWbw==.unity` | 811 | 1908 | 290 | 0 | 0 | 0.19 |
| 70 | `Assets/Levels/Maps/Meeting/ulXk8dSHig==.unity` | 688 | 1306 | 157 | 0 | 0 | 0.22 |
| 71 | `Assets/Levels/Maps/MiniGames/Hot Knife/v1#1pfaHhI#H.unity` | 648 | 1198 | 126 | 0 | 0 | 0.18 |
| **итого** | 72 сцены | **53116** | **103347** | **12894** | **0** | **332** | **15.18** |

## 4. Типы скриптов

В сценах 193 различных GUID скриптов, суммарно 57723 ссылок. Все 193 GUID находятся в
`AssetDatabase`; классов, которых нет в `Assembly-CSharp.dll`, — только
`ProBuilderCore-Unity4` (1 401 ссылка): это MonoScript плагинной сборки
`Assets/Plugins/ProBuilderCore-Unity4.dll`, тип живёт в ней, а не в `Assembly-CSharp`.
Остальные 192 классов — в `Assembly-CSharp.dll`. Отсутствующих типов нет, поэтому
список «чаще всего отсутствующих» пуст: **missingScripts = 0 во всех 72 сценах**.

Самые частые ссылки (проверено по `Assembly-CSharp`):

| класс | ссылок | в Assembly-CSharp.dll |
|---|---:|---|
| `UISprite` | 14039 | да |
| `UILabel` | 11126 | да |
| `UILocalize` | 4141 | да |
| `UIEventClick` | 3967 | да |
| `UIAnchor` | 2481 | да |
| `UIWidget` | 2096 | да |
| `UITexture` | 1627 | да |
| `UIToggle` | 1401 | да |
| `ProBuilderCore-Unity4` | 1401 | плагин `ProBuilderCore-Unity4.dll` |
| `UIPanel` | 1363 | да |
| `DeadTrigger` | 1183 | да |
| `DrawElements` | 1037 | да |

Для сравнения: в APK 796 имён MonoScript, 742 из них из `Assembly-CSharp.dll`
(E2). Все 193 GUID, на которые ссылаются сцены, разрешились — это же подтвердил E2
для 223 GUID сцен/префабов/ассетов.

## 5. Если бы missing-script был больше нуля

Не удалять компоненты. Возможные причины, по которым счётчик растёт, и как их
различать:

1. **Типа нет в DLL** — `m_Script` ссылается на MonoScript, но класс не собрался
   (нет исходника или тип вырезан). Признак: GUID разрешается, missing > 0.
2. **Имя класса не совпало** — файл `X.cs` объявляет класс `Y` (частая беда
   декомпиляции): MonoScript есть, тип не находится. Признак тот же.
3. **GUID не разрешился** — `AssetDatabase.GUIDToAssetPath` пуст, ссылка на
   несуществующий `.meta`. Признак: `unresolvedGuids` в JSON непустой.
4. **Скрипт вырезан в APK** — в сцене `m_Script: {fileID: 0}`; это не дефект
   экспорта, а состояние оригинала, и лечится только знанием, чем заменить.

Пункты 1–3 — задача следующего этапа: диагностика по каждой сцене, ремонт типа или
`.meta`, без удаления компонентов и без выдуманных имён.

## 6. Пустые меши (не дефект E4, вход для E5)

`MeshFilter.sharedMesh == null` найден у 332 объектов в 2 сценах:
- `Assets/Levels/ulXv8A==.unity` — 327 объект(ов), все с `MeshRenderer` (запись 2).
- `Assets/Levels/Maps/MiniGames/50Traps/wgDV99yZng==.unity` — 5 объект(ов), все с `MeshRenderer` (запись 58).

Это ожидаемый класс дефекта: статические батчи и клоны, чья геометрия в APK лежала
в combined-меше, а не в собственном `MeshFilter`. Чинить в E5 (WS-5) нарезкой
`m_SubsetIndices` по local file ID, не здесь, и не удалением рендереров.

## 7. Чистота проекта после прогона

- Скрипт не вызывает `SaveScene` и ничего не пишет в `Assets`, кроме собственных
  файлов. `git status` после аудита: только новые `client/Assets/Editor*`,
  `exports/scene-audit.json`; `git diff` по `Assets/` и `ProjectSettings/` пуст.
- Unity трогает только `Library/` (в `.gitignore`).

