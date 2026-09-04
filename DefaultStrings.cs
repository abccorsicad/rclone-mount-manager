// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Collections.Generic;

namespace RcloneMountManager
{
    /// <summary>
    /// Testi italiani di default, scritti in lang-it.json la prima volta che il
    /// programma parte (o quando compaiono chiavi nuove dopo un aggiornamento).
    /// Per aggiungere un'altra lingua: copiare questo file di dati in un nuovo
    /// lang-xx.json con le stesse chiavi tradotte, nessuna modifica al codice.
    /// </summary>
    public static class DefaultStrings
    {
        public static Dictionary<string, string> Build()
        {
            return new Dictionary<string, string>
            {
                { "_meta.language_name", "Italiano" },

                // ---- comuni ----
                { "common.ok", "OK" },
                { "common.cancel", "Annulla" },
                { "common.error", "Errore" },
                { "common.missingdata", "Dati mancanti" },
                { "common.invaliddata", "Dati non validi" },
                { "common.yes", "Sì" },
                { "common.no", "No" },
                { "common.filter.zip", "File zip (*.zip)|*.zip" },

                // ---- finestra principale ----
                { "mainform.title", "Gestione Mount rclone" },
                { "mainform.menu.file", "File" },
                { "mainform.menu.import", "Importa..." },
                { "mainform.menu.export", "Esporta..." },
                { "mainform.menu.rclonepath", "Percorso rclone.exe..." },
                { "mainform.menu.dependencies", "Verifica componenti (rclone/WinFsp)..." },
                { "mainform.menu.exit", "Esci" },

                { "mainform.column.name", "Nome" },
                { "mainform.column.remote", "Remote" },
                { "mainform.column.type", "Tipo" },
                { "mainform.column.mountpoint", "Punto di mount" },
                { "mainform.column.status", "Ultima azione" },
                { "mainform.column.running", "Montato" },

                { "mainform.button.new", "Nuovo" },
                { "mainform.button.mount", "Monta" },
                { "mainform.button.unmount", "Smonta" },
                { "mainform.button.edit", "Modifica" },
                { "mainform.button.delete", "Elimina" },
                { "mainform.button.openpath", "Apri percorso" },
                { "mainform.button.rclonegui", "Config. Browser" },
                { "mainform.button.unmountall", "Smonta tutto" },
                { "mainform.unmountall.confirm", "Verranno terminati {0} processi rclone attivi, indipendentemente dal mount a cui sono associati. Continuare?" },
                { "mainform.unmountall.none", "Nessun processo rclone attivo al momento." },
                { "mainform.rclonegui.failed", "Impossibile avviare rclone gui:\n{0}" },

                { "mainform.status.unconfigured", "Non configurato" },
                { "mainform.status.active", "Attivo" },
                { "mainform.status.inactive", "Non attivo" },
                { "mainform.status.remotemissing", "Remote non trovato in rclone" },

                { "mainform.error.readremotes", "Impossibile leggere i remote da rclone:\n{0}\n\nVerifica il percorso di rclone.exe da File > Percorso rclone.exe..." },

                { "mainform.delete.mountactive.title", "Mount attivo" },
                { "mainform.delete.mountactive", "Smonta prima il disco: non puoi eliminare un mount attivo." },
                { "mainform.delete.confirm.title", "Conferma eliminazione" },
                { "mainform.delete.confirm", "Eliminare \"{0}\"?\n\nVerrà rimosso sia dall'elenco di questo programma sia da rclone (\"rclone config delete\"): non sarà più possibile montarlo finché non lo riconfiguri da capo. I file nel cloud non vengono toccati." },
                { "mainform.delete.rclonefailed", "Eliminazione da rclone non riuscita:\n{0}" },

                { "mainform.openpath.failed", "Impossibile aprire \"{0}\":\n{1}" },

                { "mainform.mount.startfailed", "Impossibile avviare il mount:\n{0}" },
                { "mainform.mount.failed.title", "Mount non riuscito" },
                { "mainform.mount.failed", "Il mount di \"{0}\" non è riuscito (rclone si è chiuso, codice {1}).\n\n{2}" },
                { "mainform.mount.nodetails", "Nessun dettaglio disponibile." },
                { "mainform.mount.timeout.title", "Mount non riuscito" },
                { "mainform.mount.timeout", "Il disco \"{0}\" non risulta montato dopo {1} secondi. Verifica che il punto di mount sia corretto e che le cartelle necessarie esistano, poi riprova." },
                { "mainform.unmount.failed", "Impossibile terminare il processo di mount:\n{0}" },

                { "mainform.export.title", "Esporta configurazione" },
                { "mainform.export.message", "Il file conterrà anche le credenziali dei mount (password/chiavi, token OAuth), protette con la password che imposti qui. Scegli una password sicura." },
                { "mainform.export.done", "Esportazione completata." },
                { "mainform.export.failed", "Esportazione non riuscita:\n{0}" },

                { "mainform.import.title", "Importa configurazione" },
                { "mainform.import.confirm", "L'importazione sovrascriverà sia l'elenco dei mount di questo programma sia il file di configurazione rclone dedicato ({0}): il contenuto attuale verrà sostituito con quello del backup, remote compresi.\n\nContinuare?" },
                { "mainform.import.password.message", "Inserisci la password del file da importare." },
                { "mainform.import.done", "Mount e configurazione rclone importati." },
                { "mainform.import.done.noconfig", "Mount importati. Il backup non conteneva una configurazione rclone: quella attuale non è stata toccata." },
                { "mainform.import.failed", "Importazione non riuscita:\n{0}" },

                { "mainform.rclonepath.filter", "rclone.exe|rclone.exe|Tutti i file|*.*" },

                { "mainform.bootstrap.title", "Configurazione rclone dedicata" },
                { "mainform.bootstrap.message", "Questo programma usa un file di configurazione rclone dedicato (separato da quello di sistema), per poterlo esportare/importare come backup.\n\nÈ stato trovato un rclone.conf di sistema con dei remote già configurati:\n{0}\n\nVuoi copiarlo come punto di partenza?" },
                { "mainform.bootstrap.copyfailed", "Copia non riuscita:\n{0}" },

                // ---- finestra Nuovo/Modifica mount ----
                { "mountedit.title.new", "Nuovo mount" },
                { "mountedit.title.edit", "Modifica mount: {0}" },

                { "mountedit.group.rclone", "rclone" },
                { "mountedit.group.cloudtype", "Tipo di cloud e credenziali" },
                { "mountedit.group.mount", "Montaggio" },

                { "mountedit.field.remoteid", "id interno rclone" },
                { "mountedit.field.displayname", "Nome visualizzato" },
                { "mountedit.field.service", "Servizio" },
                { "mountedit.field.webdavurl", "URL WebDAV" },
                { "mountedit.field.vendor", "Vendor" },
                { "mountedit.field.user", "Utente" },
                { "mountedit.field.password", "Password" },
                { "mountedit.field.host", "Host" },
                { "mountedit.field.port", "Porta" },
                { "mountedit.field.provider", "Provider" },
                { "mountedit.field.accesskey", "Access Key ID" },
                { "mountedit.field.secretkey", "Secret Access Key" },
                { "mountedit.field.endpoint", "Endpoint (non-AWS)" },
                { "mountedit.field.region", "Regione" },
                { "mountedit.field.notes", "Note" },

                { "mountedit.cloud.drive", "Google Drive (OAuth)" },
                { "mountedit.cloud.onedrive", "Microsoft OneDrive (OAuth)" },
                { "mountedit.cloud.dropbox", "Dropbox (OAuth)" },
                { "mountedit.cloud.webdav", "WebDAV / Nextcloud / ownCloud" },
                { "mountedit.cloud.sftp", "SFTP" },
                { "mountedit.cloud.ftp", "FTP" },
                { "mountedit.cloud.s3", "S3 / storage compatibile S3" },

                { "mountedit.oauth.hint", "Autenticazione OAuth: al clic su \"Accedi\" si apre una finestra di rclone che porta al login nel browser." },
                { "mountedit.ftp.explicittls", "Usa FTPS (TLS esplicito)" },
                { "mountedit.ftp.nocheckcert", "Non verificare il certificato del server" },

                { "mountedit.button.configure", "Configura in rclone" },
                { "mountedit.button.login", "Accedi (apre il browser)" },
                { "mountedit.button.advancedparams", "Parametri avanzati..." },

                { "mountedit.mount.driveletter", "Lettera di unità" },
                { "mountedit.mount.folder", "Cartella NTFS" },
                { "mountedit.warning.driveinuse", "⚠ Disco attualmente già montato" },
                { "mountedit.warning.folderexists", "⚠ Il percorso scelto esiste già" },
                { "mountedit.mount.networkmode", "Mostra come unità di rete in Esplora risorse (--network-mode)" },
                { "mountedit.mount.autostart", "Avvio automatico al login" },

                { "mountedit.remote.alreadyconfigured", "Remote già configurato in rclone." },
                { "mountedit.remote.alreadyconfigured.type", "Remote già configurato in rclone (tipo: {0})." },
                { "mountedit.remote.willusesame", "Remote già presente in rclone: verranno usate le credenziali esistenti." },
                { "mountedit.remote.configured", "✓ Remote configurato in rclone." },
                { "mountedit.remote.notcreated", "Il remote non risulta creato: riprova o controlla i dati inseriti." },

                { "mountedit.error.needname", "Indica l'id interno del remote prima di configurarlo." },
                { "mountedit.error.invalidname", "Id interno rclone non valido: {0}" },
                { "mountedit.error.configurefailed", "Configurazione non riuscita:\n{0}" },
                { "mountedit.error.selectname", "Seleziona o digita l'id interno del remote rclone." },
                { "mountedit.error.configurefirst", "Configura prima il remote in rclone con il pulsante apposito." },
                { "mountedit.error.needmountpoint", "Indica il punto di mount." },

                // ---- finestra Parametri avanzati ----
                { "advparams.title", "Parametri avanzati" },
                { "advparams.field.preset", "Preimpostazione parametri" },
                { "advparams.field.vfsmode", "Modalità cache VFS" },
                { "advparams.field.buffersize", "Buffer size (--buffer-size)" },
                { "advparams.field.directio", "Direct I/O (--direct-io)" },
                { "advparams.field.chunksize", "Read chunk size (--vfs-read-chunk-size)" },
                { "advparams.field.chunksizelimit", "Read chunk size limit (--vfs-read-chunk-size-limit)" },
                { "advparams.field.cachemaxsize", "Cache max size (--vfs-cache-max-size)" },
                { "advparams.field.cachemaxage", "Cache max age (--vfs-cache-max-age)" },
                { "advparams.field.extraargs", "Parametri extra aggiuntivi" },

                { "advparams.button.save", "Salva" },
                { "advparams.button.saveas", "Salva con nome..." },
                { "advparams.button.delete", "Elimina" },

                { "advparams.presets.title", "Preimpostazioni" },
                { "advparams.saved", "Preimpostazione \"{0}\" salvata." },
                { "advparams.saveas.title", "Salva con nome" },
                { "advparams.saveas.message", "Nome della nuova preimpostazione:" },
                { "advparams.duplicatename.title", "Nome duplicato" },
                { "advparams.duplicatename", "Esiste già una preimpostazione con questo nome." },
                { "advparams.lastone", "Non puoi eliminare l'ultima preimpostazione rimasta." },
                { "advparams.delete.confirm.title", "Conferma eliminazione" },
                { "advparams.delete.confirm", "Eliminare la preimpostazione \"{0}\"?" },

                // ---- finestre generiche (password/testo) ----
                { "passwordprompt.password", "Password" },
                { "passwordprompt.confirm", "Conferma password" },
                { "passwordprompt.error.empty", "Inserisci una password." },
                { "passwordprompt.error.mismatch", "Le due password non coincidono." },
                { "textprompt.error.empty", "Inserisci un valore." },

                // ---- verifica/installazione dipendenze ----
                { "dependencies.title", "Componenti aggiuntivi" },
                { "dependencies.alreadyok", "rclone e WinFsp sono entrambi presenti e funzionanti." },
                { "dependencies.explain.title", "Componenti aggiuntivi richiesti" },
                { "dependencies.explain.intro", "Per funzionare correttamente, questa GUI ha bisogno di due componenti software:" },
                { "dependencies.explain.rclone", "1. rclone (Licenza MIT) – Gestisce la connessione e la sincronizzazione con i servizi cloud." },
                { "dependencies.explain.rclone.already", "1. rclone (Licenza MIT) – già presente su questo PC: non verrà scaricato di nuovo." },
                { "dependencies.explain.winfsp", "2. WinFsp (Licenza GPLv3/FLOSS) – Permette di montare i dischi cloud direttamente in Windows Explorer." },
                { "dependencies.explain.winfsp.already", "2. WinFsp (Licenza GPLv3/FLOSS) – già installato su questo PC: non verrà reinstallato." },
                { "dependencies.explain.footer", "Cliccando su \"Continua\", l'applicazione scaricherà rclone e avvierà l'installatore ufficiale di WinFsp." },
                { "dependencies.explain.footer.rcloneonly", "Cliccando su \"Continua\", l'applicazione scaricherà solo rclone (WinFsp è già installato)." },
                { "dependencies.explain.footer.winfsponly", "Cliccando su \"Continua\", l'applicazione avvierà solo l'installatore ufficiale di WinFsp (rclone è già presente)." },
                { "dependencies.explain.continue", "Continua" },

                { "dependencies.progress.title", "Installazione componenti" },
                { "dependencies.progress.starting", "Preparazione..." },
                { "dependencies.progress.rclone", "Download di rclone in corso..." },
                { "dependencies.progress.winfsp", "Download di WinFsp in corso..." },
                { "dependencies.progress.winfsp.running", "Avvio dell'installer di WinFsp..." },

                { "dependencies.rclone.exemissing", "rclone.exe non trovato nello zip scaricato." },
                { "dependencies.installfailed", "Installazione non riuscita:\n{0}" },
                { "dependencies.installdone", "Installazione completata." },

                // ---- Informazioni / licenza ----
                { "mainform.menu.about", "Informazioni" },
                { "mainform.menu.view", "Visualizza" },
                { "mainform.menu.columns", "Colonne" },
                { "mainform.menu.language", "Lingua" },
                { "about.title", "Informazioni" },
                { "about.program", "Rclone Mount Manager" },
                { "about.credits", "Matteo Trasi - ABC Corsi - 2026" },
                { "about.button.license", "Leggi la licenza..." },
                { "common.close", "Chiudi" },

                { "license.title", "Licenza" },
                { "license.notfound", "File LICENSE.txt non trovato accanto al programma." },
                { "license.loaderror", "Impossibile leggere la licenza:\n{0}" },
                { "license.button.rclone", "Sito ufficiale rclone" },
                { "license.button.winfsp", "Sito ufficiale WinFsp" },

                // ---- lingua ----
                { "language.restart.title", "Lingua" },
                { "language.restart.message", "Il programma verrà riavviato per applicare la nuova lingua." },

                // ---- creazione cartella mount mancante ----
                { "mount.createfolder.title", "Cartella mancante" },
                { "mount.createfolder.message", "La cartella superiore al punto di mount non esiste:\n{0}\n\nVuoi crearla?" },
                { "mount.createfolder.create", "Crea" },
                { "mount.createfolder.ignore", "Ignora" },
                { "mount.createfolder.failed", "Creazione della cartella non riuscita:\n{0}" },
            };
        }
    }
}
