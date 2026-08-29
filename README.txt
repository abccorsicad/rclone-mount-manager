RCLONE MOUNT MANAGER
=====================

Come compilarlo
----------------
1. Copia questa cartella su Windows.
2. Fai doppio clic su build.bat (trova da solo csc.exe di .NET Framework,
   gia' incluso in Windows: nessuna libreria da installare).
3. Si genera RcloneMountManager.exe nella stessa cartella.

Struttura dei file
-------------------
- MountStore.cs    -> modulo dati puro (nessuna dipendenza da Windows Forms).
                      Legge i remote da "rclone config dump" e gestisce i dati
                      extra in mounts.json. E' la parte riusabile da altri
                      moduli (es. un futuro tool a riga di comando).
- RcloneConfig.cs  -> modulo che parla con rclone.exe per creare/configurare
                      remote: login OAuth interattivo (Drive/OneDrive/Dropbox)
                      o creazione diretta con credenziali (WebDAV/SFTP/FTP/S3,
                      con password sempre offuscate via "rclone obscure"
                      prima di essere passate a "rclone config create").
                      Tutte le chiamate a rclone.exe passano automaticamente
                      "--config" con il percorso di RcloneConfig.ConfigPath
                      (il rclone.conf dedicato a questo programma, vedi sotto).
- PresetStore.cs   -> preimpostazioni dei parametri VFS (--vfs-cache-mode,
                      --buffer-size, --vfs-read-chunk-size,
                      --vfs-cache-max-size), lette da presets.json. Le 4 di
                      base (Parametri di default / Minimo uso RAM / Minimo
                      uso disco / Personalizza) vengono create automaticamente
                      al primo avvio; il file si puo' ampliare a mano con
                      altre voci (basta rispettare lo stesso formato: una
                      preimpostazione con "Editable": false ha valori fissi,
                      "Editable": true rende i campi modificabili in GUI).
- Settings.cs      -> percorsi di rclone.exe, mounts.json e presets.json
                      (settings.json, creato al primo avvio).
- MainForm.cs      -> finestra principale: elenco mount, pulsanti
                      Monta / Smonta / Modifica / Elimina / Nuovo,
                      menu File > Importa/Esporta impostazioni,
                      Preimpostazioni parametri..., Percorso rclone.exe...
- MountEditForm.cs -> finestra di creazione/modifica di un mount: per un
                      remote NUOVO mostra anche il tipo di cloud e le
                      credenziali per tipo (WebDAV/SFTP/FTP/S3) o il pulsante
                      "Accedi"/"Configura in rclone" (OAuth per Drive,
                      OneDrive, Dropbox). La sezione parametri (preimpostazione,
                      VFS, parametri extra) si apre a parte dal pulsante
                      "Parametri avanzati...", vedi MountAdvancedParamsForm.cs.
- MountAdvancedParamsForm.cs -> finestra "Parametri avanzati", aperta dal
                      pulsante omonimo in MountEditForm. Riusa gli stessi
                      controlli (non li duplica): i valori restano sincronizzati
                      senza bisogno di copiarli avanti e indietro. Annulla
                      ripristina i valori precedenti. Accanto all'elenco delle
                      preimpostazioni ci sono i pulsanti Salva / Salva con
                      nome... / Elimina, che scrivono direttamente in
                      presets.json (indipendenti da OK/Annulla del dialog:
                      sono azioni immediate sulla libreria di preimpostazioni).
- TextPromptForm.cs -> piccola finestra generica per chiedere una riga di
                      testo (usata da "Salva con nome...").
- MountPointDetector.cs -> verifica CONCRETA (non basata sul solo processo) che
                      un mount sia comparso su disco: per una lettera, che
                      risulti pronta; per una cartella NTFS, che sia diventata
                      un reparse point (cosi' la monta WinFsp). Usata da
                      "Monta" per il controllo con timeout.
- ProcessDetector.cs -> interroga via WMI i processi rclone.exe REALMENTE in
                      esecuzione sul sistema (non solo quelli avviati da
                      questa istanza del programma) e li abbina ai mount
                      configurati confrontando nome del remote e punto di
                      mount nella riga di comando. E' quello che rende
                      affidabile la colonna "In esecuzione" anche subito dopo
                      aver riaperto il programma.
- FullConfigExport.cs -> orchestratore di Esporta/Importa: mette mounts.json
                      e il rclone.conf dedicato come DUE VOCI SEPARATE (nomi
                      originali) dentro lo stesso zip cifrato, cosi' si
                      possono ispezionare/estrarre singolarmente con un
                      qualsiasi strumento zip. L'import sovrascrive entrambi
                      i file cosi' come sono nel backup, senza passare da
                      "rclone config create/update".
- ZipCrypto.cs      -> crea/legge file .zip con una o piu' voci protette da
                      password (cifratura ZipCrypto tradizionale,
                      compatibile con 7-Zip/WinRAR/Esplora risorse), senza
                      librerie esterne.
- PasswordPromptForm.cs -> finestra per digitare la password (con conferma
                      in export, senza in import).
- RcloneNameValidator.cs -> verifica che l'id interno del remote rispetti le
                      regole reali di rclone (stessa regola usata da
                      fspath.CheckConfigName nel codice sorgente di rclone):
                      solo lettere, cifre, underscore, spazio, punto e
                      trattino; non vuoto, non inizia con trattino. Il limite
                      di 100 caratteri e' un tetto prudenziale nostro (rclone
                      non ne documenta uno). Usato in tempo reale mentre si
                      digita nel campo "id interno rclone".
- DependencyChecker.cs -> verifica se rclone (eseguendo "rclone version") e
                      WinFsp (cercando il servizio Windows "WinFsp.Launcher",
                      che WinFsp installa sempre) sono presenti.
- DependencyInstaller.cs -> se manca qualcosa, scarica rclone dall'URL
                      ufficiale "current" (non cambia mai nome, pensato per
                      automazioni) ed estrae TUTTI i file dello zip (incluso
                      il file di licenza COPYING) in una sottocartella
                      "rclone" accanto all'eseguibile. Per WinFsp, legge la
                      pagina ufficiale di download per trovare il link
                      dell'installer corrente, lo scarica e lo avvia in modo
                      NON silenzioso (l'utente vede e accetta la licenza
                      nell'installazione guidata normale).
- DependencyInstallForm.cs / InstallProgressForm.cs -> la prima spiega cosa
                      verra' scaricato e con quali licenze, prima di
                      procedere; la seconda mostra l'avanzamento durante il
                      download/installazione (che gira su un thread separato
                      per non bloccare la finestra).
- LinksConfig.cs   -> legge/scrive links.json: versione, URL di download e
                      URL della licenza di rclone e WinFsp. Tutti i link
                      (compresi quelli di download) vivono qui, non nel
                      codice: per passare a una versione nuova basta
                      modificare questo file.
- AboutForm.cs / LicenseViewerForm.cs -> il menu "Informazioni" mostra i
                      credit e un pulsante per leggere la licenza (GPLv3,
                      testo integrale in LICENSE.txt); la finestra della
                      licenza ha anche due pulsanti che aprono i siti
                      ufficiali di rclone e WinFsp nel browser.
- Lang.cs / DefaultStrings.cs / EnglishStrings.cs / LanguageFiles.cs -> vedi
                      la sezione "Lingua" piu' sotto.
- AppIcon.cs      -> l'icona del programma (app.ico) viene incorporata
                      nell'eseguibile in fase di compilazione (/win32icon in
                      build.bat) e riestratta a runtime per applicarla anche
                      come icona di ogni finestra: una sola fonte, niente
                      file .ico da distribuire separatamente per le finestre.
- Program.cs       -> punto di ingresso; legge le impostazioni, carica la
                      lingua scelta, poi crea la finestra principale.

File di configurazione rclone dedicato
------------------------------------------
Il programma NON usa il rclone.conf di sistema: tutte le chiamate a
rclone.exe passano "--config" puntando a un file dedicato accanto
all'eseguibile (rclone-mount-manager.conf di default, vedi Settings.cs).
Questo isola i remote gestiti da qui da eventuali altri usi di rclone sul
PC, e soprattutto rende affidabile Esporta/Importa: sono due semplici file
di testo (mounts.json + questo rclone.conf), quindi il backup/ripristino
non deve mai rieseguire "rclone config create" e non puo' far ripartire un
login OAuth per sbaglio.

Al primo avvio, se il file dedicato non esiste ancora ma viene trovato un
rclone.conf di sistema (in %APPDATA%\rclone\rclone.conf) con dei remote gia'
configurati, il programma propone di copiarlo come punto di partenza.

Come funziona l'elenco
------------------------
All'avvio il programma esegue "rclone config dump" e legge tutti i remote
gia' configurati in rclone.conf (nome + tipo: e' la fonte di verita', non
viene mai modificata direttamente da questo programma se non tramite i
comandi "rclone config create" lanciati dal pulsante Configura/Accedi). Per
ogni remote associa (se presente) i dati extra salvati in mounts.json: punto
di mount, parametri VFS, avvio automatico, note.

Creare un nuovo mount
------------------------
Nella finestra "Nuovo":
- se digiti/selezioni il nome di un remote GIA' presente in rclone, le
  credenziali non si toccano: compili solo punto di mount e parametri;
- se digiti un nome NUOVO, appare la sezione "Tipo di cloud e credenziali":
  scegli il servizio, compili i campi (o niente, per i tipi OAuth) e premi
  il pulsante ("Accedi" per Drive/OneDrive/Dropbox, apre una finestra di
  rclone che porta al login nel browser; "Configura in rclone" per gli
  altri tipi, che crea subito il remote con le credenziali inserite).
  Il pulsante OK si abilita solo dopo che il remote risulta configurato.

Preimpostazioni parametri
----------------------------
Il campo "Preimpostazione parametri" (dentro Parametri avanzati...) popola
automaticamente --vfs-cache-mode, --buffer-size, --vfs-read-chunk-size,
--vfs-read-chunk-size-limit, --vfs-cache-max-size e --vfs-cache-max-age.
Scegliendo "Personalizza" quei campi restano quelli gia' visualizzati (dalla
preimpostazione scelta prima) e diventano modificabili a mano — non vengono
azzerati; tornano ai valori di default del preset "Personalizza" solo se
erano ancora vuoti. L'elenco si gestisce direttamente dentro "Parametri
avanzati", con i pulsanti accanto alla preimpostazione: Salva (sovrascrive
quella selezionata con i valori attuali), Salva con nome... (ne crea una
nuova), Elimina.

Esporta/Importa
------------------
File > Esporta... chiede una password (due volte, per conferma) e genera un
file .zip protetto con quella password, con DUE VOCI SEPARATE al suo interno
(mounts.json e rclone-mount-manager.conf, con i nomi e il contenuto
originali): puoi estrarle singolarmente con un qualsiasi strumento zip
inserendo la password, comodo per fare delle prove.

File > Importa... mostra prima un avviso che spiega che l'operazione
sovrascrive sia l'elenco dei mount di questo programma sia il rclone.conf
dedicato con il contenuto del backup; poi chiede il file .zip e la sua
password. Essendo una copia diretta dei due file (non una ricostruzione via
"rclone config create"), i remote OAuth funzionano subito, senza rifare il
login nel browser.

Il file va comunque trattato come un file di credenziali: la cifratura ZIP
classica non e' robusta quanto gli standard moderni, ma richiede comunque la
password corretta per essere aperta.

Primo avvio
------------
Se rclone.exe non e' nel PATH di sistema, il programma segnala l'errore
alla partenza: usa File > Percorso rclone.exe... per indicarlo manualmente
(viene salvato in settings.json per le volte successive).

Nota su Monta/Smonta
----------------------
"Monta" avvia "rclone mount" in background componendo la riga di comando dai
parametri strutturati salvati (VFS, rete, eventuali flag extra liberi), poi
attende fino a 20 secondi che il mount compaia DAVVERO su disco (lettera
pronta, o cartella diventata un mount point): se rclone si chiude prima
mostra l'errore con il dettaglio (stderr); se il tempo scade, viene sempre
segnalato come un vero errore (non piu' un avviso generico "forse e'
lento") — verifica il punto di mount e le cartelle necessarie.

Per un mount su CARTELLA NTFS, prima di avviare il mount il programma
controlla che la cartella SUPERIORE al punto di mount esista gia' (WinFsp
non la crea da solo): se manca, chiede cosa fare con tre pulsanti —
Annulla (interrompe il mount), Crea (la crea e prosegue), Ignora (prosegue
comunque, a rischio dell'utente). Es. per un punto di mount
C:\mount\cloud\dropbox\Pippo, viene verificata l'esistenza di
C:\mount\cloud\dropbox (non della cartella "Pippo" stessa).

Nota tecnica importante: se una cartella o una lettera sia effettivamente
montata viene riconosciuto guardando la FORMA del punto di mount stesso
(es. "O:" e' una lettera, "C:\Mount\x\y" e' una cartella), non un campo
salvato a parte: questo evita che mount configurati con una versione
precedente del programma (dove quel campo poteva restare vuoto) vengano
scambiati per lettere di unita' e diano un falso "montato con successo"
quando in realta' rclone e' gia' uscito senza fare nulla.

La colonna "In esecuzione" non si basa piu' sui soli processi avviati da
questa istanza: ad ogni aggiornamento dell'elenco (anche all'avvio del
programma) interroga i processi rclone.exe realmente attivi su Windows e
li abbina ai mount configurati, quindi riflette lo stato vero anche se il
programma e' stato chiuso e riaperto con un mount ancora attivo. "Smonta"
termina il processo rclone corrispondente (rilevato allo stesso modo), che
con WinFsp libera anche la lettera/cartella di mount. Con un mount
selezionato, "Apri percorso" apre direttamente il punto di mount in
Esplora risorse.

Verifica e installazione automatica di rclone/WinFsp
----------------------------------------------------------
Ad ogni avvio (e da File > Verifica componenti...) il programma controlla
se rclone e WinFsp sono presenti. Se manca qualcosa, mostra prima una
finestra che spiega cosa verra' scaricato e con quali licenze (MIT per
rclone, GPLv3/FLOSS per WinFsp), indicando chiaramente se un componente e'
gia' presente; solo dopo aver premuto "Continua" scarica rclone (estratto
con tutti i suoi file, licenza inclusa, in una sottocartella "rclone"
accanto all'eseguibile) e avvia l'installer ufficiale di WinFsp in modo NON
silenzioso, cosi' sei tu ad accettarne la licenza durante l'installazione
guidata normale. Gli URL di download vengono letti da links.json (creato al
primo avvio con versioni verificate al momento della stesura): per
aggiornare a una versione nuova basta modificare quel file, non serve
ricompilare. Se rclone era gia' stato scaricato da questo programma in
precedenza, il percorso viene ritrovato automaticamente senza riproporre il
download.

Informazioni e licenza
--------------------------
Il menu "Informazioni" mostra i credit ("Matteo Trasi - ABC Corsi - 2026")
e un pulsante "Leggi la licenza..." che apre il testo integrale della
licenza di questo programma (GPLv3, in LICENSE.txt accanto all'eseguibile).
Nella finestra della licenza ci sono anche due pulsanti che aprono nel
browser i siti ufficiali di rclone e WinFsp.

Lingua
---------
Ogni testo della GUI vive in un file lang-<codice>.json (es. lang-it.json,
lang-en.json), non nel codice: il programma include gia' italiano e
inglese, generati da DefaultStrings.cs ed EnglishStrings.cs. Il menu
"Lingua" elenca automaticamente ogni file lang-*.json trovato nella
cartella del programma: per aggiungere una lingua nuova (tedesco, russo,
francese, arabo, cinese, thailandese, coreano, giapponese...) basta
copiare lang-en.json in lang-<codice>.json (es. lang-de.json) e tradurne i
valori, senza toccare il codice.

Il nome del FILE (lang-de.json) da' il codice lingua, usato per ricordare
la scelta salvata; il nome mostrato nel menu si legge invece dalla chiave
"_meta.language_name" DENTRO al file, scritto nella lingua stessa (es.
"Deutsch", "Русский", "Français", "العربية", "中文", "ไทย", "한국어",
"日本語"): cosi' il menu mostra sempre il nome giusto, in scrittura
nativa, senza che il programma debba conoscere in anticipo i nomi di
lingue che ancora non esistono. Se quella chiave manca, il menu mostra il
codice del file come ripiego.

Cambiando lingua dal menu, il programma salva la scelta e si riavvia da
solo per applicarla ovunque.

Lingue incluse in questo pacchetto: italiano, inglese, francese, spagnolo,
portoghese, russo, arabo, cinese (semplificato) — 173 chiavi ciascuna,
verificato che corrispondano esattamente (nessuna mancante o in eccesso).

Nota sull'arabo: il testo viene mostrato correttamente (in arabo), ma le
finestre del programma non si "specchiano" automaticamente da destra a
sinistra (RTL) — quella sarebbe una modifica separata e piu' invasiva
all'interfaccia grafica, non inclusa qui. Se ti serve, fammelo sapere.

Avvio automatico al login
------------------------------
Il flag "Avvio automatico al login" di un mount (nella finestra Nuovo/
Modifica) ora e' collegato per davvero a un avvio reale: se ALMENO un
mount ha questo flag attivo, il programma si registra nella chiave Run
del Registro di Windows (utente corrente, non serve essere
amministratore); se nessun mount ce l'ha piu', la voce viene rimossa. Ad
ogni avvio del programma (incluso quindi l'avvio automatico al login),
tutti i mount con il flag attivo vengono montati in automatico, con lo
stesso controllo di riuscita/errore del pulsante "Monta" manuale.

Configurazione via browser (rclone gui)
--------------------------------------------
Il pulsante "Configura via browser (rclone gui)" nella finestra
principale avvia l'interfaccia di configurazione integrata di rclone nel
browser (equivalente a "rclone gui --config <file dedicato>" da riga di
comando), senza mostrare la finestra della console.
