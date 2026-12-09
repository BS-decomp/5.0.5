# Шейдеры: извлечение из APK 5.0.5 и сверка с проектом (WS-6 / E6)

Дата: 2026-12-09. База: `~/bs505`, HEAD `4b442d9`. Unity не запускался, в `client/`
ничего не писалось (только чтение), `git` не трогался, из 3.7.0 не взято ничего.

Артефакты: `tools/extract_shader_texts.py`, `tools/compare_shaders.py`,
`tools/shader-extract/` (66 `.txt` + 66 `.meta.json` + `inventory.json`),
`exports/shader-compare.json`.

## Итог

- шейдеров в APK: **66 из 66**. Текст извлечён у всех 66, ошибок валидации — **0**.
- Источники: **44** проектных (20 в `sharedassets*.assets`, 24 в хеш-бандлах
  `Resources/shaders`), **18** в `unity default resources`, **4** в
  `assets/bin/Data/Resources/unity_builtin_extra`. Внешних источников не понадобилось:
  все 66 лежат в APK. `verified`.
- Парсер доказан: 6 шейдеров с известным настоящим текстом совпали с экспортом
  AssetRipper **байт-в-байт** (не «похоже», а `bytes=identical`). `verified`.
- В проекте сейчас: **6 настоящих**, **38 заглушек** `DummyShaderTextExporter`,
  **22 встроенных** (файлов в проекте нет по определению). Потерянных и лишних
  `.shader` — **0**: 44 файла в `client/Assets`, каждый привязан к записи инвентаря.
- Расхождений у 6 настоящих — **0** (имя, свойства, состояние пассов).
- `compare_shaders.py --gate` на момент аудита WS-6 был **FAIL**: 38 заглушек не
  пересобраны. После E6b (см. ниже) — **PASS**: `match 44 | placeholder 0 | drift 0
  | builtin 22 | missing 0`, exit 0.

## Метод

Почему свой парсер: AssetRipper 2.0.0 при `ShaderExportMode: Dummy` пишет вместо
шейдера заглушку. Unity 4.7 хранит в объекте Shader **полный текст** `.shader` вместе
со скомпилированными программами, поэтому оригинал можно достать из APK без догадок.

Разбор контейнера (проверен на всех 390 сериализованных файлах `assets/bin/Data`):

- заголовок big-endian: `metadataSize`, `fileSize`, `version` (=9), `dataOffset`,
  байт порядка байт (0 = little-endian метаданных) + 3 байта;
- метаданные little-endian: версия Unity (NUL-строка), платформа, флаг type tree,
  `typeCount` (=0, деревья срезаны), `objectCount`, далее по **20 байт** на объект:
  `pathID i32, byteStart u32, byteSize u32, typeID i32, classID i32`
  (у MonoBehaviour `typeID` отрицательный — индекс скрипта, `classID` = 114);
- данные: `dataOffset + byteStart`.

Три независимых проверки контейнера: `version == 9`; `len(file) == fileSize`;
последний объект кончается ровно в конце файла. Все 390 файлов проходят третью
проверку — значит таблица объектов читается целиком, а не «примерно». `verified`.

Объект Shader (classID 48): `name` (u32 длина + байты + NUL, выравнивание 4),
`script` (то же самое — текст `.shader`), затем хвостовой блоб 8–20 байт.
Хвост сохраняется в `.meta.json` как hex и не интерпретируется: `unknown`.

Валидация текста (жёсткие ворота, не «на глаз»): маркер `Shader "` в начале,
правдоподобная длина, только printable ASCII (`\t\n\r` + 0x20–0x7e), наличие
`SubShader`. Итог: **0** проблем на 66 объектах, 1 168 295 байт текста.

Разбор свойств и пассов идёт по самому тексту (свой мини-парсер блоков: `Properties`,
`SubShader`/`Pass`, `Tags`, `SetTexture`, `Program`/`SubProgram`). Этим же парсером
читаются `.shader` проекта — поэтому сравнение честное: одна грамматика на обе
стороны, без ручных списков.

## Доказательство парсера

Контроль — 6 шейдеров, у которых AssetRipper отдал настоящий текст (не заглушку).
Сравнение с извлечённым из APK:

| шейдер | байты | свойства | сабшейдеры | пассы |
|---|---|---|---|---|
| Mobile-Lightmap-Unlit | identical | 1 | 1 | 3 |
| Mobile-Particle-Add | identical | 1 | 1 | 1 |
| Mobile-Particle-Alpha | identical | 1 | 1 | 1 |
| Mobile-Particle-Alpha-VertexLit | identical | 2 | 1 | 1 |
| Particles Additive Culled | identical | 2 | 2 | 2 |
| TextureSimple | identical | 1 | 1 | 1 |

Это и есть доказательство: текст, вынутый из сериализованного объекта, совпал с тем,
что независимо записал AssetRipper, до последнего байта. Плюс проверка свойств и
состояний пассов — расхождений нет. `verified`.

Косвенное подтверждение классификации: признак «у шейдера есть скомпилированные
программы» совпал с «AssetRipper написал заглушку» на всех **44 из 44** проектных
шейдерах (6 без программ — настоящие, 38 с программами — заглушки). Это совпадение
не доказывает причину, но означает, что ни один шейдер не попал в группу случайно.

## Инвентарь: 66 шейдеров

Столбцы: `#` — номер в инвентаре; свойства/пассы — из извлечённого текста;
`GLSL` — есть ли скомпилированные программы (gles/gles3);
статус — что лежит в `client/Assets`; `дрейф` — сколько полей расходится с APK
(у настоящих обязано быть 0, у заглушек это и есть дефект).

| # | имя ассета | объявленное имя | семейство | св. | пассов | GLSL | в проекте | дрейф |
|---|---|---|---|---|---|---|---|---|
| 1 | (пусто в APK) | `DirtyLens_01_ParticleMobile_HUD` | custom | 3 | 3 | да | заглушка | 3 |
| 2 | DiffuseVertexColor | `ProBuilder/Diffuse Vertex Color` | probuilder | 1 | 4 | да | заглушка | 2 |
| 3 | MADFINGER-blinking-god-rays | `MADFINGER/Transparent/Blinking GodRays` | madfinger | 13 | 1 | да | заглушка | 3 |
| 4 | MADFINGER-god-rays | `MADFINGER/Transparent/GodRays` | madfinger | 5 | 1 | да | заглушка | 3 |
| 5 | Mobile-Lightmap-Unlit | `Mobile/Unlit (Supports Lightmap)` | unity47-mobile | 1 | 3 | нет | настоящий | 0 |
| 6 | Mobile-Particle-Add | `Mobile/Particles/Additive` | unity47-mobile | 1 | 1 | нет | настоящий | 0 |
| 7 | Mobile-Particle-Alpha | `Mobile/Particles/Alpha Blended` | unity47-mobile | 1 | 1 | нет | настоящий | 0 |
| 8 | Mobile-Particle-Alpha-VertexLit | `Mobile/Particles/VertexLit Blended` | unity47-mobile | 2 | 1 | нет | настоящий | 0 |
| 9 | Mobile-VertexLit | `Mobile/VertexLit` | unity47-mobile | 1 | 5 | да | заглушка | 2 |
| 10 | Mobile-VertexLit-OnlyDirectionalLights | `Mobile/VertexLit (Only Directional Lights)` | unity47-mobile | 1 | 1 | да | заглушка | 2 |
| 11 | Particles Additive Culled | `MADFINGER/Particles/Additive TwoSide` | madfinger | 2 | 2 | нет | настоящий | 0 |
| 12 | pb_HideVertices | `Hidden/ProBuilder/HideVertices` | probuilder | 0 | 1 | да | заглушка | 3 |
| 13 | pb_UnlitVertexColor | `ProBuilder/UnlitVertexColor` | probuilder | 0 | 1 | да | заглушка | 3 |
| 14 | TextureSimple | `MADFINGER/Diffuse/Simple` | madfinger | 1 | 1 | нет | настоящий | 0 |
| 15 | Unlit - Premultiplied Colored | `Unlit/Premultiplied Colored` | ngui-unlit | 1 | 2 | да | заглушка | 3 |
| 16 | Unlit - Premultiplied Colored (TextureClip) | `Hidden/Unlit/Premultiplied Colored (TextureClip)` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 17 | Unlit - Premultiplied Colored 1 | `Hidden/Unlit/Premultiplied Colored 1` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 18 | Unlit - Premultiplied Colored 2 | `Hidden/Unlit/Premultiplied Colored 2` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 19 | Unlit - Premultiplied Colored 3 | `Hidden/Unlit/Premultiplied Colored 3` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 20 | Unlit - Text | `Unlit/Text` | ngui-unlit | 1 | 2 | да | заглушка | 3 |
| 21 | Unlit - Text (TextureClip) | `Hidden/Unlit/Text (TextureClip)` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 22 | Unlit - Text 1 | `Hidden/Unlit/Text 1` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 23 | Unlit - Text 2 | `Hidden/Unlit/Text 2` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 24 | Unlit - Text 3 | `Hidden/Unlit/Text 3` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 25 | Unlit - Transparent Colored | `Unlit/Transparent Colored` | ngui-unlit | 1 | 2 | да | заглушка | 3 |
| 26 | Unlit - Transparent Colored (Packed) (TextureClip) | `Unlit/Transparent Colored (Packed) (TextureClip)` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 27 | Unlit - Transparent Colored (TextureClip) | `Hidden/Unlit/Transparent Colored (TextureClip)` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 28 | Unlit - Transparent Colored 1 | `Hidden/Unlit/Transparent Colored 1` | ngui-unlit | 1 | 2 | да | заглушка | 3 |
| 29 | Unlit - Transparent Colored 2 | `Hidden/Unlit/Transparent Colored 2` | ngui-unlit | 1 | 2 | да | заглушка | 3 |
| 30 | Unlit - Transparent Colored 3 | `Hidden/Unlit/Transparent Colored 3` | ngui-unlit | 1 | 2 | да | заглушка | 3 |
| 31 | Unlit - Transparent Masked | `Unlit/Transparent Masked` | ngui-unlit | 2 | 2 | да | заглушка | 3 |
| 32 | Unlit - Transparent Masked 1 | `Hidden/Unlit/Transparent Masked 1` | ngui-unlit | 2 | 2 | да | заглушка | 3 |
| 33 | Unlit - Transparent Masked 2 | `Hidden/Unlit/Transparent Masked 2` | ngui-unlit | 2 | 2 | да | заглушка | 3 |
| 34 | Unlit - Transparent Masked 3 | `Hidden/Unlit/Transparent Masked 3` | ngui-unlit | 2 | 2 | да | заглушка | 3 |
| 35 | Unlit - Transparent Packed | `Unlit/Transparent Packed` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 36 | Unlit - Transparent Packed 1 | `Hidden/Unlit/Transparent Packed 1` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 37 | Unlit - Transparent Packed 2 | `Hidden/Unlit/Transparent Packed 2` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 38 | Unlit - Transparent Packed 3 | `Hidden/Unlit/Transparent Packed 3` | ngui-unlit | 1 | 1 | да | заглушка | 2 |
| 39 | Unlit-Alpha | `Unlit/Transparent` | unity47-unlit-alpha | 1 | 1 | да | заглушка | 3 |
| 40 | UnlitSolidColor | `ProBuilder/Unlit Solid Color` | probuilder | 1 | 1 | да | заглушка | 3 |
| 41 | WFX_S Add Scroll | `WFX/Scroll/Additive` | wfx | 3 | 3 | да | заглушка | 4 |
| 42 | WFX_S Multiply Soft Scroll | `WFX/Scroll/Multiply Soft Tint` | wfx | 3 | 1 | да | заглушка | 3 |
| 43 | WFX_S Particle Add A8 | `WFX/Additive Alpha8` | wfx | 3 | 3 | да | заглушка | 4 |
| 44 | WFX_S Smoke Scroll | `WFX/Scroll/Smoke` | wfx | 3 | 1 | да | заглушка | 3 |
| 45 | Camera-DepthNormalTexture | `Hidden/Camera-DepthNormalTexture` | unity-builtin:default-resources | 3 | 10 | да | встроенный | 0 |
| 46 | Camera-DepthTexture | `Hidden/Camera-DepthTexture` | unity-builtin:default-resources | 3 | 9 | да | встроенный | 0 |
| 47 | Font | `GUI/Text Shader` | unity-builtin:default-resources | 2 | 1 | да | встроенный | 0 |
| 48 | Internal-BlitCopy | `Hidden/BlitCopy` | unity-builtin:default-resources | 1 | 1 | да | встроенный | 0 |
| 49 | Internal-Clear | `Hidden/InternalClear` | unity-builtin:default-resources | 0 | 8 | да | встроенный | 0 |
| 50 | Internal-CombineDepthNormals | `Hidden/Internal-CombineDepthNormals` | unity-builtin:default-resources | 0 | 1 | да | встроенный | 0 |
| 51 | Internal-ErrorShader | `Hidden/InternalErrorShader` | unity-builtin:default-resources | 0 | 1 | да | встроенный | 0 |
| 52 | Internal-Flare | `Hidden/Internal-Flare` | unity-builtin:default-resources | 0 | 1 | да | встроенный | 0 |
| 53 | Internal-GUITexture | `Hidden/Internal-GUITexture` | unity-builtin:default-resources | 1 | 1 | да | встроенный | 0 |
| 54 | Internal-GUITextureBlit | `Hidden/Internal-GUITextureBlit` | unity-builtin:default-resources | 1 | 1 | да | встроенный | 0 |
| 55 | Internal-GUITextureClip | `Hidden/Internal-GUITextureClip` | unity-builtin:default-resources | 1 | 1 | да | встроенный | 0 |
| 56 | Internal-GUITextureClipText | `Hidden/Internal-GUITextureClipText` | unity-builtin:default-resources | 1 | 1 | да | встроенный | 0 |
| 57 | Internal-Halo | `Hidden/Internal-Halo` | unity-builtin:default-resources | 0 | 1 | да | встроенный | 0 |
| 58 | Internal-PrePassCollectShadows | `Hidden/Internal-PrePassCollectShadows` | unity-builtin:default-resources | 1 | 1 | да | встроенный | 0 |
| 59 | Internal-PrePassLighting | `Hidden/Internal-PrePassLighting` | unity-builtin:default-resources | 3 | 3 | да | встроенный | 0 |
| 60 | Shadow-ScreenBlur | `Hidden/Shadow-ScreenBlur` | unity-builtin:default-resources | 1 | 1 | да | встроенный | 0 |
| 61 | Shadow-ScreenBlurRotated | `Hidden/Shadow-ScreenBlurRotated` | unity-builtin:default-resources | 1 | 1 | да | встроенный | 0 |
| 62 | Sprites-Default | `Sprites/Default` | unity-builtin:default-resources | 5 | 1 | да | встроенный | 0 |
| 63 | Normal-Diffuse | `Diffuse` | unity-builtin:builtin-extra | 2 | 4 | да | встроенный | 0 |
| 64 | Normal-VertexLit | `VertexLit` | unity-builtin:builtin-extra | 5 | 5 | да | встроенный | 0 |
| 65 | UI-Default | `UI/Default` | unity-builtin:builtin-extra | 9 | 1 | да | встроенный | 0 |
| 66 | UI-DefaultFont | `UI/Default Font` | unity-builtin:builtin-extra | 8 | 1 | да | встроенный | 0 |
## Встроенные шейдеры (22): пересобирать не нужно

`unity default resources` (18): `Camera-DepthNormalTexture`, `Camera-DepthTexture`,
`Font` (`Shader "GUI/Text Shader"`), `Internal-BlitCopy`, `Internal-Clear`,
`Internal-CombineDepthNormals`, `Internal-ErrorShader`, `Internal-Flare`,
`Internal-GUITexture`, `Internal-GUITextureBlit`, `Internal-GUITextureClip`,
`Internal-GUITextureClipText`, `Internal-Halo`, `Internal-PrePassCollectShadows`,
`Internal-PrePassLighting`, `Shadow-ScreenBlur`, `Shadow-ScreenBlurRotated`,
`Sprites-Default`.

`unity_builtin_extra` (4): `Normal-Diffuse`, `Normal-VertexLit`, `UI-Default`,
`UI-DefaultFont` — файл лежит в APK: `assets/bin/Data/Resources/unity_builtin_extra`,
149 592 б, сериализованный v9, 6 объектов, из них 4 шейдера. `verified`.

На что проект опирается — измерено, а не предположено:

- 141 материал в `client/Assets` ссылается на **22 разных** шейдера, и все ссылки —
  на проектные `.shader` по guid (`fileID: 4800000`). Ссылок на встроенный
  guid `0000000000000000f000000000000000` в поле `m_Shader` — **0**. `verified`.
- Значит встроенные нужны не материалам, а подсистемам Unity: шрифт и UI
  (`Font`, `UI-Default`, `UI-DefaultFont`), спрайты (`Sprites-Default`), камера и
  эффекты (`Camera-Depth*`, `Internal-*`), тени (`Shadow-ScreenBlur*`), аварийный
  рендер (`Internal-ErrorShader`). В скриптах есть `Shader.Find("GUI/Text Shader")`.
  Использование подсистемами не измерялось — `probable`.
- Unity 5+ переименовала часть встроенных (`Diffuse` → `Legacy Shaders/Diffuse`),
  поэтому «2021.3 отдаст то же самое под тем же именем» — `probable`, не `verified`.
  Проверяется только запуском редактора, который здесь запрещён.
- `Normal-Diffuse` нужен потерянному в E2 материалу `Default-Diffuse`; сам материал —
  задача E7, здесь только зафиксировано, что шейдер в APK есть и текст извлечён.

## Заглушки (38): что именно потеряно

- 61 пасс на 38 шейдеров. Из них **17** содержат `SetTexture` — это fixed-function
  часть, её можно перенести как есть. Остальные **44** пасса — только состояние плюс
  скомпилированные программы: код придётся писать заново по GLSL.
- У всех 38 есть полный набор программ: `vp` и `fp` по два профиля (`gles`, `gles3`).
  GLSL сохранён в `.txt` рядом со свойствами и пассами. `verified`.
- CG/HLSL исходника в дампе **нет**: `CGPROGRAM` не встречается ни разу на 1,17 МБ
  текста. Unity 4 сохраняет результат компиляции, а не исходник. `verified`.
  Отсюда правило: пересборка идёт по GLSL и состоянию пассов, а не «по памяти».
- Типовой дефект заглушки: один сабшейдер, `LOD 200`, `RenderType=Opaque`, один
  `_MainTex`, surface-шейдер Lambert. Настоящие `Blend`/`ZWrite`/`Cull`/`Offset`/
  `RenderType`/`LOD` потеряны — это и есть чёрные квады и прозрачные панели,
  известные по 3.7.0.

Примеры расхождений (полностью — в `exports/shader-compare.json`):

| шейдер | APK | заглушка в проекте |
|---|---|---|
| Mobile-VertexLit | LOD 80, 5 пассов | LOD 200, 0 пассов (CGPROGRAM-блок) |
| Unlit - Transparent Colored | 2 сабшейдера, `RenderType=Transparent`, `QUEUE=Transparent` | 1 сабшейдер, `RenderType=Opaque` |
| MADFINGER-blinking-god-rays | LOD 100, `QUEUE=Transparent`, 13 свойств | LOD 200, 1 `_MainTex`, непрозрачный |
| pb_HideVertices | `RenderType=Geometry`, `IGNOREPROJECTOR` | `RenderType=Opaque` |
| WFX_S Add Scroll | 3 сабшейдера | 1 сабшейдер, `RenderType=Opaque` |

Приоритет ремонта по использованию в материалах (141 материал, 22 шейдера):

`Mobile-Lightmap-Unlit` 71 (настоящий), `Mobile-VertexLit-OnlyDirectionalLights` 13,
`Unlit-Alpha` 7, `Mobile-Particle-Alpha-VertexLit` 7 (настоящий),
`Mobile-Particle-Alpha` 6 (настоящий), `Unlit - Transparent Colored` 6,
`TextureSimple` 6 (настоящий), `Mobile-Particle-Add` 5 (настоящий),
`DiffuseVertexColor` 4, `WFX_S Particle Add A8` 3, дальше по 1–2.

Важно: 24 NGUI-шейдера лежат в `Assets/Resources/shaders` и грузятся **по имени в
рантайме** (`Shader.Find("Unlit/Transparent Colored")` в коде есть), поэтому счётчик
материалов их использования не отражает. Понижать их приоритет из-за «0 материалов»
нельзя.

## План пересборки

Правила, обязательные для каждого шейдера:

1. Источник допускается только после `compare_shaders.py --gate` = 0 (объявленное имя,
   список свойств с типами и дефолтами, LOD и теги сабшейдеров, состояние пассов и
   цепочка `SetTexture`). Не прошло — не годится, даже если «выглядит похоже».
2. Пассы с `SetTexture` переносятся как есть.
3. Пассы с программами пишутся на CG/HLSL по GLSL. Чек-лист при переписывании —
   список `uniform`/`attribute` из GLSL в `.txt` (например `glstate_matrix_mvp`,
   `_MainTex`, `_Color`), плюс типы `varying`. Пропущенный uniform = расхождение.
4. Адаптация под 2021.3 (шейдер-модель, `UnityCG.cginc`, `UNITY_MATRIX_MVP`):
   `probable` — окончательная проверка визуала только в E11 (pixel parity), здесь
   Unity не запускался.

| семейство | шт | заглушек | откуда брать | метка |
|---|---|---|---|---|
| `unity47-mobile` (Mobile/*) | 6 | 2 | 4 настоящих уже в проекте; `Mobile-VertexLit`, `Mobile-VertexLit-OnlyDirectionalLights` — писать по извлечённому тексту и GLSL. Сверка с built-in набором Unity 4.7 — опция, набора в репозитории нет | данные `verified`, upstream `unknown` |
| `ngui-unlit` (Unlit/…, Hidden/Unlit/…) | 24 | 24 | NGUI 3.x «Unlit - *». Исходников в репозитории нет, ассет платный — брать нечего; писать по тексту и GLSL | опознание `probable`, версия `unknown` |
| `madfinger` (MADFINGER/…) | 4 | 2 | Публичного исходника нет; писать по тексту и GLSL | `probable` |
| `wfx` (WFX/…) | 4 | 4 | WFX / WarFX particle pack с Asset Store, в репозитории нет; писать по тексту и GLSL | `probable` |
| `probuilder` (ProBuilder/…, pb_…) | 4 | 4 | ProBuilder для Unity 4 (в APK есть `ProBuilderCore-Unity4.dll`). Шейдеры простые (unlit/diffuse + vertex color) — писать по тексту и GLSL | `probable` |
| `unity47-unlit-alpha` (Unlit-Alpha) | 1 | 1 | `Unlit/Transparent` из built-in Unity 4.7; текст есть — писать по нему | `verified` |
| `custom` (DirtyLens_01_ParticleMobile_HUD) | 1 | 1 | Имя ассета в APK пустое, AssetRipper записал файл как `Shader.shader`; писать по тексту | `verified` |
| builtin (2 контейнера) | 22 | 0 | не пересобирать, см. раздел выше | `verified` |

Порядок работ: сначала шейдеры с наибольшим числом материалов, затем остальные
проектные, затем NGUI (грузятся в рантайме и нужны для UI).

## E6b: пересборка 38 заглушек (2026-12-09)

Заглушек `DummyShaderTextExporter` в `client/Assets` — **0**. Все 38 шейдеров
переписаны по извлечённому тексту и GLSL: `tools/rebuild_shaders.py` берёт из
`tools/shader-extract/*.txt` свойства, LOD, теги, состояние пассов и `SetTexture`
дословно и подставляет только тела программ (CG/HLSL вместо скомпилированного GLSL).
Скрипт лежит в репозитории, поэтому свойства и состояние не «перепечатаны руками»,
а доказуемо взяты из улик: `--check` даёт `38 rebuilt, 0 drifted`.

Upstream не использован ни для одного шейдера: исходников NGUI 3.x, WFX, ProBuilder
и MADFINGER в репозитории нет (NGUI — платный ассет, остальные в APK только в
скомпилированном виде). Все 38 — свой код по GLSL. Метка происхождения записана в
шапке каждого файла и в `ORIGIN` генератора.

| # | объявленное имя | семейство | пассов | было | стало | гейт |
|---|---|---|---|---|---|---|
| 1 | `DirtyLens_01_ParticleMobile_HUD` | custom | 3 | заглушка | свой, по GLSL | match |
| 2 | `ProBuilder/Diffuse Vertex Color` | probuilder | 4 | заглушка | свой, по GLSL | match |
| 3 | `MADFINGER/Transparent/Blinking GodRays` | madfinger | 1 | заглушка | свой, по GLSL | match |
| 4 | `MADFINGER/Transparent/GodRays` | madfinger | 1 | заглушка | свой, по GLSL | match |
| 9 | `Mobile/VertexLit` | unity47-mobile | 5 | заглушка | свой, по GLSL | match |
| 10 | `Mobile/VertexLit (Only Directional Lights)` | unity47-mobile | 1 | заглушка | свой, по GLSL | match |
| 12 | `Hidden/ProBuilder/HideVertices` | probuilder | 1 | заглушка | свой, по GLSL | match |
| 13 | `ProBuilder/UnlitVertexColor` | probuilder | 1 | заглушка | свой, по GLSL | match |
| 15 | `Unlit/Premultiplied Colored` | ngui-unlit | 2 | заглушка | свой, по GLSL | match |
| 16 | `Hidden/Unlit/Premultiplied Colored (TextureClip)` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 17 | `Hidden/Unlit/Premultiplied Colored 1` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 18 | `Hidden/Unlit/Premultiplied Colored 2` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 19 | `Hidden/Unlit/Premultiplied Colored 3` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 20 | `Unlit/Text` | ngui-unlit | 2 | заглушка | свой, по GLSL | match |
| 21 | `Hidden/Unlit/Text (TextureClip)` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 22 | `Hidden/Unlit/Text 1` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 23 | `Hidden/Unlit/Text 2` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 24 | `Hidden/Unlit/Text 3` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 25 | `Unlit/Transparent Colored` | ngui-unlit | 2 | заглушка | свой, по GLSL | match |
| 26 | `Unlit/Transparent Colored (Packed) (TextureClip)` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 27 | `Hidden/Unlit/Transparent Colored (TextureClip)` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 28 | `Hidden/Unlit/Transparent Colored 1` | ngui-unlit | 2 | заглушка | свой, по GLSL | match |
| 29 | `Hidden/Unlit/Transparent Colored 2` | ngui-unlit | 2 | заглушка | свой, по GLSL | match |
| 30 | `Hidden/Unlit/Transparent Colored 3` | ngui-unlit | 2 | заглушка | свой, по GLSL | match |
| 31 | `Unlit/Transparent Masked` | ngui-unlit | 2 | заглушка | свой, по GLSL | match |
| 32 | `Hidden/Unlit/Transparent Masked 1` | ngui-unlit | 2 | заглушка | свой, по GLSL | match |
| 33 | `Hidden/Unlit/Transparent Masked 2` | ngui-unlit | 2 | заглушка | свой, по GLSL | match |
| 34 | `Hidden/Unlit/Transparent Masked 3` | ngui-unlit | 2 | заглушка | свой, по GLSL | match |
| 35 | `Unlit/Transparent Packed` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 36 | `Hidden/Unlit/Transparent Packed 1` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 37 | `Hidden/Unlit/Transparent Packed 2` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 38 | `Hidden/Unlit/Transparent Packed 3` | ngui-unlit | 1 | заглушка | свой, по GLSL | match |
| 39 | `Unlit/Transparent` | unity47-unlit-alpha | 1 | заглушка | свой, по GLSL | match |
| 40 | `ProBuilder/Unlit Solid Color` | probuilder | 1 | заглушка | свой, по GLSL | match |
| 41 | `WFX/Scroll/Additive` | wfx | 3 | заглушка | свой, по GLSL | match |
| 42 | `WFX/Scroll/Multiply Soft Tint` | wfx | 1 | заглушка | свой, по GLSL | match |
| 43 | `WFX/Additive Alpha8` | wfx | 3 | заглушка | свой, по GLSL | match |
| 44 | `WFX/Scroll/Smoke` | wfx | 1 | заглушка | свой, по GLSL | match |

Что пришлось адаптировать под 2021.3 (не меняя поведения):

- `_LightColor0`/`UNITY_LIGHTMODEL_AMBIENT` без суффикса `*2.0` — это артефакт
  шейдер-модели Unity 4.7; в 2021 те же значения приходят без множителя.
- Фиксированные `combine texture * previous double` на лайтмапе заменены на
  `DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, uv))` — это ровно то, что
  делал fixed-function combine (x2 для LDR/RGBM, x8 для RGBM), но выражено кодом.
- Тени: `SHADOW_ATTENUATION`/`LIGHT_ATTENUATION` вместо `_ShadowMapTexture` в
  вершинном коде; сам `SHADOWCOLLECTOR`-пасс оставлен как в APK, но в 2021 он не
  вызывается (forward-путь берёт тени через `AutoLight.cginc`).
- `fract` → `frac`, `UNITY_MATRIX_MVP` → `UnityObjectToClipPos` — прямые аналоги.

Пассы без скомпилированных программ (17 из 61) перенесены дословно, включая
`SetTexture`/`ColorMaterial`/`BindChannels`. Там, где в одном пассе есть и программа,
и `SetTexture`, программа стоит первой: ShaderLab не принимает `CGPROGRAM` после
начала цепочки `SetTexture` (`Parse error: ... unexpected TOK_GPUPROGRAMID`), а
порядок рендер-состояния на разбор не влияет — гейт это подтверждает, он сравнивает
состояние, а не порядок строк.

Проверки (реальный вывод, не «должно работать»):

- `python3 tools/compare_shaders.py --gate` →
  `total 66 | match 44 | placeholder 0 | drift 0 | builtin 22 | missing 0`,
  `gate: PASS`, exit 0.
- Компиляция в Unity 2021.3.45f2 (`-buildTarget Android`, лог
  `docs/logs/e6b-compile7.log`): `TOTAL=44 WITH_ERROR=0 MESSAGES=0`,
  строк `Shader error` — 0, `error CS` — 0. Проверялось временным editor-скриптом
  (принудительный `ImportAsset` каждого `.shader` + `ShaderUtil.GetShaderMessages`),
  после прогона скрипт удалён и в коммит не попал: в проекте его нет.
- Материалы: 141 файл, `m_Shader: {fileID: 0}` — 0, 22 разных guid шейдеров, у всех
  есть `.shader.meta`. Относительно `d5d1883` изменённых `.mat` — 0, изменённых
  `.shader.meta` — 0: ссылки и guid не тронуты.

## Не проверено

- **Визуальная идентичность** пересобранных шейдеров. Проверена только компиляция
  (0 ошибок, 0 предупреждений), но не картинка. Это задача WS-11 (pixel parity):
  сравнение кадров с APK на реальных сценах. Ни один шейдер не заявлен визуально
  идентичным.
- **Fixed-function пассы в 2021.3.** 17 пассов с `SetTexture` парсятся и
  компилируются без ошибок, но что они реально рисуют на устройстве — не измерено.
  Если на Android они дадут не тот результат, их придётся переводить в CG.
- **Soft particles (WFX).** Ветка `SOFTPARTICLES_ON` написана, но глубина сцены на
  устройстве не проверялась: в редакторе батчмодом её не видно.
- **NGUI `_ClipArgs0/1/2`.** В APK часть объявлена `vec2`, часть `vec4`; в CG все
  объявлены `float4`. Это безопасно (NGUI передаёт `Vector4`), но лишние компоненты
  в шейдере не используются — поведение то же, проверено компиляцией, не картинкой.
- **Легаси `SHADOWCOLLECTOR`.** Пасс собран и компилируется (`sampler2D
  _ShadowMapTexture`), но в 2021 он не вызывается — проверить его работу негде.
- **Точные версии NGUI, WFX, ProBuilder** — `unknown`; upstream не скачивался и не
  сверялся, поэтому «наш код ведёт себя как оригинал» — вывод из GLSL, а не из
  сравнения с исходником.
- **Хвостовой блоб 8–20 байт** в объекте Shader — `unknown`, сохранён как hex.
- **Имена встроенных шейдеров 4.7 vs 2021.3** — `probable`, не проверялось.

## Воспроизведение

```
python3 tools/extract_shader_texts.py \
  --data recovered/5.0.5/assets/bin/Data \
  --out tools/shader-extract \
  --selfcheck recovered/5.0.5/ripper-export/ExportedProject/Assets

python3 tools/compare_shaders.py \
  --inventory tools/shader-extract/inventory.json \
  --client client/Assets \
  --json exports/shader-compare.json        # аудит: exit 0
  --gate                                     # приёмка: exit 0 (PASS) после E6b

python3 tools/rebuild_shaders.py --out /tmp/rebuilt --check   # 38 rebuilt, 0 drifted
```

Файлы в `tools/shader-extract/`: `shader_NN_<имя>.txt` — текст как в APK (с GLSL),
`shader_NN_<имя>.meta.json` — `name`, `declaredName`, `family`, `properties[]`,
`passState[]`, `hasCompiledPrograms`, `compiledProfiles`, `sha256`, `source="apk"`,
`inventory.json` — 66 записей, разбивка по контейнерам, семействам и группам
(`text_intact` 44, `ripper_placeholder` 0, `builtin` 22, `missing` 0 после E6b).
