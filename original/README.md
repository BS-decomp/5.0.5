# original/

Ground-truth input for this reconstruction: the shipped APK. It is committed to this
repository as reference material, so that every step can be re-verified against the same
bytes.

| item | value |
|---|---|
| file name | `apk/com.rexetstudio.blockstrike-5.0.5.apk` |
| size | 60 396 548 bytes |
| sha256 | `5139107c39a18757185d34d4e5aab62fa1e9545bc96190f55096e632144d6e23` |
| zip entries | 838 |
| unity | 4.7.2f1 (Mono, armeabi-v7a, OpenGL ES 2.0) |
| signing cert | issued to `tibers28` (third party) |

The APK is the only source of truth for this project: if a recovered file disagrees with
it, the recovered file is wrong. Verify any copy before use:

```sh
sha256sum apk/com.rexetstudio.blockstrike-5.0.5.apk
stat -c %s apk/com.rexetstudio.blockstrike-5.0.5.apk
```
