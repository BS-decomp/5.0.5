# Сборка Android APK (`vlalStrike 5.0.5`)

Документ описывает фактическую билд-систему репозитория `bs505`.
Проверено запуском на сервере (`vlal@209.25.141.16`) то, что отмечено в
разделе «Состояние»; всё остальное — по конфигурации, а не по факту APK.

## Состояние на 2026-12-10

Работает и проверено запуском:

- `tools/build.sh check` -> `BSCHECK android=True win64=True linux64=True
  backend_standalone=Mono2x version=0.0.1 scenes=72`, код 0.
- `tools/build.sh configure` -> настройки записаны через API:
  `product=vlalStrike 5.0.5 version=0.0.1 code=1
  android=com.byvlal.vlalstrike505 backend_android=IL2CPP arch=ARMv7, ARM64
  minSdk=AndroidApiLevel22 targetSdk=AndroidApiLevel35 customKeystore=True`,
  иконка `icon=736x736`.
- Замок 2 проверен: с `BS505_KEYSTORE=/nonexistent/byvlal.jks` Unity выходит
  с кодом 3 и пишет `BSSIGN no signing key ... Refusing to build without the
  owner key`. Fallback на debug-ключ отсутствует.
- `ProjectSettings.asset`: `androidUseCustomKeystore: 1`,
  `AndroidTargetArchitectures: 3`, `AndroidTargetSdkVersion: 35`,
  `AndroidBundleVersionCode: 1`, `scriptingBackend` Android и Standalone = 1
  (IL2CPP), `m_APIs: 0b000000` (GLES3), пароли пустые.

**APK собран 2026-12-10** (`BSBUILD result=Succeeded`, лог
`docs/logs/build-android-20261210-072526.log`, 24 мин 16 с):
`build/android/vlalStrike-0.0.1.apk`, 78 762 661 б, sha256
`18a098ee623f330dce55151359298d1df5eb9c3c6aaf7ff736a6dcbe66320ed4`,
подпись `CN=byvlal`, `native-code: arm64-v8a + armeabi-v7a`.

Что этому предшествовало: player-компиляция падала на устаревших API в трёх
декомпилированных скриптах (`RuntimePlatform.BB10Player`,
`UnityEditor.AssetDatabase` в рантайме, `APIUpdaterRuntimeServices.AddComponent`)
— исправлено; линковка IL2CPP падала на `undefined reference to 'eg*'` из
`Photon3Unity3D.dll` (`[DllImport("PhotonSocketPlugin")]` и `__Internal`).
Нативный `libPhotonSocketPlugin.so` из проекта удалён, `Photon3Unity3D.dll`
заменён на пустышку (те же типы и сигнатуры, пустые тела, ноль P/Invoke):
сетевой части Photon в APK нет, мультиплеер не работает.

Не проверено: запуск APK на устройстве.

## Что собирается

| Параметр | Значение |
|---|---|
| Платформа | Android (собирается только она) |
| productName (label) | `vlalStrike 5.0.5` |
| Пакет | `com.byvlal.vlalstrike505` |
| versionName | `0.0.1` |
| versionCode | `1` |
| Скриптовый бэкенд | IL2CPP |
| Архитектуры | `armeabi-v7a` + `arm64-v8a` (один universal APK) |
| Графика | OpenGLES3 (единственный API, Automatic выключен) |
| minSdk | 22 |
| targetSdk | 35 |
| Managed stripping | Disabled (как в проекте-эталоне) |
| Выход | `build/android/vlalStrike-0.0.1.apk` |
| Сцен в сборке | 72 (все `enabled` из `client/ProjectSettings/EditorBuildSettings.asset`) |

Методы Windows/Linux (`BSBuild.PrepareWindows`, `BSBuild.BuildWindows64`,
`BSBuild.BuildLinux64`) остаются в `BSBuild.cs` рабочими: они используют тот же
`ConfigureProject()`, IL2CPP и Standalone-идентификатор, но на этом этапе не
собираются.

## Инструменты

| Компонент | Версия / путь |
|---|---|
| Unity | `2021.3.45f2` (`~/unity/2021.3.45f2/Editor/Unity`) |
| Android SDK | `~/android/sdk` — platforms `android-33`, `android-34`, `android-35`; build-tools `30.0.3`, `33.0.1`, `34.0.0` |
| Android NDK | `~/android/sdk/ndk/21.4.7075529` (r21d, родной для Unity 2021.3) |
| JDK | 11.0.14.1 Temurin — встроенный `AndroidPlayer/OpenJDK` (`JdkUseEmbedded=true`), копия в `~/android/jdk11` |
| Проверка APK | `~/android/sdk/build-tools/34.0.0/apksigner`, `.../aapt` |

Unity запускается в batchmode через `xvfb-run`, с
`LD_LIBRARY_PATH=/home/vlal/libssl11/root/usr/lib/x86_64-linux-gnu` и
`LD_PRELOAD=~/bee-stdin-fix.so` (обход старого libssl и фикс stdin для Bee).
`TMPDIR` — `~/bs505/tmp`.

## Подпись

- Приватный ключ: `~/.keys/byvlal.jks` (PKCS12, alias `byvlal`, RSA 2048,
  срок 10 000 дней, владелец `CN=byvlal, O=byvlal, C=RU`).
- Пароль: `~/.keys/byvlal.pass` (32 случайных символа, store-pass = key-pass).
- Оба файла — `chmod 600`, каталог `~/.keys` — `chmod 700`.
- **Вне git.** В репозитории только публичный сертификат
  `certs/byvlal-signing-cert.der` и отпечаток ниже.
- Публичный сертификат (SHA-256):

  `cert-sha256: b04ca5727123b48fc5ab366647a2e180c3211ae24e014d02a3055b63d71a4c2d`

Три замка, чтобы сборка не подписалась «чем попало»:

1. `PlayerSettings.Android.useCustomKeystore = true` записан в
   `client/ProjectSettings/ProjectSettings.asset` (`androidUseCustomKeystore: 1`).
   Без ключа Unity падает, а не берёт `debug.keystore`.
2. `tools/build.sh` без `~/.keys/byvlal.jks` и `~/.keys/byvlal.pass` не
   стартует: печатает, каких файлов нет, и выходит с кодом 3.
   Fallback на debug-ключ отсутствует.
3. После сборки `tools/build.sh` сам делает `apksigner verify --print-certs`
   и сравнивает SHA-256 сертификата со строкой `cert-sha256:` в этом
   документе. Не совпало — сборка провалена (код 11).

Пароль не попадает ни в проект, ни в лог: `BSBuild` читает его из
`BS505_KEY_PASS`, после билда очищает поля и сохраняет настройки. Скрипт
дополнительно проверяет, что `AndroidKeystorePass`/`AndroidKeyaliasPass` в
`ProjectSettings.asset` пустые, иначе выходит с кодом 8.

## Как собрать одной командой

```sh
cd ~/bs505
tools/build.sh            # полная сборка Android (IL2CPP, 2 ABI), 40-90 мин на 4 ядрах
tools/build.sh check      # только проверка поддержки платформ, ничего не пишет
tools/build.sh configure  # записать PlayerSettings через API, без сборки
```

Лог: `docs/logs/build-android-<дата>.log`, APK: `build/android/vlalStrike-0.0.1.apk`.
При живом `client/Temp/UnityLockfile` скрипт второй Unity не запускает (код 5).

## Как проверить APK

```sh
BT=~/android/sdk/build-tools/34.0.0
$BT/apksigner verify --verbose --print-certs build/android/vlalStrike-0.0.1.apk
$BT/aapt dump badging build/android/vlalStrike-0.0.1.apk | \
  grep -E "package:|sdkVersion|targetSdkVersion|native-code|application-label"
unzip -l build/android/vlalStrike-0.0.1.apk | grep -E "lib/(arm64-v8a|armeabi-v7a)/libil2cpp.so"
sha256sum build/android/vlalStrike-0.0.1.apk
```

Ожидается: `package: name='com.byvlal.vlalstrike505' versionCode='1'
versionName='0.0.1'`, `targetSdkVersion:'35'`, `native-code: 'armeabi-v7a'
'arm64-v8a'`, `application-label:'vlalStrike 5.0.5'`, подпись `CN=byvlal`.

## Если потерять ключ

APK с тем же пакетом больше нельзя обновить поверх установленного: Android
отклонит пакет с другой подписью. Придётся выпускать новый пакет
(`com.byvlal.vlalstrike506` и т.п.) и просить пользователей удалить старое
приложение, либо восстанавливать ключ из бэкапа. Поэтому `byvlal.jks` и
`byvlal.pass` нужно хранить вне сервера (менеджер паролей или зашифрованный
архив) — без них обновления 5.0.5 невозможны.

## Известные ограничения

- `targetSdk 35`: Unity 2021.3.45 знает `AndroidApiLevel35`, платформа
  `android-35` установлена, значение записано в `ProjectSettings.asset`.
  В собранном APK ещё не подтверждено (`unknown`), потому что APK не собран.
- Иконка: `client/Assets/AppIcon.jpg` (736x736). Если файла нет,
  `ApplyIcon()` пишет `BSCONFIG icon=skipped (no asset ...)` и не падает.
- Внутриигровая строка версии (`Assets/Resources/others/VersionManager.txt`)
  на этом этапе не менялась — `unknown`, совпадает ли она с `0.0.1`.
