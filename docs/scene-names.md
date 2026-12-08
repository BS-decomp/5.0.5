# Build list и имена сцен 5.0.5 (E4)

Метка: **verified** для порядка, путей и чисел ниже — все пункты получены командами на
сервере и лежат в `exports/scene-audit.json` и `docs/logs/scene-level-map.json`.
`probable` — только сопоставление `levelN` ↔ запись build list (см. §4).

Сцена 72 в игре, файлов `level*` в APK — 71. Причина: запись 0 build list —
загрузочная сцена `tkfg7ti6jozMcw==`, она сериализована в `mainData`, отдельного
`level`-файла у неё в `Data/` нет (verified: 71 файл `level*` + 72 записи).

## 1. Источник порядка

Порядок build list берётся не «на глаз», а из самого APK: в `mainData`
(459 292 б, `recovered/5.0.5/assets/bin/Data/mainData`) блок BuildSettings хранит
72 строки путей к сценам подряд, в порядке сборки. Метод:
`docs/logs/scene_level_map.py`, поиск всех вхождений `Assets/Levels` в байтах
`mainData`, обрезка по `.unity` (следующий байт — уже поле следующей структуры).

Результат сверки с `client/ProjectSettings/EditorBuildSettings.asset`:

| проверка | результат |
|---|---|
| путей сцен в `mainData` | 72 |
| записей в `EditorBuildSettings` | 72 |
| расхождений по позициям | 0 |
| сцен на диске (`Assets/**/*.unity`) | 72 |
| путей build list, которых нет на диске | 0 |
| сцен на диске вне build list | 0 |

Значит порядок в проекте — не ручной список: он совпадает с порядком из APK
элемент за элементом, 0 расхождений. Ручной список в этом этапе не использовался.

## 2. Правило сопоставления `levelN` ↔ запись build list

Unity грузит сцену по индексу сборки: `level0` — первая сцена списка, `level1` —
вторая и т.д. Отсюда отображение: запись `i` (для `i` ≥ 1) ↔ файл `level(i-1)`,
запись 0 — загрузочная сцена из `mainData`. Метка: **probable** — правило выведено из
поведения движка, а не из байтов APK; независимая проверка содержимым — §3.

## 3. Проверка сопоставления содержимым

Метод: для каждой сцены из её YAML берутся `m_Name` GameObject'ов, отбираются самые
редкие в проекте (встречаются в наименьшем числе сцен), до 6 штук, и ищутся как
подстроки в сырых байтах `level(i-1)` и всех остальных 70 файлов.
`docs/logs/scene_level_map.py`, вывод дословно:

```
pairings checked: 71, all rare names present in expected level file: 71,
expected file is the unique best match: 45
total rare names tested: 424, found in the expected level file: 424 (100.0%)
RESULT: CONFIRMED
```

Дополнительно — корреляция размеров (Спирмен, n = 71): при гипотезе `level(i-1)`
0.911; при сдвиге на одну сцену -0.174. Совпадение имён и такая корреляция вместе
несовместимы со случайной перестановкой.

Ограничение, которое надо назвать честно: у 26 сцен из 71 уникального победителя нет —
редкие имена у них общие с соседними сценами (в сцену попадают имена объектов
префабов, поэтому одно и то же имя встречается в нескольких `level`-файлах). Для этих
сцен подтверждение — «все имена на месте» (100 %), а не единственность. Точное
доказательство по local file ID даст E5, когда будет разбирать сырые `level`-файлы.

## 4. Таблица `levelN` → сцена в проекте

`objects` — число GameObject, посчитанных при открытии сцены в редакторе
(`exports/scene-audit.json`); `имена` — сколько редких имён из сцены найдено в
`level`-файле. `bytes` — размер сырого файла APK.

| файл APK | запись | сцена в проекте | папка | objects | имена | bytes |
|---|---:|---|---|---:|---:|---:|
| `mainData` | 0 | `Assets/Levels/tkfg7ti6jozMcw==.unity` | — | 3 | — | — |
| `level0` | 1 | `Assets/Levels/u1#m6g==.unity` | — | 10 | 4/4 | 8944 |
| `level1` | 2 | `Assets/Levels/ulXv8A==.unity` | — | 1998 | 6/6 | 2319336 |
| `level2` | 3 | `Assets/Levels/Maps/Tutorials/MainTutorial/ulHo6+mcmYbQf8WI.unity` | Tutorials/MainTutorial | 637 | 6/6 | 423016 |
| `level3` | 4 | `Assets/Levels/Maps/Tutorials/ShootingRange/pFju6smAg46CRMWK#1Q=.unity` | Tutorials/ShootingRange | 792 | 6/6 | 673088 |
| `level4` | 5 | `Assets/Levels/Maps/Others/Dust/s0Xy8Q==.unity` | Others/Dust | 832 | 6/6 | 2259472 |
| `level5` | 6 | `Assets/Levels/Maps/Others/Aim/tlns.unity` | Others/Aim | 592 | 6/6 | 412800 |
| `level6` | 7 | `Assets/Levels/Maps/Others/3000/xACxtQ==.unity` | Others/3000 | 600 | 6/6 | 364208 |
| `level7` | 8 | `Assets/Levels/Maps/Others/Office/uFbn7N6M.unity` | Others/Office | 1084 | 6/6 | 1452552 |
| `level8` | 9 | `Assets/Levels/Maps/Others/Snow/pF7u8g==.unity` | Others/Snow | 590 | 6/6 | 490048 |
| `level9` | 10 | `Assets/Levels/Maps/Others/Rast/pVHy8Q==.unity` | Others/Rast | 611 | 6/6 | 484688 |
| `level10` | 11 | `Assets/Levels/Maps/Others/Nauts/uVH08c4=.unity` | Others/Nauts | 827 | 6/6 | 1150192 |
| `level11` | 12 | `Assets/Levels/Maps/DeathRun/Jacuda/vVHi8NmI.unity` | DeathRun/Jacuda | 623 | 6/6 | 461104 |
| `level12` | 13 | `Assets/Levels/Maps/DeathRun/Firati/sVnz5MmA.unity` | DeathRun/Firati | 624 | 6/6 | 376296 |
| `level13` | 14 | `Assets/Levels/Maps/DeathRun/Grade/sELg4dg=.unity` | DeathRun/Grade | 640 | 6/6 | 453280 |
| `level14` | 15 | `Assets/Levels/Maps/Hunter/Military Range/ulnt7MmIn5CCRMWK#1Q=.unity` | Hunter/Military Range | 607 | 6/6 | 415008 |
| `level15` | 16 | `Assets/Levels/Maps/Hunter/Hill/v1nt6Q==.unity` | Hunter/Hill | 616 | 6/6 | 433624 |
| `level16` | 17 | `Assets/Levels/Maps/Others/Tecaza/o1Xi5MeI.unity` | Others/Tecaza | 728 | 6/6 | 717168 |
| `level17` | 18 | `Assets/Levels/Maps/Others/100HP/xgCxze0=.unity` | Others/100HP | 593 | 6/6 | 363336 |
| `level18` | 19 | `Assets/Levels/Maps/DeathRun/Ciald/tFng6dk=.unity` | DeathRun/Ciald | 640 | 6/6 | 496808 |
| `level19` | 20 | `Assets/Levels/Maps/Others/Dust 2x2/s0Xy8Z3blds=.unity` | Others/Dust 2x2 | 654 | 6/6 | 1282000 |
| `level20` | 21 | `Assets/Levels/Maps/Zombie/Battleforce/tVH18dGMi4bQdcE=.unity` | Zombie/Battleforce | 703 | 6/6 | 728072 |
| `level21` | 22 | `Assets/Levels/Maps/DeathRun/Long/u1#v4g==.unity` | DeathRun/Long | 653 | 6/6 | 604448 |
| `level22` | 23 | `Assets/Levels/Maps/Others/Pool/p1#u6Q==.unity` | Others/Pool | 657 | 6/6 | 546088 |
| `level23` | 24 | `Assets/Levels/Maps/Others/Villa/oVnt6dw=.unity` | Others/Villa | 719 | 6/6 | 1453048 |
| `level24` | 25 | `Assets/Levels/Maps/BunnyHop/Trainer/o0Lg7NOMnw==.unity` | BunnyHop/Trainer | 727 | 6/6 | 486616 |
| `level25` | 26 | `Assets/Levels/Maps/BunnyHop/Speed/pEDk4Nk=.unity` | BunnyHop/Speed | 722 | 6/6 | 509496 |
| `level26` | 27 | `Assets/Levels/Maps/Others/Skyline/pFv46dSHiA==.unity` | Others/Skyline | 775 | 6/6 | 1070296 |
| `level27` | 28 | `Assets/Levels/Maps/BunnyHop/Fall/sVHt6Q==.unity` | BunnyHop/Fall | 726 | 6/6 | 614656 |
| `level28` | 29 | `Assets/Levels/Maps/BunnyHop/Eazy/slH7#A==.unity` | BunnyHop/Eazy | 780 | 6/6 | 595712 |
| `level29` | 30 | `Assets/Levels/Maps/HungerGames/Pyramids/p0nz5NCAiZo=.unity` | HungerGames/Pyramids | 797 | 6/6 | 946568 |
| `level30` | 31 | `Assets/Levels/Maps/HungerGames/Coliseum/tF#t7M6MmIQ=.unity` | HungerGames/Coliseum | 795 | 6/6 | 1017624 |
| `level31` | 32 | `Assets/Levels/Maps/BunnyHop/Stronger/pETz6tOOiJs=.unity` | BunnyHop/Stronger | 768 | 6/6 | 581688 |
| `level32` | 33 | `Assets/Levels/Maps/DeathRun/Stander/pETg69mMnw==.unity` | DeathRun/Stander | 666 | 6/6 | 619200 |
| `level33` | 34 | `Assets/Levels/Maps/BunnyHop/Jumpout/vUXs9dKcmQ==.unity` | BunnyHop/Jumpout | 826 | 6/6 | 672752 |
| `level34` | 35 | `Assets/Levels/Maps/Others/Turbine/o0Xz59SHiA==.unity` | Others/Turbine | 820 | 6/6 | 807368 |
| `level35` | 36 | `Assets/Levels/Maps/Others/Compact/tF#s9dyKmQ==.unity` | Others/Compact | 637 | 6/6 | 466856 |
| `level36` | 37 | `Assets/Levels/Maps/Others/Upload/okDt6tyN.unity` | Others/Upload | 618 | 6/6 | 586880 |
| `level37` | 38 | `Assets/Levels/Maps/DeathRun/Fractal/sULg5smIgQ==.unity` | DeathRun/Fractal | 698 | 6/6 | 606072 |
| `level38` | 39 | `Assets/Levels/Maps/Others/India/vl7l7Nw=.unity` | Others/India | 605 | 6/6 | 438176 |
| `level39` | 40 | `Assets/Levels/Maps/HungerGames/Labyrinth/u1Hj#M+Ag53K.unity` | HungerGames/Labyrinth | 873 | 6/6 | 1288088 |
| `level40` | 41 | `Assets/Levels/Maps/Hunter/Rise/pVny4A==.unity` | Hunter/Rise | 627 | 6/6 | 463072 |
| `level41` | 42 | `Assets/Levels/Maps/Others/Dust 2/s0Xy8Z3b.unity` | Others/Dust 2 | 836 | 6/6 | 1237352 |
| `level42` | 43 | `Assets/Levels/Maps/Others/Apache/tkDg5tWM.unity` | Others/Apache | 631 | 6/6 | 455768 |
| `level43` | 44 | `Assets/Levels/Maps/BunnyHop/Harder/v1Hz4dib.unity` | BunnyHop/Harder | 973 | 6/6 | 860144 |
| `level44` | 45 | `Assets/Levels/Maps/DeathRun/Journey/vV#099OMlA==.unity` | DeathRun/Journey | 735 | 6/6 | 598048 |
| `level45` | 46 | `Assets/Levels/Maps/MiniGames/Football/Skyfield/pFv449SMgY0=.unity` | MiniGames/Football/Skyfield | 590 | 6/6 | 354152 |
| `level46` | 47 | `Assets/Levels/Maps/Others/Harage/v1Hz5NqM.unity` | Others/Harage | 947 | 6/6 | 1551952 |
| `level47` | 48 | `Assets/Levels/Maps/MiniGames/Football/Sunshine/sV#u8d+IgYU=.unity` | MiniGames/Football/Sunshine | 583 | 6/6 | 340288 |
| `level48` | 49 | `Assets/Levels/Maps/Others/Storage/pETu99yOiA==.unity` | Others/Storage | 694 | 6/6 | 625376 |
| `level49` | 50 | `Assets/Levels/Maps/Zombie/Playground/p1zg#NqbgpzMcg==.unity` | Zombie/Playground | 898 | 6/6 | 1321192 |
| `level50` | 51 | `Assets/Levels/Maps/BunnyHop/Better/tVX18dib.unity` | BunnyHop/Better | 915 | 6/6 | 766440 |
| `level51` | 52 | `Assets/Levels/Maps/Surf/Jet/vVX1.unity` | Surf/Jet | 962 | 6/6 | 1323184 |
| `level52` | 53 | `Assets/Levels/Maps/Others/Casta/tFHy8dw=.unity` | Others/Casta | 661 | 6/6 | 526000 |
| `level53` | 54 | `Assets/Levels/Maps/Surf/Deep/s1Xk9Q==.unity` | Surf/Deep | 609 | 6/6 | 744568 |
| `level54` | 55 | `Assets/Levels/Maps/Others/Lenstown/u1Xv9smGmoc=.unity` | Others/Lenstown | 585 | 6/6 | 434840 |
| `level55` | 56 | `Assets/Levels/Maps/Others/District/s1ny8c+Ajp0=.unity` | Others/District | 935 | 6/6 | 2033720 |
| `level56` | 57 | `Assets/Levels/Maps/BunnyHop/Various/oVHz7NKcng==.unity` | BunnyHop/Various | 950 | 6/6 | 978368 |
| `level57` | 58 | `Assets/Levels/Maps/MiniGames/50Traps/wgDV99yZng==.unity` | MiniGames/50Traps | 1160 | 6/6 | 2979440 |
| `level58` | 59 | `Assets/Levels/Maps/DeathRun/Simple/pFns9dGM.unity` | DeathRun/Simple | 754 | 6/6 | 927112 |
| `level59` | 60 | `Assets/Levels/Maps/MiniGames/BoxRoad/tV#519KIiQ==.unity` | MiniGames/BoxRoad | 572 | 6/6 | 342496 |
| `level60` | 61 | `Assets/Levels/Maps/MiniGames/Spleef/pEDt4NiP.unity` | MiniGames/Spleef | 1317 | 6/6 | 1908576 |
| `level61` | 62 | `Assets/Levels/Maps/MiniGames/Push/p0Xy7Q==.unity` | MiniGames/Push | 806 | 6/6 | 793032 |
| `level62` | 63 | `Assets/Levels/Maps/Others/Range/pVHv4tg=.unity` | Others/Range | 726 | 6/6 | 725288 |
| `level63` | 64 | `Assets/Levels/Maps/Others/Gravity/sELg89SdlA==.unity` | Others/Gravity | 645 | 6/6 | 574640 |
| `level64` | 65 | `Assets/Levels/Maps/Zombie/Upland/okDt5NON.unity` | Zombie/Upland | 688 | 6/6 | 539776 |
| `level65` | 66 | `Assets/Levels/Maps/Zombie/Escape/skPi5M2M.unity` | Zombie/Escape | 713 | 6/6 | 571464 |
| `level66` | 67 | `Assets/Levels/Maps/Others/Sector/pFXi8dKb.unity` | Others/Sector | 964 | 6/6 | 1770536 |
| `level67` | 68 | `Assets/Levels/Maps/Others/Carnage/tFHz69yOiA==.unity` | Others/Carnage | 627 | 6/6 | 466296 |
| `level68` | 69 | `Assets/Levels/Maps/MiniGames/BlockParty/tVzu5ta5jJvWbw==.unity` | MiniGames/BlockParty | 811 | 6/6 | 464136 |
| `level69` | 70 | `Assets/Levels/Maps/Meeting/ulXk8dSHig==.unity` | Meeting | 688 | 6/6 | 1169664 |
| `level70` | 71 | `Assets/Levels/Maps/MiniGames/Hot Knife/v1#1pfaHhI#H.unity` | MiniGames/Hot Knife | 648 | 6/6 | 642104 |

Итого: 71 файл `level*` + загрузочная сцена; GameObject в сценах — 53116.

## 5. Сверка с инвентарём APK

Инвентарь issue даёт 60 642 MonoBehaviour и 112 062 Transform+GameObject «по APK».
Это числа по всем файлам APK (сцены **и** префабы в `sharedassets*`), а не по одним
сценам. Проверка сложением (verified):

| источник | GameObject | MonoBehaviour |
|---|---:|---:|
| 72 сцены проекта (аудит) | 53 116 | 57 723 |
| 140 префабов проекта (`Assets/**/*.prefab`) | 2 921 | 2 915 |
| сумма | **56 037** | **60 638** |
| инвентарь APK | 56 031 (112 062 / 2) | 60 642 |

Разница 6 GameObject и 4 MonoBehaviour (0,01 %) — в пределах того, что даёт строка
инвентаря «Transform + GameObject» одним числом: деление 112 062 на два не обязано
быть точным, часть GameObject несут `RectTransform`. Существенной потери объектов при
экспорте нет; точное совпадение по классам — забота E5, где `level`-файлы будут
разобраны по local file ID.

## 6. Что осталось `unknown`

- Читаемые имена уровней (например «Fall», «Dust») взяты из папок, сами имена
  сцен обфусцированы (`ulXv8A==`, `s0Xy8Q==`). Расшифровки имён нет и не ищется:
  в E2 проверено, что отдельного слоя шифрования имён в 5.0.5 нет.
- Точная пара `levelN` ↔ путь для 26 сцен без уникальных имён — до E5 (`probable`).
- Порядок сцен внутри списка — из `mainData`; порядок, в котором игрок видит
  уровни в меню, берётся из `LevelManager`-данных и в E4 не проверялся (`unknown`).

