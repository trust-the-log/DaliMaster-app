using System.Windows.Data;
using System.Windows.Markup;
using CommunityToolkit.Mvvm.ComponentModel;

namespace DaliMaster.App.Services;

public sealed class Loc : ObservableObject
{
    public static Loc I { get; } = new();

    private Dictionary<string, string> _m = It;
    public string Language { get; private set; } = "it";
    public event EventHandler? Changed;

    public string this[string key] => _m.TryGetValue(key, out var v) ? v : key;
    public string F(string key, params object[] args) => string.Format(this[key], args);

    public void Set(string lang)
    {
        _m = lang == "en" ? En : It;
        Language = lang == "en" ? "en" : "it";
        OnPropertyChanged("Item[]");
        Changed?.Invoke(this, EventArgs.Empty);
    }

    // ─────────────────────────────────────────── ITALIANO ───────────────────────────────────────────
    private static readonly Dictionary<string, string> It = new()
    {
        // navigazione
        ["nav_devices"]="Dispositivi",["nav_commissioning"]="Commissioning",["nav_groups"]="Gruppi",
        ["nav_scenes"]="Scene",["nav_console"]="Console",["nav_monitor"]="Monitor bus",["nav_log"]="Log",
        ["nav_ota"]="Aggiornamento OTA",["nav_settings"]="Impostazioni",
        // connessione
        ["conn_connect"]="Connetti",["conn_disconnect"]="Disconnetti",
        ["conn_connected_fmt"]="Connesso · {0} v{1}.{2} · {3}",
        ["conn_hb_fmt"]="Connesso · uptime {0}s · heap {1}KB",
        // comuni
        ["common_name"]="Nome",["common_save"]="Salva",["common_clear"]="Pulisci",["common_device"]="Dispositivo:",
        ["common_ssid"]="SSID",["common_password"]="Password",["common_error"]="Errore: ",
        ["default_lampname"]="Lampada {0}",
        // dispositivi
        ["dev_title"]="Dispositivi",["dev_scan"]="Scansiona bus",["dev_loadnames"]="Carica nomi",
        ["dev_detail"]="Dettaglio dispositivo",["dev_level"]="Livello (0-254)",["dev_set"]="Imposta",
        ["dev_on"]="ON",["dev_off"]="OFF",["dev_identify"]="Identifica",["dev_readparams"]="Leggi parametri",
        ["dev_actual"]="Livello attuale",["dev_max"]="Max",["dev_min"]="Min",["dev_poweron"]="Power-on",
        ["dev_failure"]="Failure",["dev_type"]="Tipo",
        ["dev_scanning"]="Scansione in corso…",["dev_scandone_fmt"]="Scansione completata: {0} dispositivi",
        ["dev_names_fmt"]="{0} nomi caricati dal gateway",["dev_params_read"]="Parametri letti",["dev_name_saved"]="Nome salvato",
        ["col_addr"]="Addr",["col_name"]="Nome",["col_level"]="Livello",["col_online"]="Online",
        // commissioning
        ["comm_title"]="Commissioning (indirizzamento automatico)",["comm_start"]="Avvia scansione e indirizzamento",
        ["comm_state"]="Stato",["comm_found"]="Trovati",["comm_remaining"]="Rimanenti",["comm_random"]="Random addr",
        ["comm_waiting"]="Dispositivo in attesa (sta lampeggiando)",["comm_short"]="Indirizzo breve",
        ["comm_assign"]="Assegna",["comm_skip"]="Salta",["comm_finish"]="Termina",
        ["comm_state_idle"]="Inattivo",["comm_state_scanning"]="Scansione",["comm_state_waiting"]="In attesa",
        ["comm_state_done"]="Completato",["comm_state_error"]="Errore",
        ["comm_starting"]="Avvio scansione bus…",["comm_done"]="Commissioning completato",
        // gruppi
        ["grp_title"]="Gruppi",["grp_reread"]="Rileggi",["grp_read"]="Appartenenza gruppi letta",
        ["grp_added"]="aggiunto",["grp_removed"]="rimosso",["grp_set_fmt"]="Gruppo {0}: {1}",
        // scene
        ["scene_title"]="Scene",["scene_storelevel"]="Livello memorizza:",["scene_readall"]="Leggi tutte",
        ["scene_col"]="Scena",["scene_actions"]="Azioni",["scene_store"]="Memorizza",["scene_recall"]="Richiama",["scene_remove"]="Rimuovi",
        ["scene_read"]="Livelli scena letti",["scene_stored_fmt"]="Scena {0} memorizzata a {1}",
        ["scene_recalled_fmt"]="Richiamata scena {0}",["scene_removed_fmt"]="Scena {0} rimossa",
        // console
        ["con_title"]="Console DALI (frame raw)",["con_b1"]="Byte1 (hex)",["con_b2"]="Byte2 (hex)",
        ["con_expect"]="Attendi risposta",["con_send"]="Invia",["con_bcoff"]="Broadcast OFF",["con_bcmax"]="Broadcast MAX",
        ["con_badhex"]="Byte esadecimali non validi",["con_noanswer"]="(nessuna risposta)",
        // monitor
        ["mon_title"]="Monitor del bus DALI",["mon_start"]="Avvia",["mon_stop"]="Ferma",
        ["mon_time"]="Tempo",["mon_dir"]="Dir",["mon_data"]="Dati (hex)",
        ["mon_active"]="Monitor attivo",["mon_stopped"]="Monitor fermato",
        // log
        ["log_title"]="Log applicazione",["log_connected"]="Connesso al gateway",["log_disconnected"]="Disconnesso",
        ["log_scan_fmt"]="Scansione: {0} dispositivi",
        // ota
        ["ota_title"]="Aggiornamento firmware (OTA)",["ota_file"]="File firmware (.bin)",["ota_browse"]="Sfoglia…",
        ["ota_m1_title"]="Metodo 1 — via protocollo (USB-CDC o WiFi/TCP)",["ota_m1_desc"]="Usa la sessione già connessa.",
        ["ota_m1_btn"]="Aggiorna (protocollo)",["ota_m2_title"]="Metodo 2 — via web (HTTP, pagina System del gateway)",
        ["ota_m2_desc"]="Richiede solo connettività IP col gateway.",["ota_ip"]="IP gateway:",["ota_m2_btn"]="Aggiorna via Web",
        ["ota_updating_proto"]="Aggiornamento (protocollo) in corso… non scollegare",
        ["ota_updating_http_fmt"]="Aggiornamento via http://{0}/ … non scollegare",
        ["ota_done"]="Completato. Il gateway si riavvia.",["ota_pickfile"]="Seleziona un file .bin",["ota_needip"]="Indica l'IP del gateway",
        // impostazioni
        ["set_title"]="Impostazioni",["set_appearance"]="Aspetto",["set_theme"]="Tema",["set_language"]="Lingua",
        ["theme_auto"]="Automatico",["theme_light"]="Chiaro",["theme_dark"]="Scuro",
        ["set_wifi"]="WiFi (STA)",["set_connectwifi"]="Connetti WiFi",["set_ap"]="Access Point del gateway",
        ["set_applyap"]="Applica AP",["set_ip"]="IP",["set_backup"]="Backup / ripristino impianto",
        ["set_export"]="Esporta backup",["set_import"]="Importa backup",["set_maint"]="Manutenzione",
        ["set_reboot"]="Riavvia gateway",["set_clearlamps"]="Azzera anagrafica lampade",
        ["set_wifi_ok_fmt"]="WiFi connesso, IP {0}",["set_wifi_ko"]="Connessione WiFi fallita",
        ["set_ap_applied"]="AP aggiornato (riavvio necessario)",["set_reboot_done"]="Riavvio inviato",
        ["set_cleared"]="Anagrafica azzerata",["set_backup_done_fmt"]="Backup salvato: {0} dispositivi",
        ["set_import_done_fmt"]="Backup importato: {0} dispositivi",
        // stati
        ["comm_mode_scan"]="Scan esistenti",["comm_mode_new"]="Commissiona nuovi",["comm_mode_manual"]="Assegnazione manuale",
        ["comm_scan_btn"]="Leggi bus (0–63)",["comm_identify_full"]="Leggi dettagli (GTIN/FW)",
        ["comm_col_type"]="Device Type",["comm_col_ver"]="Versione",["comm_col_gtin"]="GTIN",["comm_col_fw"]="Firmware",["comm_col_status"]="Stato",
        ["comm_new_hint"]="Cerca dispositivi senza indirizzo. Per ciascuno scegli tu lo Short Address.",
        ["comm_assignaddr"]="Short Address da assegnare",["comm_suggested"]="Primo libero:",
        ["comm_manual_hint"]="Seleziona un dispositivo e assegnagli un nuovo Short Address.",
        ["comm_target"]="Nuovo Short Address",["comm_reassign"]="Riassegna indirizzo",["comm_select_device"]="Seleziona un dispositivo",
        ["comm_conflict"]="Indirizzo già in uso",["comm_reassigned_fmt"]="Indirizzo {0} → {1}",
        ["comm_discovering"]="Lettura bus in corso…",["comm_found_fmt"]="Trovati {0} dispositivi",["comm_identifying"]="Identificazione…",
        ["comm_addr_invalid"]="Indirizzo non valido (0–63)",["comm_details_read"]="Dettagli letti",
        ["st_connected"]="Connesso",
        ["ota_dlg_filter"]="Firmware (*.bin)|*.bin|Tutti i file|*.*",["backup_dlg_filter"]="Backup JSON (*.json)|*.json",
        ["st_notconn"]="Non connesso",["st_disconnected"]="Disconnesso",["st_connecting"]="Connessione…",
    };

    // ─────────────────────────────────────────── ENGLISH ────────────────────────────────────────────
    private static readonly Dictionary<string, string> En = new()
    {
        ["nav_devices"]="Devices",["nav_commissioning"]="Commissioning",["nav_groups"]="Groups",
        ["nav_scenes"]="Scenes",["nav_console"]="Console",["nav_monitor"]="Bus monitor",["nav_log"]="Log",
        ["nav_ota"]="Firmware update",["nav_settings"]="Settings",
        ["conn_connect"]="Connect",["conn_disconnect"]="Disconnect",
        ["conn_connected_fmt"]="Connected · {0} v{1}.{2} · {3}",
        ["conn_hb_fmt"]="Connected · uptime {0}s · heap {1}KB",
        ["common_name"]="Name",["common_save"]="Save",["common_clear"]="Clear",["common_device"]="Device:",
        ["common_ssid"]="SSID",["common_password"]="Password",["common_error"]="Error: ",
        ["default_lampname"]="Lamp {0}",
        ["dev_title"]="Devices",["dev_scan"]="Scan bus",["dev_loadnames"]="Load names",
        ["dev_detail"]="Device details",["dev_level"]="Level (0-254)",["dev_set"]="Set",
        ["dev_on"]="ON",["dev_off"]="OFF",["dev_identify"]="Identify",["dev_readparams"]="Read parameters",
        ["dev_actual"]="Actual level",["dev_max"]="Max",["dev_min"]="Min",["dev_poweron"]="Power-on",
        ["dev_failure"]="Failure",["dev_type"]="Type",
        ["dev_scanning"]="Scanning…",["dev_scandone_fmt"]="Scan complete: {0} devices",
        ["dev_names_fmt"]="{0} names loaded from gateway",["dev_params_read"]="Parameters read",["dev_name_saved"]="Name saved",
        ["col_addr"]="Addr",["col_name"]="Name",["col_level"]="Level",["col_online"]="Online",
        ["comm_title"]="Commissioning (automatic addressing)",["comm_start"]="Start scan & addressing",
        ["comm_state"]="State",["comm_found"]="Found",["comm_remaining"]="Remaining",["comm_random"]="Random addr",
        ["comm_waiting"]="Device waiting (it is blinking)",["comm_short"]="Short address",
        ["comm_assign"]="Assign",["comm_skip"]="Skip",["comm_finish"]="Finish",
        ["comm_state_idle"]="Idle",["comm_state_scanning"]="Scanning",["comm_state_waiting"]="Waiting",
        ["comm_state_done"]="Done",["comm_state_error"]="Error",
        ["comm_starting"]="Starting bus scan…",["comm_done"]="Commissioning complete",
        ["grp_title"]="Groups",["grp_reread"]="Reread",["grp_read"]="Group membership read",
        ["grp_added"]="added",["grp_removed"]="removed",["grp_set_fmt"]="Group {0}: {1}",
        ["scene_title"]="Scenes",["scene_storelevel"]="Store level:",["scene_readall"]="Read all",
        ["scene_col"]="Scene",["scene_actions"]="Actions",["scene_store"]="Store",["scene_recall"]="Recall",["scene_remove"]="Remove",
        ["scene_read"]="Scene levels read",["scene_stored_fmt"]="Scene {0} stored at {1}",
        ["scene_recalled_fmt"]="Recalled scene {0}",["scene_removed_fmt"]="Scene {0} removed",
        ["con_title"]="DALI console (raw frames)",["con_b1"]="Byte1 (hex)",["con_b2"]="Byte2 (hex)",
        ["con_expect"]="Wait for answer",["con_send"]="Send",["con_bcoff"]="Broadcast OFF",["con_bcmax"]="Broadcast MAX",
        ["con_badhex"]="Invalid hex bytes",["con_noanswer"]="(no answer)",
        ["mon_title"]="DALI bus monitor",["mon_start"]="Start",["mon_stop"]="Stop",
        ["mon_time"]="Time",["mon_dir"]="Dir",["mon_data"]="Data (hex)",
        ["mon_active"]="Monitor active",["mon_stopped"]="Monitor stopped",
        ["log_title"]="Application log",["log_connected"]="Connected to gateway",["log_disconnected"]="Disconnected",
        ["log_scan_fmt"]="Scan: {0} devices",
        ["ota_title"]="Firmware update (OTA)",["ota_file"]="Firmware file (.bin)",["ota_browse"]="Browse…",
        ["ota_m1_title"]="Method 1 — over protocol (USB-CDC or WiFi/TCP)",["ota_m1_desc"]="Uses the active session.",
        ["ota_m1_btn"]="Update (protocol)",["ota_m2_title"]="Method 2 — over web (HTTP, gateway System page)",
        ["ota_m2_desc"]="Only needs IP connectivity to the gateway.",["ota_ip"]="Gateway IP:",["ota_m2_btn"]="Update via Web",
        ["ota_updating_proto"]="Updating (protocol)… do not disconnect",
        ["ota_updating_http_fmt"]="Updating via http://{0}/ … do not disconnect",
        ["ota_done"]="Done. The gateway is rebooting.",["ota_pickfile"]="Select a .bin file",["ota_needip"]="Enter the gateway IP",
        ["set_title"]="Settings",["set_appearance"]="Appearance",["set_theme"]="Theme",["set_language"]="Language",
        ["theme_auto"]="Automatic",["theme_light"]="Light",["theme_dark"]="Dark",
        ["set_wifi"]="WiFi (STA)",["set_connectwifi"]="Connect WiFi",["set_ap"]="Gateway access point",
        ["set_applyap"]="Apply AP",["set_ip"]="IP",["set_backup"]="Project backup / restore",
        ["set_export"]="Export backup",["set_import"]="Import backup",["set_maint"]="Maintenance",
        ["set_reboot"]="Reboot gateway",["set_clearlamps"]="Clear lamp registry",
        ["set_wifi_ok_fmt"]="WiFi connected, IP {0}",["set_wifi_ko"]="WiFi connection failed",
        ["set_ap_applied"]="AP updated (reboot required)",["set_reboot_done"]="Reboot sent",
        ["set_cleared"]="Registry cleared",["set_backup_done_fmt"]="Backup saved: {0} devices",
        ["set_import_done_fmt"]="Backup imported: {0} devices",
        ["comm_mode_scan"]="Scan existing",["comm_mode_new"]="Commission new",["comm_mode_manual"]="Manual assignment",
        ["comm_scan_btn"]="Read bus (0–63)",["comm_identify_full"]="Read details (GTIN/FW)",
        ["comm_col_type"]="Device Type",["comm_col_ver"]="Version",["comm_col_gtin"]="GTIN",["comm_col_fw"]="Firmware",["comm_col_status"]="Status",
        ["comm_new_hint"]="Search for devices without address. Choose the short address for each.",
        ["comm_assignaddr"]="Short address to assign",["comm_suggested"]="First free:",
        ["comm_manual_hint"]="Select a device and assign it a new short address.",
        ["comm_target"]="New short address",["comm_reassign"]="Reassign address",["comm_select_device"]="Select a device",
        ["comm_conflict"]="Address already in use",["comm_reassigned_fmt"]="Address {0} → {1}",
        ["comm_discovering"]="Reading bus…",["comm_found_fmt"]="Found {0} devices",["comm_identifying"]="Identifying…",
        ["comm_addr_invalid"]="Invalid address (0–63)",["comm_details_read"]="Details read",
        ["st_connected"]="Connected",
        ["ota_dlg_filter"]="Firmware (*.bin)|*.bin|All files|*.*",["backup_dlg_filter"]="Backup JSON (*.json)|*.json",
        ["st_notconn"]="Not connected",["st_disconnected"]="Disconnected",["st_connecting"]="Connecting…",
    };
}

public sealed class TExtension : MarkupExtension
{
    public string Key { get; set; } = "";
    public TExtension() { }
    public TExtension(string key) { Key = key; }
    public override object ProvideValue(IServiceProvider serviceProvider)
        => new Binding($"[{Key}]") { Source = Loc.I, Mode = BindingMode.OneWay }.ProvideValue(serviceProvider);
}
