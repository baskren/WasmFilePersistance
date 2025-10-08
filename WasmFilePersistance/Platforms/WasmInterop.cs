using System.Runtime.InteropServices.JavaScript;

namespace WasmFilePersistance;

public static partial class WasmInterop
{
    [JSImport("globalThis.WasmFilePersistance_IdbfsEnabled")]
    public static partial bool IsIdbfsEnabled();
}
