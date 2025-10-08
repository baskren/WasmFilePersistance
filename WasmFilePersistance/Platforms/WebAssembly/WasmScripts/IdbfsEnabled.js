function WasmFilePersistance_IdbfsEnabled() {
    return typeof Module !== 'undefined' && Module.FS && Module.FS.filesystems && Module.FS.filesystems.IDBFS;
}
