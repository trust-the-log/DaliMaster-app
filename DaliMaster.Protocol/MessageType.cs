namespace DaliMaster.Protocol;

public enum MessageType : byte
{
    // Infrastruttura
    Ping          = 0x01,
    Info          = 0x02,
    Reboot        = 0x03,

    // DALI primitive
    DaliSend      = 0x10,

    // Scan
    ScanStart     = 0x20,
    ScanAbort     = 0x21,

    // Commissioning
    CommStart     = 0x30,
    CommAssign    = 0x31,
    CommSkip      = 0x32,
    CommFinish    = 0x33,
    CommStatus    = 0x34,

    // Monitor bus
    MonitorStart  = 0x40,
    MonitorStop   = 0x41,

    // Storage / backup
    LampList      = 0x50,
    LampSave      = 0x51,
    LampClearAll  = 0x52,

    // Rete
    NetGet        = 0x60,
    NetSetSta     = 0x61,
    NetSetAp      = 0x62,

    // OTA
    OtaBegin      = 0x70,
    OtaData       = 0x71,
    OtaEnd        = 0x72,
    OtaAbort      = 0x73,

    // Eventi asincroni
    EvtLog        = 0x80,
    EvtMonitor    = 0x81,
    EvtScanHit    = 0x82,
    EvtScanDone   = 0x83,
    EvtComm       = 0x84,
    EvtHeartbeat  = 0x85,
}

public enum ErrorCode : byte
{
    None        = 0x00,
    BadRequest  = 0x01,
    Busy        = 0x02,    
    NotFound    = 0x03,
    BusError    = 0x04,
    Unsupported = 0x05,
    Internal    = 0x06,
}
