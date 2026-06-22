namespace DaliMaster.Core.Dali;

public static class DaliCommands
{
    // ── Controllo livello ────────────────────────────────────────────────────
    public static DaliFrame SetLevel(int addr, int level)   => new(DaliAddress.ShortLevel(addr), (byte)level);
    public static DaliFrame On(int addr)                    => DaliFrame.Cmd16(DaliAddress.ShortCommand(addr), DaliOpcode.RecallMax);
    public static DaliFrame Off(int addr)                   => DaliFrame.Cmd16(DaliAddress.ShortCommand(addr), DaliOpcode.Off);
    public static DaliFrame RecallMin(int addr)             => DaliFrame.Cmd16(DaliAddress.ShortCommand(addr), DaliOpcode.RecallMin);
    public static DaliFrame GotoScene(int addr, int scene)  => DaliFrame.Cmd16(DaliAddress.ShortCommand(addr), (byte)(DaliOpcode.GotoSceneBase | (scene & 0x0F)));
    public static DaliFrame BroadcastOff()                  => DaliFrame.Cmd16(DaliAddress.BroadcastCommand, DaliOpcode.Off);

    public static DaliFrame GroupSetLevel(int g, int level) => new(DaliAddress.GroupLevel(g), (byte)level);
    public static DaliFrame GroupOn(int g)                  => DaliFrame.Cmd16(DaliAddress.GroupCommand(g), DaliOpcode.RecallMax);
    public static DaliFrame GroupOff(int g)                 => DaliFrame.Cmd16(DaliAddress.GroupCommand(g), DaliOpcode.Off);

    // ── DTR0 (parametro) ───────────────────────────────────────────────────────
    public static DaliFrame SetDtr0(int value)              => DaliFrame.Cmd16(DaliOpcode.SpDtr0, (byte)value);

    // ── Indirizzo breve manuale (sequenza: SetDtr0 + ProgramShort, twice) ──────
    public static DaliFrame[] SetShortAddress(int addr) => new[]
    {
        DaliFrame.Cmd16(DaliOpcode.SpDtr0, (byte)(((addr << 1) | 1) & 0xFF), twice: true),
        DaliFrame.Cmd16(DaliOpcode.SpProgramShort, (byte)(((addr << 1) | 1) & 0xFF), twice: true),
    };

    // ── Gruppi (membership; comandi di configurazione → twice) ─────────────────
    public static DaliFrame AddToGroup(int addr, int g)     => DaliFrame.Cmd16(DaliAddress.ShortCommand(addr), (byte)(DaliOpcode.AddToGroupBase | (g & 0x0F)), twice: true);
    public static DaliFrame RemoveFromGroup(int addr, int g)=> DaliFrame.Cmd16(DaliAddress.ShortCommand(addr), (byte)(DaliOpcode.RemoveFromGroupBase | (g & 0x0F)), twice: true);
    public static DaliFrame QueryGroups0_7(int addr)        => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryGroups0_7);
    public static DaliFrame QueryGroups8_15(int addr)       => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryGroups8_15);

    // ── Scene (store usa DTR0=livello, twice) ──────────────────────────────────
    public static DaliFrame StoreScene(int addr, int scene) => DaliFrame.Cmd16(DaliAddress.ShortCommand(addr), (byte)(DaliOpcode.StoreSceneBase | (scene & 0x0F)), twice: true);
    public static DaliFrame RemoveScene(int addr, int scene)=> DaliFrame.Cmd16(DaliAddress.ShortCommand(addr), (byte)(DaliOpcode.RemoveSceneBase | (scene & 0x0F)), twice: true);
    public static DaliFrame QuerySceneLevel(int addr, int scene) => DaliFrame.Query16(DaliAddress.ShortCommand(addr), (byte)(DaliOpcode.QuerySceneLevelBase | (scene & 0x0F)));

    // ── Query parametri ────────────────────────────────────────────────────────
    public static DaliFrame QueryStatus(int addr)           => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryStatus);
    public static DaliFrame QueryActualLevel(int addr)      => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryActualLevel);
    public static DaliFrame QueryMaxLevel(int addr)         => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryMaxLevel);
    public static DaliFrame QueryMinLevel(int addr)         => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryMinLevel);
    public static DaliFrame QueryPowerOnLevel(int addr)     => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryPowerOnLevel);
    public static DaliFrame QueryFailureLevel(int addr)     => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QuerySystemFailureLevel);
    public static DaliFrame QueryDeviceType(int addr)       => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryDeviceType);

    // ── Scrittura parametri (DTR0 + STORE..., twice) ───────────────────────────
    public static DaliFrame[] SetMaxLevel(int addr, int v)     => StoreParam(addr, v, DaliOpcode.StoreDtrAsMax);
    public static DaliFrame[] SetMinLevel(int addr, int v)     => StoreParam(addr, v, DaliOpcode.StoreDtrAsMin);
    public static DaliFrame[] SetPowerOnLevel(int addr, int v) => StoreParam(addr, v, DaliOpcode.StoreDtrAsPowerOn);
    public static DaliFrame[] SetFailureLevel(int addr, int v) => StoreParam(addr, v, DaliOpcode.StoreDtrAsFailure);

    // ── Discovery / identificazione ────────────────────────────────────────────
    public static DaliFrame QueryControlGearPresent(int addr) => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryControlGearPresent);
    public static DaliFrame QueryVersion(int addr)            => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryVersionNumber);
    public static DaliFrame QueryContentDtr0(int addr)        => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.QueryContentDtr0);

    // Lettura memory bank: DTR1=bank, DTR0=offset, poi READ MEMORY LOCATION (auto-incrementa DTR0).
    public static DaliFrame SetDtr1(int value)        => DaliFrame.Cmd16(DaliOpcode.SpDtr1, (byte)value);
    public static DaliFrame SetDtr2(int value)        => DaliFrame.Cmd16(DaliOpcode.SpDtr2, (byte)value);
    public static DaliFrame ReadMemoryLocation(int addr) => DaliFrame.Query16(DaliAddress.ShortCommand(addr), DaliOpcode.ReadMemoryLocation);

    // ── Indirizzamento manuale di un dispositivo GIÀ indirizzato (re-address) ──
    // INITIALISE limitato al device target, PROGRAM SHORT ADDRESS, TERMINATE.
    public static DaliFrame InitialiseFor(int addr)   => DaliFrame.Cmd16(DaliOpcode.SpInitialise, (byte)(((addr << 1) | 1) & 0xFF), twice: true);
    public static DaliFrame InitialiseAll()           => DaliFrame.Cmd16(DaliOpcode.SpInitialise, 0x00, twice: true);
    public static DaliFrame ProgramShort(int addr)    => DaliFrame.Cmd16(DaliOpcode.SpProgramShort, (byte)(((addr << 1) | 1) & 0xFF), twice: true);
    public static DaliFrame Terminate()               => DaliFrame.Cmd16(DaliOpcode.SpTerminate, 0x00);
    public static DaliFrame VerifyShort(int addr)     => new(DaliOpcode.SpVerifyShort, (byte)(((addr << 1) | 1) & 0xFF)) { ExpectAnswer = true };

    private static DaliFrame[] StoreParam(int addr, int v, byte storeOpcode) => new[]
    {
        SetDtr0(v),
        DaliFrame.Cmd16(DaliAddress.ShortCommand(addr), storeOpcode, twice: true),
    };
}
