#!/usr/bin/env python3
"""prepare_export.py - unpack Block Strike 5.0.5 APK, merge .splitN chunks, decrypt Assembly-CSharp.dll.

Standard library only. No code from BS-decomp/3.7.0.

Step 1: extract every zip entry under --out, merging <name>.splitN groups in numeric order.
        Reject incomplete/duplicate groups (exit 2). Verify merged sizes against the zip
        central directory. Write per-file sha256 manifest.
Step 2: decrypt assets/bin/Data/Managed/Assembly-CSharp.dll using the TEA variant stored in
        the file tail: payload = data[:-24], key = struct.unpack('<4I', data[-24:-8]),
        marker b'<J3Tech>' at data[-8:], PKCS#7 1..8 padding, 32 rounds, sum0=0xC6EF3720.
Step 3: validate MZ / PE\\0\\0 at e_lfanew / BSJB, length = (len-24)-padding, size landmarks.
"""

import argparse
import datetime
import hashlib
import json
import os
import re
import struct
import sys
import zipfile

MARKER = b"<J3Tech>"
DLL_REL = "assets/bin/Data/Managed/Assembly-CSharp.dll"
DELTA = 0x9E3779B9
ROUNDS = 32
SUM0 = 0xC6EF3720

LANDMARKS = {
    "assets/bin/Data/mainData": 459292,
    "assets/bin/Data/unity default resources": 1126277,
    "assets/bin/Data/sharedassets2.assets": 28937968,
}

SPLIT_RE = re.compile(r"^(?P<base>.*)\.split(?P<n>[0-9]+)$")

LOG = []


def log(msg):
    print(msg, flush=True)
    LOG.append(msg)


def sha256_file(path, chunk=1 << 20):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        while True:
            b = f.read(chunk)
            if not b:
                break
            h.update(b)
    return h.hexdigest()


def fail(msg, code=2):
    log("ERROR: " + msg)
    sys.exit(code)


# ---------------------------------------------------------------- step 1: unpack

def plan_entries(zf):
    """Return (whole_entries, groups) where groups maps base name -> {n: ZipInfo}."""
    whole = []
    groups = {}
    names = set(zf.namelist())
    duplicates = set()
    seen = set()
    for info in zf.infolist():
        name = info.filename
        if name in seen:
            duplicates.add(name)
        seen.add(name)
        if info.is_dir():
            continue
        m = SPLIT_RE.match(name)
        if m:
            base = m.group("base")
            n = int(m.group("n"))
            groups.setdefault(base, {})
            if n in groups[base]:
                fail("duplicate split index %d for %s" % (n, base))
            groups[base][n] = info
        else:
            whole.append(info)
    if duplicates:
        fail("duplicate zip entries: %s" % ", ".join(sorted(duplicates)))

    # a base must not also exist as a whole file
    overlap = sorted(set(groups) & set(i.filename for i in whole))
    if overlap:
        fail("both whole file and split parts present: %s" % ", ".join(overlap))

    bad = []
    for base, parts in sorted(groups.items()):
        ns = sorted(parts)
        first = ns[0]
        if first not in (0, 1):
            bad.append("%s: indices start at %d, expected 0 or 1" % (base, first))
            continue
        expected = list(range(first, first + len(ns)))
        if ns != expected:
            gaps = [i for i in range(first, ns[-1] + 1) if i not in parts]
            bad.append("%s: have %s, missing indices %s" % (base, ns, gaps))
    if bad:
        fail("incomplete split groups (%d):\n  %s" % (len(bad), "\n  ".join(bad)))
    bases = {min(p) for p in groups.values()}
    if len(bases) > 1:
        fail("split groups use mixed index bases: %s" % sorted(bases))
    idx_base = bases.pop() if bases else None
    log("PLAN: .splitN indices are %s-based across all %d groups" % (idx_base, len(groups)))
    return whole, groups, idx_base


def unpack(zf, whole, groups, outdir):
    os.makedirs(outdir, exist_ok=True)
    files = []
    merged_parts = 0

    for info in sorted(whole, key=lambda i: i.filename):
        dst = os.path.join(outdir, info.filename)
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        with zf.open(info) as src, open(dst, "wb") as out:
            while True:
                b = src.read(1 << 20)
                if not b:
                    break
                out.write(b)
        size = os.path.getsize(dst)
        if size != info.file_size:
            fail("size mismatch for %s: on disk %d, zip %d" % (info.filename, size, info.file_size))
        files.append({"path": info.filename, "size": size, "sha256": sha256_file(dst),
                      "source": "whole"})

    group_report = []
    for base in sorted(groups):
        parts = groups[base]
        ns = sorted(parts)
        zip_sum = sum(parts[n].file_size for n in ns)
        dst = os.path.join(outdir, base)
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        written = 0
        with open(dst, "wb") as out:
            for n in ns:
                with zf.open(parts[n]) as src:
                    while True:
                        b = src.read(1 << 20)
                        if not b:
                            break
                        out.write(b)
                        written += len(b)
        size = os.path.getsize(dst)
        if size != zip_sum or written != zip_sum:
            fail("merged size mismatch for %s: written %d, on disk %d, zip central dir %d"
                 % (base, written, size, zip_sum))
        merged_parts += len(ns)
        files.append({"path": base, "size": size, "sha256": sha256_file(dst),
                      "source": "merged", "parts": len(ns)})
        group_report.append({"path": base, "parts": len(ns),
                             "part_sizes": [parts[n].file_size for n in ns],
                             "size": size, "zip_sum": zip_sum})
        log("merged %s <- %d parts (%d bytes)" % (base, len(ns), size))

    return files, group_report, merged_parts


# ---------------------------------------------------------------- step 2: decrypt

def tea_decrypt_block(block, k):
    v0, v1 = struct.unpack(">II", block)
    s = SUM0
    for _ in range(ROUNDS):
        v1 = (v1 - ((((v0 << 4) + k[2]) & 0xFFFFFFFF) ^ (v0 + s) ^ ((v0 >> 5) + k[3]))) & 0xFFFFFFFF
        v0 = (v0 - ((((v1 << 4) + k[0]) & 0xFFFFFFFF) ^ (v1 + s) ^ ((v1 >> 5) + k[1]))) & 0xFFFFFFFF
        s = (s - DELTA) & 0xFFFFFFFF
    return struct.pack(">II", v0, v1)


def tea_decrypt_bytes(payload, k):
    if len(payload) % 8:
        fail("payload length %d is not a multiple of 8" % len(payload))
    out = bytearray(len(payload))
    for i in range(0, len(payload), 8):
        out[i:i + 8] = tea_decrypt_block(payload[i:i + 8], k)
    return bytes(out)


def pe_checks(plain):
    """Return dict of structural facts; never raises."""
    res = {"size": len(plain)}
    res["mz"] = plain[:2] == b"MZ"
    if len(plain) >= 0x40:
        e_lfanew = struct.unpack("<I", plain[0x3C:0x40])[0]
        res["e_lfanew"] = e_lfanew
        res["pe_sig"] = e_lfanew + 4 <= len(plain) and plain[e_lfanew:e_lfanew + 4] == b"PE\0\0"
        # optional header magic: 0x10b PE32, 0x20b PE32+
        res["pe32"] = (res["pe_sig"] and e_lfanew + 26 <= len(plain)
                       and struct.unpack("<H", plain[e_lfanew + 24:e_lfanew + 26])[0] == 0x10B)
    else:
        res["e_lfanew"] = None
        res["pe_sig"] = False
        res["pe32"] = False
    res["bsjb"] = plain.find(b"BSJB") >= 0
    res["bsjb_offset"] = plain.find(b"BSJB")
    return res


def decrypt_dll(path):
    data = open(path, "rb").read()
    size = len(data)
    info = {"path": DLL_REL, "encrypted_size": size,
            "encrypted_sha256": hashlib.sha256(data).hexdigest()}

    if data[-8:] != MARKER:
        info["decrypted"] = False
        info["reason"] = "tail marker <J3Tech> not found; file left encrypted"
        log("DECRYPT: marker missing, file not decrypted")
        return info

    if (size - 24) % 8:
        fail("%s: (len-24) = %d is not a multiple of 8" % (DLL_REL, size - 24))

    payload = data[:-24]
    key = struct.unpack("<4I", data[-24:-8])
    info["key"] = " ".join("%08x" % x for x in key)
    info["payload_len"] = len(payload)
    log("DECRYPT: size=%d payload=%d key=%s" % (size, len(payload), info["key"]))

    plain = tea_decrypt_bytes(payload, key)
    padding = plain[-1]
    info["padding"] = padding
    if not 1 <= padding <= 8:
        fail("%s: invalid padding byte %d (expected 1..8)" % (DLL_REL, padding))
    body = plain[:-padding]
    info["plain_len"] = len(body)
    info["plain_sha256"] = hashlib.sha256(body).hexdigest()

    checks = pe_checks(body)
    info["checks"] = checks
    info["first32_hex"] = body[:32].hex()
    info["decrypted"] = bool(checks["mz"] and checks["pe_sig"] and checks["bsjb"])

    if not info["decrypted"]:
        info["reason"] = "decrypted payload failed MZ/PE/BSJB validation; decrypted file NOT written"
        log("DECRYPT: validation failed: %s" % json.dumps(checks))
        return info

    # preserve the encrypted original next to it, then overwrite the canonical path
    enc_path = path + ".enc"
    with open(enc_path, "wb") as f:
        f.write(data)
    with open(path, "wb") as f:
        f.write(body)
    log("DECRYPT: OK mz=%s pe=%s bsjb@%s padding=%d plain=%d sha256=%s"
        % (checks["mz"], checks["pe_sig"], checks["bsjb_offset"], padding, len(body),
           info["plain_sha256"]))
    log("DECRYPT: encrypted original kept at %s.enc" % DLL_REL)
    return info


# ---------------------------------------------------------------- status file

def update_status(path, block):
    begin, end = "<!-- e1:begin -->", "<!-- e1:end -->"
    text = ""
    if os.path.exists(path):
        text = open(path, encoding="utf-8").read()
    block = begin + "\n" + block.rstrip() + "\n" + end
    if begin in text and end in text:
        head, rest = text.split(begin, 1)
        _, tail = rest.split(end, 1)
        text = head + block + tail
    else:
        text = text.rstrip() + ("\n\n" if text.strip() else "") + block + "\n"
    with open(path, "w", encoding="utf-8") as f:
        f.write(text)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--apk", required=True)
    ap.add_argument("--out", required=True)
    ap.add_argument("--manifest", required=True)
    ap.add_argument("--status-file", default=None,
                    help="markdown file to update with the E1 result block")
    args = ap.parse_args()

    apk = os.path.abspath(args.apk)
    outdir = os.path.abspath(args.out)
    if not os.path.isfile(apk):
        fail("APK not found: %s" % apk)

    apk_sha = sha256_file(apk)
    apk_size = os.path.getsize(apk)
    log("APK %s size=%d sha256=%s" % (apk, apk_size, apk_sha))

    zf = zipfile.ZipFile(apk)
    infos = zf.infolist()
    n_entries = len(infos)
    n_files = len([i for i in infos if not i.is_dir()])
    log("ZIP: %d entries, %d file entries, %d directory entries"
        % (n_entries, n_files, n_entries - n_files))

    whole, groups, idx_base = plan_entries(zf)
    log("PLAN: %d whole files, %d split groups, %d split parts"
        % (len(whole), len(groups), sum(len(p) for p in groups.values())))

    files, group_report, merged_parts = unpack(zf, whole, groups, outdir)
    zf.close()

    logical = len(whole) + len(groups)
    log("UNPACK: %d logical files, %d merged groups / %d parts" % (logical, len(groups), merged_parts))

    # landmarks
    found = {}
    for rel, expect in LANDMARKS.items():
        p = os.path.join(outdir, rel)
        got = os.path.getsize(p) if os.path.exists(p) else None
        found[rel] = {"expected": expect, "actual": got,
                      "ok": got == expect}
        if got is None:
            log("LANDMARK MISSING: %s" % rel)
        elif got != expect:
            log("LANDMARK MISMATCH: %s expected %d, got %d" % (rel, expect, got))
        else:
            log("LANDMARK OK: %s = %d" % (rel, got))

    shared = next((g for g in group_report if g["path"] == "assets/bin/Data/sharedassets2.assets"), None)
    log("FACT: sharedassets2.assets parts = %s" % (shared["parts"] if shared else "not split"))

    dll_info = decrypt_dll(os.path.join(outdir, DLL_REL))

    manifest = {
        "generated": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
        "generator": "tools/prepare_export.py",
        "apk": {"path": os.path.basename(apk), "size": apk_size, "sha256": apk_sha},
        "summary": {
            "zip_entries": n_entries,
            "zip_file_entries": n_files,
            "logical_files": logical,
            "whole_files": len(whole),
            "split_groups": len(groups),
            "split_parts": merged_parts,
            "split_index_base": idx_base,
            "total_unpacked_bytes": sum(f["size"] for f in files),
            "sharedassets2_assets_parts": shared["parts"] if shared else 0,
        },
        "landmarks": found,
        "split_groups": group_report,
        "files": files,
        "assembly_csharp": dll_info,
    }
    os.makedirs(os.path.dirname(os.path.abspath(args.manifest)), exist_ok=True)
    with open(args.manifest, "w", encoding="utf-8") as f:
        json.dump(manifest, f, indent=1, ensure_ascii=False)
        f.write("\n")
    log("MANIFEST: %s (%d file records)" % (args.manifest, len(files)))

    with open(os.path.join(outdir, "prepare.log"), "w", encoding="utf-8") as f:
        f.write("\n".join(LOG) + "\n")

    if args.status_file:
        c = dll_info.get("checks", {})
        lines = [
            "## E1 - export result (generated by tools/prepare_export.py)",
            "",
            "| item | value |",
            "|---|---|",
            "| APK sha256 | `%s` |" % apk_sha,
            "| APK size | %d |" % apk_size,
            "| zip entries / file entries | %d / %d |" % (n_entries, n_files),
            "| logical files | %d |" % logical,
            "| split groups / parts | %d / %d |" % (len(groups), merged_parts),
            "| `.splitN` index base (fact) | %s |" % idx_base,
            "| `sharedassets2.assets` parts (fact) | %d |" % (shared["parts"] if shared else 0),
            "| `Assembly-CSharp.dll` encrypted size / sha256 | %d / `%s` |"
            % (dll_info["encrypted_size"], dll_info["encrypted_sha256"]),
            "| TEA key from tail | `%s` |" % dll_info.get("key", "n/a"),
            "| padding byte | %s |" % dll_info.get("padding", "n/a"),
            "| decrypted length | %s |" % dll_info.get("plain_len", "n/a"),
            "| decrypted sha256 | `%s` |" % dll_info.get("plain_sha256", "n/a"),
            "| MZ / PE / BSJB | %s / %s / %s |" % (c.get("mz"), c.get("pe_sig"),
                                                   ("BSJB@0x%x" % c["bsjb_offset"]) if c.get("bsjb") else False),
            "",
            "Landmarks (expected -> actual):",
            "",
        ]
        for rel, v in found.items():
            lines.append("- `%s`: %d -> %s %s" % (rel, v["expected"], v["actual"],
                                                  "OK" if v["ok"] else "**MISMATCH**"))
        update_status(args.status_file, "\n".join(lines))

    print("\n== SUMMARY ==")
    print("entries=%d files=%d logical=%d groups=%d parts=%d sharedassets2_parts=%s dll_decrypted=%s"
          % (n_entries, n_files, logical, len(groups), merged_parts,
             shared["parts"] if shared else 0, dll_info.get("decrypted")))
    if not dll_info.get("decrypted"):
        print("DECRYPTION FAILED - see manifest assembly_csharp section")
        sys.exit(3)


if __name__ == "__main__":
    main()
