using System.Text.Json.Serialization;
using Microsoft.JSInterop;
using SpawnDev.BlazorJS;
using SpawnDev.BlazorJS.JSObjects;

namespace SpawnDev.BlazorJS.TangoADB
{
    /// <summary>Linux file type codes used by the sync stat results.</summary>
    public enum LinuxFileType
    {
        /// <summary>Directory.</summary>
        Directory = 4,
        /// <summary>Regular file.</summary>
        File = 8,
        /// <summary>Symbolic link.</summary>
        Link = 10,
    }

    /// <summary>
    /// Metadata for a file or directory on the device. Wraps the <c>AdbSyncStat</c> shape.
    /// Note: <see cref="Size"/>/<see cref="Mtime"/> are 64-bit (the v2 stat returns BigInt).
    /// </summary>
    public class AdbSyncStat : JSObject
    {
        /// <summary>Deserialization constructor.</summary>
        public AdbSyncStat(IJSInProcessObjectReference _ref) : base(_ref) { }
        /// <summary>The raw mode bits.</summary>
        public int Mode => JSRef!.Get<int>("mode");
        /// <summary>The file size in bytes. (Android 11+ returns this as a JS BigInt; read via SpawnDev's <see cref="BigInt{T}"/> which converts implicitly to long.)</summary>
        public long Size => JSRef!.Get<BigInt<long>>("size");
        /// <summary>The modification time (unix seconds). Read via <see cref="BigInt{T}"/> (BigInt on the v2 stat).</summary>
        public long Mtime => JSRef!.Get<BigInt<long>>("mtime");
        /// <summary>The file type.</summary>
        public LinuxFileType Type => (LinuxFileType)JSRef!.Get<int>("type");
        /// <summary>The permission bits.</summary>
        public int Permission => JSRef!.Get<int>("permission");
    }

    /// <summary>An entry returned by <see cref="AdbSync.Readdir"/> - a stat plus a name.</summary>
    public class AdbSyncEntry : AdbSyncStat
    {
        /// <summary>Deserialization constructor.</summary>
        public AdbSyncEntry(IJSInProcessObjectReference _ref) : base(_ref) { }
        /// <summary>The entry name (not the full path).</summary>
        public string Name => JSRef!.Get<string>("name");
    }

    /// <summary>Options for <see cref="AdbSync.Write"/>. <c>File</c> is a live readable byte stream.</summary>
    public class AdbSyncWriteOptions
    {
        /// <summary>The full destination path on the device.</summary>
        [JsonPropertyName("filename")]
        public string Filename { get; set; } = "";
        /// <summary>The file content (a <c>ReadableStream&lt;Uint8Array&gt;</c>).</summary>
        [JsonPropertyName("file")]
        public JSObject? File { get; set; }
        /// <summary>The Linux file type (defaults to a regular file).</summary>
        [JsonPropertyName("type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Type { get; set; }
        /// <summary>The permission bits (e.g. 0o644).</summary>
        [JsonPropertyName("permission")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Permission { get; set; }
        /// <summary>The modification time (unix seconds).</summary>
        [JsonPropertyName("mtime")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public long? Mtime { get; set; }
        /// <summary>When true, do not actually write (dry run).</summary>
        [JsonPropertyName("dryRun")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? DryRun { get; set; }
    }

    /// <summary>
    /// File transfer over the ADB sync service (push/pull/list/stat). Obtain via <see cref="Adb.Sync"/>;
    /// call <see cref="Release"/> when finished. Wraps <c>AdbSync</c> from @yume-chan/adb.
    /// </summary>
    public class AdbSync : JSObject
    {
        /// <summary>Deserialization constructor.</summary>
        public AdbSync(IJSInProcessObjectReference _ref) : base(_ref) { }
        /// <summary>True if the device supports the v2 stat (full metadata).</summary>
        public bool SupportsStat => JSRef!.Get<bool>("supportsStat");
        /// <summary>True if the device supports the v2 directory listing.</summary>
        public bool SupportsListV2 => JSRef!.Get<bool>("supportsListV2");
        /// <summary>True if push creates parent directories.</summary>
        public bool FixedPushMkdir => JSRef!.Get<bool>("fixedPushMkdir");
        /// <summary>True if the device supports the v2 send/receive.</summary>
        public bool SupportsSendReceiveV2 => JSRef!.Get<bool>("supportsSendReceiveV2");
        /// <summary>Stats a path without following symlinks.</summary>
        public Task<AdbSyncStat> Lstat(string path) => JSRef!.CallAsync<AdbSyncStat>("lstat", path);
        /// <summary>Stats a path, following symlinks.</summary>
        public Task<AdbSyncStat> Stat(string path) => JSRef!.CallAsync<AdbSyncStat>("stat", path);
        /// <summary>Returns true if the path is (or links to) a directory.</summary>
        public Task<bool> IsDirectory(string path) => JSRef!.CallAsync<bool>("isDirectory", path);
        /// <summary>Lists the entries of a directory.</summary>
        public Task<AdbSyncEntry[]> Readdir(string path) => JSRef!.CallAsync<AdbSyncEntry[]>("readdir", path);
        /// <summary>Opens a readable byte stream of a file on the device (pull).</summary>
        public ReadableStream Read(string filename) => JSRef!.Call<ReadableStream>("read", filename);
        /// <summary>Writes a file to the device (push), overwriting if it exists.</summary>
        public Task Write(AdbSyncWriteOptions options) => JSRef!.CallVoidAsync("write", options);
        /// <summary>Releases the sync session on the device (the JS <c>dispose()</c>; distinct from <see cref="JSObject.Dispose()"/>).</summary>
        public Task Release() => JSRef!.CallVoidAsync("dispose");
    }
}
