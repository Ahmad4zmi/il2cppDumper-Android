namespace Il2CppDumperApp;

/// <summary>
/// This is the single place that talks to Il2CppDumper.Core. Everything else in
/// this project (file picking, UI, zipping/sharing the result) is finished and
/// Android-ready. This one method is a stub because the Core project's exact
/// public entry-point class/method name couldn't be confirmed here — GitHub
/// blocks automated fetching of raw source files, and this project's docs don't
/// show the internal API, only the CLI's command-line argument format.
///
/// To finish this:
///   1. Open Il2CppDumper.CLI/Program.cs in your checkout of the repo.
///   2. It already does exactly what you need: it parses args like
///      "game.apk --arch arm64-v8a -o outDir" and calls into
///      Il2CppDumper.Core to do the dump. Copy that call (the few lines that
///      construct whatever Options/Dumper/Context object Core expects and
///      invoke it) into RunDump below, swapping the parsed CLI args for the
///      parameters this method already receives.
///   3. If Core exposes a logging callback / TextWriter / IProgress&lt;string&gt;,
///      wire it to the `log` callback below so progress shows up in the app's
///      UI live instead of only at the end.
///
/// This indirection is worth keeping even after you fill it in: it keeps all
/// Core-specific code in one file, so future Core updates only need a change
/// here, not throughout the UI.
/// </summary>
internal static class CoreDumperBridge
{
    /// <param name="packagePath">Local filesystem path to the copied APK/XAPK/ZIP.</param>
    /// <param name="outputDir">Directory to write dump.cs / il2cpp.h / DummyDll / etc into.</param>
    /// <param name="abi">"all", "arm64-v8a", "armeabi-v7a", "x86" or "x86_64".</param>
    /// <param name="log">Call this with each line you want shown in the UI.</param>
    /// <returns>0 on success, matching the CLI's documented exit codes (1 = dump failed, 2 = bad args).</returns>
    public static int RunDump(string packagePath, string outputDir, string abi, Action<string> log)
    {
        log($"Input:  {packagePath}");
        log($"Output: {outputDir}");
        log($"ABI:    {abi}");

        // -----------------------------------------------------------------
        // TODO: replace this block with the real call into Il2CppDumper.Core.
        // Example shape (confirm the actual names in Il2CppDumper.CLI/Program.cs
        // before using this — do not assume these names are correct as-is):
        //
        //   var options = new Il2CppDumper.Core.DumpOptions
        //   {
        //       InputPath = packagePath,
        //       OutputDirectory = outputDir,
        //       Arch = abi,
        //   };
        //   var result = Il2CppDumper.Core.Dumper.Run(options);
        //   log(result.Summary);
        //   return result.Success ? 0 : 1;
        // -----------------------------------------------------------------

        throw new NotImplementedException(
            "Wire this up to Il2CppDumper.Core's real entry point — see the comment above.");
    }

    /// <summary>
    /// Manual mode: the binary (libil2cpp.so / GameAssembly.dll / etc) and
    /// global-metadata.dat are already separate files, so there's no package
    /// to unpack first — this maps straight onto the CLI's
    /// "Il2CppDumper &lt;executable-file&gt; &lt;global-metadata&gt; [output] [options]"
    /// form. Same caveat as RunDump above: find the matching call in
    /// Il2CppDumper.CLI/Program.cs and mirror it here.
    /// </summary>
    public static int RunDumpManual(
        string binaryPath, string metadataPath, string outputDir, string abi, Action<string> log)
    {
        log($"Binary:   {binaryPath}");
        log($"Metadata: {metadataPath}");
        log($"Output:   {outputDir}");
        log($"ABI:      {abi}");

        // -----------------------------------------------------------------
        // TODO: real call into Il2CppDumper.Core, manual two-file form. This
        // is the simpler of the two cases to confirm from the CLI source,
        // since the CLI's own examples already show this exact combination:
        //   Il2CppDumper libil2cpp.so global-metadata.dat out
        //   Il2CppDumper libil2cpp.so global-metadata.dat --code-registration 0x... --metadata-registration 0x...
        // Note: if auto-search for CodeRegistration/MetadataRegistration
        // fails (protected/obfuscated binaries), the CLI normally prompts on
        // the console for those two hex addresses — there is no console on
        // Android, so you'll want to add two optional text fields to the UI
        // for them and pass them through here instead of letting Core block
        // waiting for console input.
        // -----------------------------------------------------------------

        throw new NotImplementedException(
            "Wire this up to Il2CppDumper.Core's real entry point — see the comment above.");
    }
}
