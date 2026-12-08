# Block Strike 5.0.5 - reconstruction

Unofficial, community-driven reconstruction of the Unity project behind the shipped
Android build of Block Strike 5.0.5, for study and preservation.

* Ground truth: `block_strike_v5.0.5.apk`, 60 396 548 bytes,
  SHA-256 `5139107c39a18757185d34d4e5aab62fa1e9545bc96190f55096e632144d6e23`,
  original engine Unity 4.7.2f1 (Mono, armeabi-v7a, OpenGL ES 2.0).
* Target editor: **Unity 2021.3.45f2** (revision `88f88f591b2e`).
* Status: in development. Nothing is published and no parity claim is made yet;
  see `docs/export-status.md` for exactly what has been measured.

## Layout

| path | contents |
|---|---|
| `original/` | the ground-truth APK (hash recorded; the file itself is not committed yet) |
| `tools/` | Python 3 extraction and verification tools |
| `recovered/` | unpacked/decrypted APK tree, not in git |
| `exports/` | generated manifests, not the asset data itself |
| `client/` | the Unity project, produced from the export |
| `docs/` | pipeline journal, hashes, counts, and per-workstream reports |

## Rights

Block Strike and its content belong to Rexet Studio and the respective rights holders.
This repository is not an official release and grants no right to redistribute the
original APK, its assets, or third-party components. The shipped APK is signed by a
third party (`tibers28`); no build produced here may reuse that certificate.
