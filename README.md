# Block Strike 5.0.5

An unofficial, community-driven reconstruction of the Unity project behind the shipped
Android release of **Block Strike 5.0.5**. The goal is to make this version's scenes,
scripts, and assets accessible for study, preservation, and repair. This repository is
a working Unity project and a set of recovery tools, **not an official game release**.

* Ground truth: `original/apk/com.rexetstudio.blockstrike-5.0.5.apk`, 60 396 548 bytes,
  SHA-256 `5139107c39a18757185d34d4e5aab62fa1e9545bc96190f55096e632144d6e23`,
  built with Unity 4.7.2f1 (Mono, armeabi-v7a, OpenGL ES 2.0), 838 zip entries.
* Target editor: **Unity 2021.3.45f2** (revision `88f88f591b2e`).
* Scale of the export: 72 scenes, 3 573 meshes, 286 textures, 44 shaders, 29 audio clips,
  10 322 exported files (264 MB), produced by AssetRipper 2.0.0 in 74 seconds.
* Status: ✅ decompilation complete. The project in `client/` imports and compiles in
  Unity 2021.3.45f2, the repairs known at publish time are already applied, and the
  recovery tooling and technical notes are published. What is **not** finished is runtime
  parity, and it is listed honestly in [`docs/export-status.md`](docs/export-status.md):
  the offline gameplay and offline-account stages there are marked *probable* and have not
  been verified in a player build.

`Assembly-CSharp.dll` is not stored plainly in this APK: it ships TEA-encrypted inside a
split payload. The decryption, the split-part reassembly and the verification of the result
are documented in `docs/export-status.md` and reproduced by the scripts in `tools/`.

## Open the project

1. Clone or download this repository.
2. Open the **`client/`** directory as a project in **Unity 2021.3.45f2**. The original
   game used Unity 4.7.2f1; the recovered project is kept on 2021.3.45f2. Opening it in
   a newer editor may upgrade or rewrite project files.
3. Let Unity import the assets, then browse the scenes under `client/Assets/Levels/`.

You do not need to run any installer or extraction script just to open the project: the
repairs are already inside `client/`.

## What is known to be incomplete

* **Shaders.** 44 shader files were exported and 38 of them are placeholders: the APK
  carries those shaders compiled only, so their source text cannot be recovered by the
  exporter. [`docs/shader-recovery.md`](docs/shader-recovery.md) records what was
  recovered and what has to be substituted.
* **Offline gameplay start and offline account profile.** Both are repaired, but the
  changes are marked *probable* in `docs/export-status.md` (§E11, §E12) — they still need
  a verified run in a player build.
* **Online play.** Photon-based multiplayer depends on services outside the recovered
  Unity project and cannot work from this repository alone.

## Repository layout

| Path | Contents |
| --- | --- |
| `client/` | Recovered Unity project: scenes, scripts, assets, and editor tooling. |
| `original/apk/` | Original Android APK kept as reference material; it is not a build of this project. |
| `tools/` | Python 3 extraction, decryption, audit and verification tools, plus the build script. |
| `docs/` | Technical notes: export status, scene names and content, static batching, lightmaps, shaders, the 2021 port, missing scripts. |
| `exports/` | Generated manifests (hashes, sizes, counts, the AssetRipper run record), not the asset data itself. |
| `certs/` | Public signing certificate (`byvlal-signing-cert.der`) for locally built APKs. The private keystore stays outside the repository, and this is not the certificate the shipped APK was signed with. |
| `recovered/` | Unpacked and decrypted APK tree, local only, not in git. |
| `AGENTS.md` | Working rules for agents and contributors (in Russian). |

## Builds

`tools/build.sh` assembles a signed APK from `client/` (output
`build/android/vlalStrike-0.0.1.apk`). It needs an Android SDK with build-tools 34.0.0 at
`$HOME/android/sdk` and a private keystore at `~/.keys/byvlal.jks`; both must be created
once, as described in `docs/build.md`. A build from this repository is unrelated to the
original release — different package, different certificate, different version.

## Bugs and contributions

This is a reconstruction, so bugs, missing functionality, and differences from the
original game are possible. Opening a scene in the editor does not guarantee that an
Android build or online gameplay will work: some platform integrations and services
depend on components outside the recovered Unity project.

If you find an issue, please include the game version, the scene or feature involved,
steps to reproduce, your Unity version, and any relevant logs or screenshots.

## Rights

Block Strike and its original content belong to Rexet Studio and their respective
rights holders. The presence of a [`LICENSE`](LICENSE) file does not by itself grant
permission to redistribute the original game, APK, or third-party assets; please respect
their applicable rights when using this repository. The shipped APK is signed by a third
party (`tibers28`); no build produced here may reuse that certificate.
