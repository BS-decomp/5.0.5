# Block Strike 5.0.5

An unofficial, community-driven reconstruction of the Unity project behind the shipped
Android release of **Block Strike 5.0.5**. The goal is to make this version's scenes,
scripts, and assets accessible for study, preservation, and repair. This repository is
a working Unity project and a set of recovery tools, **not an official game release**.

* Ground truth: `original/apk/com.rexetstudio.blockstrike-5.0.5.apk`, 60 396 548 bytes,
  SHA-256 `5139107c39a18757185d34d4e5aab62fa1e9545bc96190f55096e632144d6e23`,
  built with Unity 4.7.2f1 (Mono, armeabi-v7a, OpenGL ES 2.0), 838 zip entries.
* Target editor: **Unity 2021.3.45f2** (revision `88f88f591b2e`).
* Status: in development. Nothing is published and no parity claim is made yet; see
  `docs/export-status.md` for exactly what has been measured.

## Open the project

1. Clone or download this repository.
2. Open the **`client/`** directory as a project in **Unity 2021.3.45f2**. The original
   game used Unity 4.7.2f1; the recovered project is kept on 2021.3.45f2. Opening it in
   a newer editor may upgrade or rewrite project files.
3. Let Unity import the assets, then browse the scenes under `client/Assets/`.

The Unity project in `client/` is produced by importing the AssetRipper export of
`recovered/5.0.5/assets/bin/Data` and upgrading it to 2021.3.45f2. Until that step is
done, `client/` contains only its README; the export state is tracked in
`docs/export-status.md`.

## Repository layout

| Path | Contents |
| --- | --- |
| `client/` | Recovered Unity project: scenes, scripts, assets, and editor tooling. |
| `original/apk/` | Original Android APK kept as reference material; it is not a build of this project. |
| `tools/` | Python 3 extraction and verification tools reproducing parts of the recovery process. |
| `docs/` | Technical notes on the export, structure, hashes, and compatibility. |
| `exports/` | Generated manifests (hashes, sizes, counts), not the asset data itself. |
| `recovered/` | Unpacked and decrypted APK tree, local only, not in git. |
| `AGENTS.md` | Working rules for agents and contributors (in Russian). |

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
