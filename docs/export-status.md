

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
