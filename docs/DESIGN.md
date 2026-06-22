# DaliMaster — Progettazione Tecnica (v3, sistema completo Firmware + Desktop)

Sistema tipo DALI Cockpit su hardware esistente (ESP32-S3 Waveshare Pico + Pico-DALI2, FW 1.1.0). Un **unico protocollo binario applicativo** su **USB-CDC** e **WiFi/TCP**, connessioni simultanee, OTA, heartbeat, monitor live. Desktop .NET 8 / WPF / WPF-UI / CommunityToolkit.Mvvm.

---

## 1. Analisi firmware esistente (FW 1.1.0)

Moduli presenti e da riusare:
- `dali.c/.h` — bit-bang IEC 62386 (TX GPIO17/RX GPIO14, 1200 baud). API: `dali_send`, `dali_send_twice`, `dali_send_query`, **`dali_send_raw(bits,bytes,wait,*answer)`** (8/16/24), helper level/on/off/identify, primitive commissioning (`dali_initialise/randomise/compare/set_search_addr/program_short_addr/withdraw/query_short_addr`), `dali_bus_lock/unlock` (mutex ricorsivo di sequenza).
- `commissioning.c/.h` — **state machine wizard** (IDLE/SCANNING/WAITING_USER/DONE/ERROR) con binary-search RANDOMISE/COMPARE già testata. API start/assign/skip/finish/get_status.
- `storage.c/.h` — NVS: `lamp_t{addr,active,level,name}`, wifi_cfg, ap_cfg.
- `wifi_manager.c/.h` — AP sempre attivo `DALI-Setup`/`dali1234` @192.168.4.1 + STA opzionale.
- `http_server.c` — REST :80 + web UI LittleFS (status/system/scan-passive/lamps/groups/commissioning/wifi/reboot).
- `usb_hid_dali.c` — HID Tridonic per Cockpit (**verrà sostituito** da CDC, eliminato Cockpit).
- `main.c` — sequenza init: NVS→DALI→WiFi→HTTP→USB.

**Limiti rilevati → modifiche dirette previste**
1. USB è **HID**, non CDC, e azzera i log seriali → **sostituire con TinyUSB CDC** come canale protocollo.
2. WiFi espone solo HTTP → **aggiungere TCP server** dedicato al protocollo binario (porta 7000).
3. Nessun **monitor bus** asincrono → **trace-hook** in `dali.c` che pubblica ogni frame.
4. Nessun **OTA** → modulo `ota.c` (esp_ota chunked, via protocollo).
5. `dali_send_raw` non esposto verso PC → esposto via messaggio `DaliSend`.
6. Comandi multi-frame (scene/gruppi) richiederebbero round-trip PC: accettabile, vedi §3.

---

## 2. Architettura proposta

```
        ┌──────────────────────── DESKTOP (.NET 8 / WPF) ────────────────────────┐
        │ App (WPF-UI, MVVM)  →  Core (DALI logic, services, SQLite)              │
        │                         │ IDaliLink / IBusMonitor                       │
        │ Transport: SerialLink (CDC) ‖ TcpLink (WiFi)  →  Protocol (codec COBS)  │
        └───────────────┬───────────────────────────────────┬────────────────────┘
                        │ USB-CDC (stesso framing)           │ TCP :7000 (stesso framing)
        ┌───────────────▼───────────────────────────────────▼────────────────────┐
        │ ESP32-S3 FIRMWARE                                                        │
        │  link_cdc ─┐                        ┌─ link_tcp (N client simultanei)    │
        │            ├─► app_link (sessioni, dispatcher, broadcaster eventi) ◄──┐  │
        │  proto (COBS+CRC16+frame) ──────────┘                                 │  │
        │  app_link → dali / commissioning / storage / wifi_manager / ota       │  │
        │  dali trace-hook ──────────────────────────► EVT_MONITOR (broadcast) ─┘  │
        │  http_server (:80 web UI legacy, invariato)                              │
        └──────────────────────────────────────────────────────────────────────────┘
```

Layer desktop:
- **DaliMaster.Protocol** — codec puro (Frame, COBS, CRC16, MessageType, Payload R/W). Zero dipendenze. **Condiviso concettualmente col firmware** (stesso wire format).
- **DaliMaster.Core** — dominio (Device/Group/Scene/Project), **DaliCommands** (builder frame), services (Scan/Group/Scene/Param/Commission/Backup/Ota), `IDaliLink`/`IBusMonitor`, persistenza **SQLite** (EF Core).
- **DaliMaster.Transport** — `SerialLink` (System.IO.Ports) + `TcpLink` (TcpClient), entrambi `IDaliLink` usando Protocol.
- **DaliMaster.App** — WPF-UI, ViewModels, DI (Microsoft.Extensions.Hosting).

---

## 3. Decisione: logica DALI sul PC o sull'ESP32?

**Scelta: PC = "brain", ESP32 = gateway di primitive + 2 operazioni gestite.**

| Funzione | Dove | Perché |
|----------|------|--------|
| Comandi standard, custom, scene, gruppi, query, parametri, set short-addr manuale | **PC** compone frame, `DaliSend` | massima estensibilità: nuove feature DALI (DT8 colore, nuove query) = solo codice C#, **zero reflash** |
| Discovery passivo | **PC** (loop `DaliSend` QUERY STATUS) o FW `ScanStart` | il FW offre lo scan gestito per throughput/yield WiFi |
| **Commissioning** (binary search) | **ESP32** (`commissioning.c` esistente) | sequenza timing-critica ed **esclusiva** sul bus; chattosa (fino a 24 COMPARE/device) → su CDC/WiFi frame-by-frame sarebbe lenta e fragile. Riusa codice testato |
| **Monitor bus** | **ESP32** | è l'unico nodo sul bus |
| Heartbeat, OTA, config rete, storage | **ESP32** | infrastruttura |

**Motivazione sintetica**: superficie firmware minima = meno reflash; la semantica DALI evolve in C# dove iterare costa poco; ciò che è timing-critico/esclusivo (commissioning) o fisicamente legato al bus (monitor) resta nel firmware. È lo stesso modello di DALI Cockpit (dongle "muto" + logica su PC).

---

## 4. Protocollo di comunicazione

**Trasporto**: stream di byte identico su USB-CDC e TCP. **Framing COBS** (delimitatore `0x00`, auto-sincronizzante, niente escaping).

### 4.1 Struttura pacchetto
```
[ COBS( FRAME ) ][0x00]

FRAME (pre-COBS):
┌─────┬──────┬───────┬──────────┬──────────┬───────────────┬──────────┐
│ VER │ TYPE │ FLAGS │  SEQ     │  LEN     │   PAYLOAD      │  CRC16   │
│ 1B  │  1B  │  1B   │ 2B LE    │ 2B LE    │   LEN byte     │  2B LE   │
└─────┴──────┴───────┴──────────┴──────────┴───────────────┴──────────┘
VER=0x01 · CRC16/CCITT-FALSE (poly 0x1021, init 0xFFFF) su VER..fine PAYLOAD
FLAGS: bit0 RESPONSE · bit1 EVENT(async non sollecitato) · bit2 ERROR
SEQ: id correlazione (request→response stesso SEQ; eventi SEQ=0)
PAYLOAD max 1024 (chunk OTA 512). Stringhe = [u8 len][UTF-8].
ERROR payload = {code u8, msg str}.
```

### 4.2 Tabella messaggi
Tipi richiesta/risposta (PC→ESP32, risposta con FLAG RESPONSE):

| TYPE | Nome | Payload req → Payload rsp |
|------|------|--------------------------|
| 0x01 | Ping | — → `{uptimeMs u32, freeHeap u32}` |
| 0x02 | Info | — → `{ver u8, fwMaj u8, fwMin u8, caps u32, maxLamps u8, maxGroups u8, idf str, name str}` |
| 0x03 | Reboot | — → ok |
| 0x10 | DaliSend | `{flags u8, len u8, data[len]}` → `{hasAnswer u8, answer u8}` |
| 0x20 | ScanStart | `{from u8, to u8}` → ok (poi eventi) |
| 0x21 | ScanAbort | — → ok |
| 0x30 | CommStart | — → ok |
| 0x31 | CommAssign | `{addr u8, name str}` → ok |
| 0x32 | CommSkip | — → ok |
| 0x33 | CommFinish | — → ok |
| 0x34 | CommStatus | — → `{state u8, found u8, remaining u8, random u32}` |
| 0x40 | MonitorStart | — → ok |
| 0x41 | MonitorStop | — → ok |
| 0x50 | LampList | — → `{count u8, [addr u8, level u8, name str]×count}` |
| 0x51 | LampSave | `{addr u8, level u8, name str}` → ok |
| 0x52 | LampClearAll | — → ok |
| 0x60 | NetGet | — → `{staConnected u8, ip str, apSsid str}` |
| 0x61 | NetSetSta | `{ssid str, pass str}` → `{ok u8, ip str}` |
| 0x62 | NetSetAp | `{ssid str, pass str, ip str}` → `{ok u8, rebootRequired u8}` |
| 0x70 | OtaBegin | `{size u32, md5 char[32]}` → `{ok u8}` |
| 0x71 | OtaData | `{offset u32, chunk[]}` → `{ok u8, received u32}` |
| 0x72 | OtaEnd | — → `{ok u8}` (poi reboot) |
| 0x73 | OtaAbort | — → ok |

Eventi (ESP32→PC, FLAG EVENT, SEQ=0):

| TYPE | Nome | Payload |
|------|------|---------|
| 0x80 | EvtLog | `{level u8, msg str}` |
| 0x81 | EvtMonitor | `{tsUs u32, dir u8, len u8, data[len]}`  dir:0 fwd /1 bwd |
| 0x82 | EvtScanHit | `{addr u8, status u8, level u8}` |
| 0x83 | EvtScanDone | `{found u8}` |
| 0x84 | EvtComm | `{state u8, found u8, remaining u8, random u32}` |
| 0x85 | EvtHeartbeat | `{uptimeMs u32, freeHeap u32, busOk u8}` (periodico, broadcast a tutte le sessioni) |

`DaliSend.flags`: bit0 EXPECT_ANSWER · bit1 SEND_TWICE · `len`∈{1,2,3} (8/16/24 bit).
`DaliSend.rsp.hasAnswer`: 1 se backward frame ricevuto (`answer` valido), 0 altrimenti.

### 4.3 Connessioni simultanee
`app_link` gestisce N sessioni (1 CDC + più TCP). Bus serializzato da `dali_bus_lock`. Commissioning **esclusivo**: se occupato → ERROR `BUSY`. Monitor/scan/heartbeat **broadcast** a tutte le sessioni che li hanno sottoscritti. Ogni sessione ha la propria coda TX.

### 4.4 Composizione frame DALI lato PC (DaliCommands)
```
Set short n :  DaliSend{16,[DTR0=0xA3,(n<<1)|1],twice} ; DaliSend{16,[PROGRAM_SHORT=0xB7,(n<<1)|1],twice}
Add group g :  DaliSend{16,[(a<<1)|1, 0x60|g], twice}
Store scene :  DaliSend{16,[DTR0,level],twice} ; DaliSend{16,[(a<<1)|1, 0x40|s], twice}
Goto scene  :  DaliSend{16,[(a<<1)|1, 0x10|s]}
Query grp   :  DaliSend{16,[(a<<1)|1, 0xC0], expectAnswer}
DAPC level  :  DaliSend{16,[(a<<1), level]}          (S=0 → livello diretto)
```

---

## 5. Diagrammi dei flussi

### Handshake + heartbeat
```mermaid
sequenceDiagram
  participant PC
  participant ESP
  PC->>ESP: connect (CDC/TCP)
  PC->>ESP: Info (req)
  ESP-->>PC: Info rsp {caps, maxLamps...}
  loop ogni 2s
    ESP-->>PC: EvtHeartbeat {uptime,heap,busOk}
  end
  PC->>ESP: Ping
  ESP-->>PC: Ping rsp
```

### DALI send/query
```mermaid
sequenceDiagram
  PC->>ESP: DaliSend{flags=EXPECT, [addr,opcode]} seq=42
  ESP->>ESP: dali_bus_lock; dali_send_raw(...,wait)
  ESP-->>PC: rsp seq=42 {hasAnswer, answer}
```

### Commissioning
```mermaid
sequenceDiagram
  PC->>ESP: CommStart
  ESP-->>PC: ok
  loop per device
    ESP-->>PC: EvtComm{state=WAITING_USER, random}
    Note over ESP: device lampeggia
    PC->>ESP: CommAssign{addr,name}
    ESP-->>PC: ok
  end
  ESP-->>PC: EvtComm{state=DONE}
```

### Monitor
```mermaid
sequenceDiagram
  PC->>ESP: MonitorStart
  ESP-->>PC: ok
  loop ogni frame sul bus
    ESP-->>PC: EvtMonitor{ts,dir,data}
  end
  PC->>ESP: MonitorStop
```

### OTA
```mermaid
sequenceDiagram
  PC->>ESP: OtaBegin{size,md5}
  ESP-->>PC: ok (esp_ota_begin)
  loop chunk 512B
    PC->>ESP: OtaData{offset,chunk}
    ESP-->>PC: ok {received}
  end
  PC->>ESP: OtaEnd
  ESP-->>PC: ok (esp_ota_end+set_boot)
  ESP->>ESP: reboot
```

---

## 6. Struttura firmware

```
firmware/
├─ CMakeLists.txt · partitions.csv · platformio.ini · sdkconfig.defaults
└─ main/
   ├─ CMakeLists.txt · idf_component.yml · config.h
   ├─ main.c                 init: NVS→DALI→WiFi→HTTP→app_link(CDC+TCP)
   ├─ dali.c/.h              [MOD] + dali_set_trace_cb() per monitor
   ├─ commissioning.c/.h     riuso
   ├─ storage.c/.h           riuso
   ├─ wifi_manager.c/.h      riuso
   ├─ http_server.c/.h       riuso (web UI :80)
   ├─ proto.c/.h             [NEW] COBS + CRC16 + frame encode/decode
   ├─ msg.h                  [NEW] enum MessageType + flags (condiviso con C#)
   ├─ app_link.c/.h          [NEW] sessioni + dispatcher + broadcaster eventi + heartbeat
   ├─ link_cdc.c/.h          [NEW] TinyUSB CDC ↔ app_link
   ├─ link_tcp.c/.h          [NEW] TCP server :7000 ↔ app_link (N client)
   └─ ota.c/.h               [NEW] esp_ota chunked
   (usb_hid_dali.* rimosso)
partitions.csv → 2× app (ota_0/ota_1) + littlefs + nvs (per OTA)
```

---

## 7. Struttura desktop (.NET 8)

```
DaliMaster.sln
├─ DaliMaster.Protocol/            (netstandard2.0/net8 — zero deps)
│  ├─ Crc16.cs  Cobs.cs  MessageType.cs  FrameFlags.cs
│  ├─ Frame.cs  FrameCodec.cs  FrameStreamReader.cs
│  └─ PayloadWriter.cs  PayloadReader.cs
├─ DaliMaster.Core/                (net8 — EF Core SQLite)
│  ├─ Abstractions/   IDaliLink.cs  IBusMonitor.cs  ILinkFactory.cs
│  ├─ Dali/           DaliAddress.cs DaliOpcode.cs DaliFrame.cs DaliCommands.cs
│  ├─ Domain/         DaliDevice.cs DaliGroup.cs DaliScene.cs BusModel.cs DeviceParameters.cs
│  ├─ Messages/       *Req/*Rsp/*Evt records (mappano §4.2)
│  ├─ Services/       ScanService GroupService SceneService ParameterService
│  │                  CommissionService MonitorService OtaService BackupService
│  ├─ Data/           AppDbContext.cs  entities Project/Device/Membership/Scene/EventLog
│  └─ DaliLinkClient.cs   (request/response correlato su IDaliLink + event demux)
├─ DaliMaster.Transport/
│  ├─ SerialLink.cs  (System.IO.Ports)  TcpLink.cs (TcpClient)  LinkFactory.cs
├─ DaliMaster.App/                 (WPF / WPF-UI)
│  ├─ App.xaml(.cs)  Bootstrapper(DI)
│  ├─ Views/  Shell · Devices · Commissioning · Groups · Scenes · Console · Monitor · Log · Ota · Settings
│  ├─ ViewModels/ + Shell/Connection
│  ├─ Controls/ LevelSlider · HexBox · GroupMatrix
│  └─ Services/ DialogService · ThemeService · DispatcherService
```

**Classi/interfacce chiave**
- `IDaliLink` : `Connect/Disconnect`, `Task<Frame> RequestAsync(Frame, ct)`, `event Frame EventReceived`, `IsConnected`.
- `IBusMonitor` : `event MonitorFrame`, `event GatewayLog`, `Start/Stop`.
- `DaliLinkClient` : correlazione SEQ→TaskCompletionSource, demux eventi → tipizzati.
- `DaliCommands` (static) : factory dei `DaliFrame` per ogni operazione (§4.4 + tabella opcode §8 v2).
- Services : orchestrano `DaliLinkClient` + persistenza.

**Database locale (SQLite/EF Core)** — backup/ripristino impianti:
```
Project(Id, Name, CreatedUtc)
Device(Id, ProjectId, ShortAddr, Name, DeviceType, Gtin, Notes)
GroupMembership(Id, DeviceId, GroupIndex 0-15)
SceneValue(Id, DeviceId, SceneIndex 0-15, Level)
EventLog(Id, ProjectId, Utc, Level, Source, Message)
```
Backup/restore = export/import JSON dell'intero Project (+ scrittura nei gear via DaliCommands).

---

## 8. Piano generazione moduli (procedo in quest'ordine, senza conferme)

1. **DaliMaster.Protocol** (C#) + **proto.c/.h + msg.h** (firmware) ← *generati ora, Modulo 1*
2. firmware `app_link` + `link_cdc` + `link_tcp` + trace-hook dali + heartbeat
3. firmware `ota.c` + partitions OTA + `main.c`
4. C# `DaliMaster.Core` Dali/ + Messages/ + `DaliLinkClient`
5. C# `DaliMaster.Transport` Serial/Tcp
6. C# Core Services + Data (SQLite)
7. C# App: Shell+Connection+Devices
8. App: Commissioning/Groups/Scenes/Console/Monitor/Log/Ota/Settings

---

**Stack confermato**: .NET 8 · WPF · WPF-UI · CommunityToolkit.Mvvm · EF Core SQLite. Protocollo binario COBS/CRC16 unico su CDC+TCP. Firmware: TinyUSB CDC (sostituisce HID), TCP :7000, monitor trace-hook, OTA, heartbeat; HTTP :80 invariato.
