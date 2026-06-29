using Microsoft.JSInterop;
using SpawnDev.BlazorJS;

namespace SpawnDev.BlazorJS.TangoADB
{
    /// <summary>
    /// Base for ADB command services that hold a reference to their owning <see cref="Adb"/>.
    /// Wraps <c>AdbServiceBase</c> from @yume-chan/adb.
    /// </summary>
    public class AdbServiceBase : JSObject
    {
        /// <summary>Deserialization constructor.</summary>
        public AdbServiceBase(IJSInProcessObjectReference _ref) : base(_ref) { }
    }
}
