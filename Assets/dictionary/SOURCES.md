# Name dictionaries: where they came from

Fetched 2026-12-17 (mtar_dictionary.txt on 2026-12-19, same commit; mesh_group_dictionary.txt on 2026-12-31 from a later commit, `bf81b795e83efa2b24e1300684f71f6a0c7fd878`) from the `kapuragu/mgsv-lookup-strings` fork of `TinManTex/mgsv-lookup-strings`, pinned to commit
`c26cd1baaacf9764420f8f509e3e626c1cf3d57f` ("tpp and mgo dictionaries complete", 2026-12-16). The files are byte
copies; nothing was edited or merged, except `mesh_group_dictionary.txt`, which is a selection.

| File | Source path | Lines | Bytes | sha256 (first 16) | Used for |
| --- | --- | --- | --- | --- | --- |
| `qar_dictionary.txt` | `GzsTool/qar_dictionary.txt` | 63,805 | 4,279,875 | `29dc369d1f1dece3` | QAR path names, TPP + MGO (+ GZ and others). Hash with `Hashing.HashFileName`. |
| `gzs_dictionary.txt` | `GzsTool/gzs_dictionary.txt` | 4,703 | 338,395 | `4e1a2bbbc3cb1e8b` | Ground Zeroes g0s path names. Hash with `Hashing.HashFileNameLegacy`. 19 lines are not in `qar_dictionary.txt`, so keep both. |
| `fpk_dictionary.txt` | `fpk/fpk_dictionary.txt` | 1,659 | 132,145 | `b6e920d3cccd3a2e` | FPK entries whose name is stored only as an MD5 (Ground Zeroes only; TPP fpks store every name in plain text). |
| `mtar_dictionary.txt` | `MtarTool/mtar_dictionary.txt` | 10,853 | 791,709 | `dfd02c4f1fbc6d2d` | Motion clip (.gani) path names inside .mtar archives, TPP + MGO + GZ (+ some Survive). Added 2026-12-19 for Stage 3b: names 1,637 of 1,638 TPP soldier clips and all 1,160 GZ soldier clips (`MOTIONCAT_CLIPS=Soldier`). Not embedded in the mount yet. |
| `mesh_group_dictionary.txt` | `FmdlTool/fmdl_dictionary.txt`, only the lines that name a mesh group of a TPP model with several | 2,984 | 52,459 | `5cf3637876707114` | Names of props' body groups. Hash with `FmdlNames.Hash`. |

URLs (raw, pinned):

- https://raw.githubusercontent.com/kapuragu/mgsv-lookup-strings/c26cd1baaacf9764420f8f509e3e626c1cf3d57f/GzsTool/qar_dictionary.txt
- https://raw.githubusercontent.com/kapuragu/mgsv-lookup-strings/c26cd1baaacf9764420f8f509e3e626c1cf3d57f/GzsTool/gzs_dictionary.txt
- https://raw.githubusercontent.com/kapuragu/mgsv-lookup-strings/c26cd1baaacf9764420f8f509e3e626c1cf3d57f/fpk/fpk_dictionary.txt
- https://raw.githubusercontent.com/kapuragu/mgsv-lookup-strings/c26cd1baaacf9764420f8f509e3e626c1cf3d57f/MtarTool/mtar_dictionary.txt

`fpk_dictionary.txt` is identical to upstream `TinManTex/mgsv-lookup-strings` at `0d50b08a0e348e270abfff1c97cebf4454ac2b83`
(2023-06-28); the two `GzsTool/` files are newer in the fork.

Format: plain ASCII, LF line endings, one path per line, no blank lines, no duplicates. QAR lines have no extension
(`/Assets/tpp/chara/sna/Scenes/sna0_main0_def`); the extension comes from the hash. FPK lines are full paths with
extension, matched by MD5 of the line.

## Licence status

**No licence.** Neither `TinManTex/mgsv-lookup-strings` nor the `kapuragu` fork has a LICENSE file or a licence
statement. The files are community-gathered lists of file paths. Treat them as "all rights reserved, used with
community expectation". The repository was made public on 2026-12-26 with these lists included, by the owner's
choice; they are byte copies of the public upstream files, credited above.

Licence-clean fallback if that matters later: `Atvaark/GzsTool` (MIT) ships `qar_dictionary.txt` (50,817 lines) and
`fpk_dictionary.txt` (2,062 lines) at commit `384cb81155ada82716c21b95035b5306b1c0d9cf`. Measured on this install it
names 82.1% of TPP path hashes (70.0% of texture paths) and 78.6% of GZ hashed fpk names, against 100% and 95.7% for
the files above. See `docs/STAGE0_RESEARCH.md`.
