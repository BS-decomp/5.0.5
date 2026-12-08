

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
