namespace DaliMaster.Core.Dali;

public static class DaliOpcode
{
    // Comandi con livello/arco 
    public const byte Off            = 0x00;
    public const byte Up             = 0x01;
    public const byte Down           = 0x02;
    public const byte StepUp         = 0x03;
    public const byte StepDown       = 0x04;
    public const byte RecallMax       = 0x05;
    public const byte RecallMin       = 0x06;
    public const byte StepDownOff     = 0x07;
    public const byte OnStepUp        = 0x08;
    public const byte GotoLastLevel   = 0x0A;
    public const byte GotoSceneBase   = 0x10; 

    // Comandi di configurazione
    public const byte Reset                   = 0x20;
    public const byte StoreDtrAsMax           = 0x2A;
    public const byte StoreDtrAsMin           = 0x2B;
    public const byte StoreDtrAsFailure       = 0x2C;
    public const byte StoreDtrAsPowerOn       = 0x2D;
    public const byte StoreDtrAsFadeTime      = 0x2E;
    public const byte StoreDtrAsFadeRate      = 0x2F;
    public const byte StoreSceneBase          = 0x40; 
    public const byte RemoveSceneBase         = 0x50; 
    public const byte AddToGroupBase          = 0x60; 
    public const byte RemoveFromGroupBase     = 0x70; 
    public const byte StoreDtrAsShortAddress  = 0x80;

    // Query 
    public const byte QueryStatus            = 0x90;
    public const byte QueryControlGearPresent= 0x91;
    public const byte QueryMissingShortAddr  = 0x96;
    public const byte QueryVersionNumber     = 0x97;
    public const byte QueryDeviceType        = 0x99;
    public const byte QueryActualLevel       = 0xA0;
    public const byte QueryMaxLevel          = 0xA1;
    public const byte QueryMinLevel          = 0xA2;
    public const byte QueryPowerOnLevel      = 0xA3;
    public const byte QuerySystemFailureLevel= 0xA4;
    public const byte QueryFadeTimeRate      = 0xA5;
    public const byte QueryContentDtr0       = 0x98;
    public const byte QueryContentDtr1       = 0x9C;
    public const byte QueryContentDtr2       = 0x9D;
    public const byte ReadMemoryLocation     = 0xC5; 
    public const byte QueryGroups0_7         = 0xC0;
    public const byte QueryGroups8_15        = 0xC1;
    public const byte QuerySceneLevelBase    = 0xB0; 

    // Special commands
    public const byte SpTerminate    = 0xA1;
    public const byte SpDtr0         = 0xA3;
    public const byte SpInitialise   = 0xA5;
    public const byte SpRandomise    = 0xA7;
    public const byte SpCompare      = 0xA9;
    public const byte SpWithdraw     = 0xAB;
    public const byte SpSearchAddrH  = 0xB1;
    public const byte SpSearchAddrM  = 0xB3;
    public const byte SpSearchAddrL  = 0xB5;
    public const byte SpProgramShort = 0xB7;
    public const byte SpVerifyShort  = 0xB9;
    public const byte SpQueryShort   = 0xBB;
    public const byte SpDtr1         = 0xC3;
    public const byte SpDtr2         = 0xC5;
}
