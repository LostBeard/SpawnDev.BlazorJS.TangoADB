using Microsoft.JSInterop;
using SpawnDev.BlazorJS;
using SpawnDev.BlazorJS.JSObjects;

namespace SpawnDev.BlazorJS.TangoADB
{
    /// <summary>
    /// A running subprocess started with the "none" (legacy) protocol - stdout and stderr are merged.
    /// Wraps <c>AdbNoneProtocolProcess</c> from @yume-chan/adb.
    /// </summary>
    public class AdbNoneProtocolProcess : JSObject
    {
        /// <summary>Deserialization constructor.</summary>
        public AdbNoneProtocolProcess(IJSInProcessObjectReference _ref) : base(_ref) { }
        /// <summary>The process stdin (client -&gt; process).</summary>
        public WritableStream Stdin => JSRef!.Get<WritableStream>("stdin");
        /// <summary>Merged stdout + stderr (process -&gt; client).</summary>
        public ReadableStream Output => JSRef!.Get<ReadableStream>("output");
        /// <summary>A task that completes when the process exits.</summary>
        public Task Exited => JSRef!.GetVoidAsync("exited");
        /// <summary>Kills the process.</summary>
        public Task Kill() => JSRef!.CallVoidAsync("kill");
    }

    /// <summary>
    /// Spawns subprocesses using the "none" (legacy) protocol. Reached via
    /// <see cref="AdbSubprocessService.NoneProtocol"/>. Wraps <c>AdbNoneProtocolSubprocessService</c>.
    /// </summary>
    public class AdbNoneProtocolSubprocessService : JSObject
    {
        /// <summary>Deserialization constructor.</summary>
        public AdbNoneProtocolSubprocessService(IJSInProcessObjectReference _ref) : base(_ref) { }
        /// <summary>Spawns a command (as a single command line).</summary>
        public Task<AdbNoneProtocolProcess> Spawn(string command) => JSRef!.CallAsync<AdbNoneProtocolProcess>("spawn", command);
        /// <summary>Spawns a command (as argv).</summary>
        public Task<AdbNoneProtocolProcess> Spawn(string[] command) => JSRef!.CallAsync<AdbNoneProtocolProcess>("spawn", command);
        /// <summary>Runs a command to completion and returns the merged output bytes.</summary>
        public Task<Uint8Array> SpawnWait(string command) => JSRef!.CallAsync<Uint8Array>("spawnWait", command);
        /// <summary>Runs a command to completion and returns the merged output as text.</summary>
        public Task<string> SpawnWaitText(string command) => JSRef!.CallAsync<string>("spawnWaitText", command);
        /// <summary>Opens an interactive pseudo-terminal.</summary>
        public Task<JSObject> Pty(string? command = null) => command == null ? JSRef!.CallAsync<JSObject>("pty") : JSRef!.CallAsync<JSObject>("pty", command);
    }

    /// <summary>
    /// Spawns subprocesses using the shell v2 protocol (separate stdout/stderr, exit codes).
    /// Reached via <see cref="AdbSubprocessService.ShellProtocol"/> when supported.
    /// Wraps <c>AdbShellProtocolSubprocessService</c>.
    /// </summary>
    public class AdbShellProtocolSubprocessService : JSObject
    {
        /// <summary>Deserialization constructor.</summary>
        public AdbShellProtocolSubprocessService(IJSInProcessObjectReference _ref) : base(_ref) { }
        /// <summary>True if the device supports the shell v2 protocol.</summary>
        public bool IsSupported => JSRef!.Get<bool>("isSupported");
        /// <summary>Spawns a command (as a single command line).</summary>
        public Task<JSObject> Spawn(string command) => JSRef!.CallAsync<JSObject>("spawn", command);
        /// <summary>Spawns a command (as argv).</summary>
        public Task<JSObject> Spawn(string[] command) => JSRef!.CallAsync<JSObject>("spawn", command);
        /// <summary>Runs a command to completion and returns the output bytes.</summary>
        public Task<Uint8Array> SpawnWait(string command) => JSRef!.CallAsync<Uint8Array>("spawnWait", command);
        /// <summary>Runs a command to completion and returns the output as text.</summary>
        public Task<string> SpawnWaitText(string command) => JSRef!.CallAsync<string>("spawnWaitText", command);
    }

    /// <summary>
    /// Subprocess service. Reached via <see cref="Adb.Subprocess"/>. Exposes the legacy
    /// (<see cref="NoneProtocol"/>) and shell v2 (<see cref="ShellProtocol"/>) spawners.
    /// Wraps <c>AdbSubprocessService</c> from @yume-chan/adb.
    /// </summary>
    public class AdbSubprocessService : JSObject
    {
        /// <summary>Deserialization constructor.</summary>
        public AdbSubprocessService(IJSInProcessObjectReference _ref) : base(_ref) { }
        /// <summary>The legacy "none" protocol spawner (always available).</summary>
        public AdbNoneProtocolSubprocessService NoneProtocol => JSRef!.Get<AdbNoneProtocolSubprocessService>("noneProtocol");
        /// <summary>The shell v2 protocol spawner, or null if the device doesn't support it.</summary>
        public AdbShellProtocolSubprocessService? ShellProtocol => JSRef!.Get<AdbShellProtocolSubprocessService?>("shellProtocol");
    }
}
