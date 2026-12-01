# Il2CppDumperApp (Android port scaffold)

A .NET MAUI Android front-end that reuses `Il2CppDumper.Core` from
https://github.com/AndnixSH/Il2CppDumper instead of rewriting the IL2CPP
parsing logic.

## What's done
- Full Android UI: pick an APK/XAPK/ZIP, choose an ABI, run the dump,
  see a live log, and share the result as a zip via the Android share sheet.
- A mode switch for **manual input**: pick `libil2cpp.so` (or
  `GameAssembly.dll`, etc) and `global-metadata.dat` as two separate files
  instead of a package — useful when auto-detect can't find them inside an
  APK, or you already extracted them yourself (e.g. with GameGuardian on a
  protected binary, per the upstream README's "This file may be protected"
  note).
- File picking uses the Storage Access Framework (`FilePicker.PickAsync`),
  so no broad storage permission / "All files access" is required.
- Manifest, project file (`net10.0-android`), and a `ProjectReference` to
  `Il2CppDumper.Core` wired up.

## What you need to finish
**`CoreDumperBridge.RunDump` and `RunDumpManual`** are both stubs. I could not confirm
`Il2CppDumper.Core`'s exact public entry-point class/method name — GitHub
blocks automated fetching of this repo's raw source files, and the README
only documents the CLI's command-line arguments, not Core's internal API.

To finish it:
1. Open your clone of the repo, look at `Il2CppDumper.CLI/Program.cs`. It
   already parses args like `game.apk --arch arm64-v8a -o outDir` and calls
   into `Il2CppDumper.Core` to do the actual work — copy that call.
2. Paste the equivalent call into `CoreDumperBridge.cs` where marked.
3. If Core supports a progress/log callback, wire it into the `log`
   parameter so the UI updates live instead of only at the end.

This should be a 10-20 line change per method once you're looking at the
real source, not a rewrite — everything else here already compiles against
Core as a plain project reference.

One extra thing worth knowing for manual mode: if Core's auto-search for
`CodeRegistration`/`MetadataRegistration` fails on a protected binary, the
CLI normally prompts for those two hex addresses on the console. There's no
console on Android, so add two optional text fields to the manual-mode
panel and pass them through to `RunDumpManual` instead of letting Core block
waiting for input that will never come.

## Folder layout
Drop this folder next to the cloned repo so the relative `ProjectReference`
in `Il2CppDumperApp.csproj` resolves:

```
Il2CppDumper/                 <- your clone of AndnixSH/Il2CppDumper
  Il2CppDumper.Core/
  Il2CppDumper.CLI/
  Il2CppDumper.GUI/
  Il2CppDumperApp/             <- this folder
```

If `Il2CppDumper.Core` targets a different TFM than `net10.0` in your
checkout, change `<TargetFramework>` in `Il2CppDumperApp.csproj` to match
(e.g. `net9.0-android`, `net8.0-android`).

## Build steps
```bash
# one-time setup
dotnet workload install maui-android

# build & deploy a debug build to a connected device/emulator
cd Il2CppDumperApp
dotnet build -t:Run -f net10.0-android

# produce a real, installable .apk
dotnet publish -f net10.0-android -c Release
# -> bin/Release/net10.0-android/publish/*-Signed.apk (debug-signed; see below)
```

For a release build you'll want your own keystore instead of the default
debug signing — see Microsoft's MAUI Android signing docs
(`dotnet publish ... -p:AndroidKeyStore=true -p:AndroidSigningKeyStore=...`).

## Notes
- Il2CppDumper only applies to **Unity IL2CPP** games/apps. If the APK
  you're targeting is Unreal Engine (like your GTA SA DE project), this
  tool and this app won't find anything to dump — that project needs a
  UE4-specific dumper instead.
- This was written as source for you to build locally; no compiled `.apk`
  binary is included since there's no network access or Android build
  toolchain available in the sandbox that generated this scaffold.
