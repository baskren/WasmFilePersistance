function WasmFilePersistance_IdbfsEnabled() {
    return typeof Module !== 'undefined'
        && Module.FS !== 'undefined'
        && Module.FS.filesystems  !== 'undefined'
        && Module.FS.filesystems.IDBFS !== 'undefined';
}
