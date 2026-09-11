RCLONE MOUNT MANAGER
=====================

Novita' della versione 1.3.0 rispetto alla 1.2.3 (ultima pubblicata)
----------------------------------------------------------------------
Riepilogo di alto livello di tutto cio' che e' cambiato da quando e'
stata pubblicata l'ultima volta; i dettagli tecnici di ciascun punto
sono nelle sezioni dedicate piu' sotto in questo stesso file.

1. Sistema dei parametri di mount riprogettato da zero. Non piu' uno
   schema fisso di campi (VfsCacheMode/BufferSize/DirectIO/ExtraArgs):
   ogni preset ora e' un elenco libero di opzioni gia' pronte per la
   riga di comando. 11 preset inclusi (4 generici + 7 ottimizzati per
   provider specifico: OneDrive/Google Drive/Dropbox/FTP/SFTP/Mega/
   WebDAV). Nuovo editor "Personalizza" a tabella (parametro/valore,
   righe aggiungibili/eliminabili) per chi vuole modificare le opzioni
   di un singolo mount senza creare un preset apposta, con la
   possibilita' di salvarle comunque come nuovo preset riutilizzabile.
   mounts.json e' passato al formato v2 (migrazione manuale da fare a
   mano per chi aggiorna un'installazione esistente, vedi sezione
   dedicata piu' sotto: non c'e' compatibilita' automatica col formato
   vecchio).

2. Finestra "Informazioni" riscritta: mostra ora le versioni vere di
   Rclone Mount Manager, rclone e WinFsp (lette a runtime, non
   scritte a mano), con pulsanti separati per licenza e sito web di
   ciascuno dei tre.

3. Nuovo primo avvio: al lancio iniziale del programma (una volta
   sola) compaiono un disclaimer e la scelta della lingua fra
   quelle disponibili, prima di qualunque altra cosa.

4. Sistema delle traduzioni consolidato: le 8 lingue vivono ormai solo
   nei rispettivi file lang-*.json (non piu' anche duplicate in moduli
   .cs), riducendo il rischio di disallineamento fra le due copie.

5. Il file "links.json" (URL di download di rclone/WinFsp) e' stato
   rinominato in "startupDownloadLinks.json" e semplificato: non
   contiene piu' informazioni di licenza/versione (ora gestite dalla
   finestra Informazioni in modo dinamico).

6. Finestra "Trasferimenti in corso" riscritta per mostrare TUTTI i
   mount attivi contemporaneamente (non piu' uno alla volta), inclusi
   quelli senza cache VFS (--direct-io) — prima invisibili a qualunque
   monitoraggio. Per questo, ogni mount viene ora avviato sempre con
   --rc, non piu' solo quando la cache e' attiva.

7. Numerose correzioni di bug (alcuni gia' presenti nella 1.2.3, mai
   notati prima): un crash reale su Windows causato da un overload di
   .NET presente solo in Mono (l'ambiente usato per compilare/testare
   qui) ma assente nel vero .NET Framework; il rilevamento della
   cartella di installazione di WinFsp non funzionava con le
   installazioni piu' recenti che usano una struttura "SxS"; la
   finestra di scelta lingua al primo avvio mostrava un nome di classe
   invece del nome della lingua; e altri dettagli minori documentati
   nelle sezioni corrispondenti piu' sotto.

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
- PresetStore.cs   -> preimpostazioni (presets.json): ogni preset ha solo
                      un nome, il proprio elenco libero di opzioni gia'
                      pronte per la riga di comando ("--vfs-cache-mode
                      off", "--direct-io", ecc. — nessuno schema fisso di
                      campi comune a tutte), e delle note sulla fonte. Le
                      11 di base (4 generiche + 7 specifiche per provider
                      verificato — OneDrive/Google Drive/Dropbox/FTP/SFTP/
                      Mega/WebDAV) vengono create automaticamente al primo
                      avvio; il file si puo' ampliare a mano, o dalla GUI
                      stessa (vedi "Personalizza" piu' sotto).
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
                      OneDrive, Dropbox). Sotto, l'elenco a discesa dei
                      preset (mostra sempre tutti, nessun filtro per
                      provider) e il pulsante "Personalizza", che apre
                      MountAdvancedParamsForm.cs.
- MountAdvancedParamsForm.cs -> editor avanzato dei parametri, aperto dal
                      pulsante "Personalizza": una tabella libera
                      parametro/valore (nessuno schema fisso), con un
                      pulsante "-" per riga per eliminarla e un pulsante
                      "+" per aggiungerne una vuota. Confermando con OK,
                      quelle diventano le opzioni personalizzate del mount
                      (non piu' legate a nessun preset con nome — l'elenco
                      preset in MountEditForm mostra allora una voce
                      speciale "Personalizzato"). "Salva come nuova" (in
                      basso a sinistra) chiede un nome e scrive il set
                      corrente direttamente in presets.json come un nuovo
                      preset riutilizzabile, poi chiude la finestra.
- TextPromptForm.cs -> piccola finestra generica per chiedere una riga di
                      testo (usata da "Salva come nuova" nell'editor
                      avanzato dei parametri).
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
- LinksConfig.cs   -> legge/scrive startupDownloadLinks.json: solo l'URL di
                      download di rclone e WinFsp (versione e licenza non
                      vivono piu' qui: la finestra Informazioni li rileva
                      da sola, in modo dinamico). Per passare a una
                      versione nuova basta modificare questo file.
- AboutForm.cs / LicenseViewerForm.cs -> il menu "Informazioni" mostra i
                      credit e un pulsante per leggere la licenza (GPLv3,
                      testo integrale in LICENSE.txt); la finestra della
                      licenza ha anche due pulsanti che aprono i siti
                      ufficiali di rclone e WinFsp nel browser.
- Lang.cs / EnglishStrings.cs / LanguageFiles.cs -> vedi
                      la sezione "Lingua" piu' sotto.
- AppIcon.cs      -> l'icona del programma (app.ico) viene incorporata
                      nell'eseguibile in fase di compilazione (/win32icon in
                      build.bat) e riestratta a runtime per applicarla anche
                      come icona di ogni finestra: una sola fonte, niente
                      file .ico da distribuire separatamente per le finestre.
- Program.cs       -> punto di ingresso; al primissimo avvio mostra
                      disclaimer e scelta della lingua (vedi piu' sotto),
                      poi legge le impostazioni, carica la lingua scelta
                      e crea la finestra principale.
- FirstRunDisclaimer.cs / FirstRunChooseLang.cs -> vedi la sezione
                      "Disclaimer e scelta della lingua al primo avvio"
                      piu' sotto.
- FormSizing.cs    -> modulo riutilizzabile per dimensionare una finestra
                      sul suo contenuto vero invece di un ClientSize fisso
                      indovinato a mano; vedi la sezione dedicata piu'
                      sotto.
- MountPointKind.cs -> capisce se un punto di mount e' una lettera di unita'
                      (es. "O:") o una cartella NTFS dal solo testo del
                      percorso, usato in piu' punti per evitare di
                      duplicare quella logica.
- RcloneRcClient.cs -> comunica con l'endpoint di controllo remoto (--rc)
                      di un mount con cache VFS attiva: legge la coda di
                      caricamento (vfs/queue), le statistiche (vfs/stats) e i
                      trasferimenti globali (core/stats, anche per i mount
                      --direct-io), usato dalla finestra "Trasferimenti in corso".
- TransfersDialog.cs -> finestra "Trasferimenti in corso": TUTTI i mount
                      rclone attivi insieme (non solo quello selezionato),
                      albero a due livelli (mount/file), aggiornato ogni 2s;
                      vedi la sezione dedicata piu' sotto per i dettagli.
- PendingTransfersConfirmForm.cs -> avviso mostrato prima di smontare un
                      mount con trasferimenti ancora in coda: spiega che i
                      file resteranno incompleti sul cloud se si conferma.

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
Nella finestra Nuovo/Modifica mount, l'elenco a discesa dei preset (sempre
tutti visibili, senza alcun filtro per tipo di cloud) mostra le opzioni
gia' pronte lette da presets.json. Il pulsante "Personalizza" apre
l'editor a tabella (MountAdvancedParamsForm.cs, vedi sopra): confermando
con OK le opzioni diventano personalizzate per quel mount soltanto, e
l'elenco preset mostra allora una voce speciale "Personalizzato" (non un
preset vero, non esiste in presets.json) — serve a non dare mai
l'impressione fuorviante che il mount stia usando un preset con nome
qualsiasi, e a non perdere le opzioni personalizzate riaprendo la
finestra. "Salva come nuova" (dentro l'editor) scrive invece il set
corrente come un vero e proprio nuovo preset in presets.json, riutilizzabile
per qualunque altro mount.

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
guidata normale. Gli URL di download vengono letti da
startupDownloadLinks.json (creato al primo avvio con URL verificati al
momento della stesura): per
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
lang-en.json), non nel codice: il programma include gia' 8 lingue
(italiano, inglese, francese, spagnolo, portoghese, russo, arabo, cinese).
Solo l'inglese ha ancora un modulo .cs generatore (EnglishStrings.cs,
tenuto come ultima rete di sicurezza incorporata e per le finestre del
primo avvio, sempre in inglese fisso — vedi piu' sotto): le altre 7
lingue vivono ormai solo nel loro file lang-*.json, che e' la loro unica
fonte vera. Il menu "Lingua" elenca automaticamente ogni file lang-*.json
trovato nella cartella del programma: per aggiungere una lingua nuova
(tedesco, thailandese, coreano, giapponese...) basta copiare lang-en.json
in lang-<codice>.json (es. lang-de.json) e tradurne i valori, senza
toccare il codice.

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

Colonna "Trasferimenti in corso"
------------------------------------
Mostra quanti file sono in coda o in caricamento in questo momento per
ogni mount con la cache VFS attiva (preset diversi da "Scrittura
diretta"): vuota se sono zero o se il mount non e' avviato, il numero se
maggiore di zero. Per i mount con "Scrittura diretta" (cache disattivata)
mostra invece "Trasf. diretto": rclone stesso non espone questa
informazione quando la cache e' spenta, perche' i trasferimenti in quel
caso avvengono in modo sincrono, non in coda.

Tecnicamente, ogni mount con la cache attiva viene ora avviato con un
endpoint di controllo remoto dedicato di rclone (--rc), vincolato al solo
loopback (127.0.0.1) e con una porta libera diversa per ciascuno: resta
un processo per mount, come deciso, non un unico processo condiviso. La
porta non viene salvata da nessuna parte: ad ogni aggiornamento
dell'elenco viene letta direttamente dalla riga di comando del processo
attivo (la stessa tecnica gia' usata per capire se un mount e' montato),
quindi funziona anche dopo aver chiuso e riaperto il programma, senza
nessun file da tenere sincronizzato e senza rischio di dati obsoleti se
il programma si chiude in modo brusco. Vale solo per i mount avviati con
una versione di questo programma che include questa funzionalita': un
mount avviato da uno script esterno, o da una versione precedente non ha
--rc nella sua riga di comando, quindi la colonna restera' vuota per lui
finche' non lo smonti e rimonti da qui.

Prima di smontare (pulsante "Smonta", non "Smonta tutto"), se il conteggio
e' maggiore di zero compare una finestra di conferma dedicata ("N file in
coda, smontare ugualmente?", pulsanti Smonta/Annulla) invece di procedere
subito.

L'elenco si aggiorna anche da solo ogni 5 secondi mentre il programma e'
aperto (non solo dopo Monta/Smonta/Modifica), cosi' questa colonna non
resta ferma al valore dell'ultima azione manuale.

Un limite importante di rclone stesso, non di questo programma: un file
viene messo "in coda" per il caricamento verso il cloud solo DOPO essere
stato chiuso (rclone lo scrive prima nella cache VFS locale, e lo carica
in un secondo momento). Questo significa che, mentre un file e' ancora in
fase di copia (es. Esplora risorse mostra la barra di avanzamento), la
colonna mostra ancora vuoto e "Smonta" non dara' l'avviso: se smonti in
quel momento, Esplora risorse stesso segnalera' un errore alla copia,
quindi non sembrera' comunque andata a buon fine. L'avviso invece scatta
correttamente non appena rclone ha davvero preso in carico il
trasferimento verso il cloud (dopo la chiusura del file).

Il messaggio di avviso specifica chiaramente che i file interrotti a
meta' caricamento restano corrotti e incompleti sul lato cloud (il nome
del file remoto risultera' corretto, ma il contenuto sara' parziale).

Se scegli di smontare comunque nonostante l'avviso, il programma cancella
subito dopo le cartelle di cache di QUEL mount in %localappdata%\rclone\
vfs e vfsMeta (i percorsi esatti sono quelli che rclone stesso riporta
tramite "vfs/stats", non una struttura di cartelle indovinata): questo
evita che al mount successivo rclone riprenda a caricare un file gia'
finito corrotto sul cloud. Questa pulizia scatta SOLO in quel caso
preciso (trasferimenti in corso + hai scelto tu di smontare comunque):
uno smontaggio normale a coda vuota, o un'interruzione improvvisa del
programma (es. un blackout), non toccano mai la cache.

La cancellazione avviene solo dopo aver confermato che il processo rclone
sia DAVVERO terminato (controllo diretto del PID, non un'attesa a tempo
fisso), e ritenta piu' volte con una breve pausa se la cartella risulta
ancora occupata per un istante subito dopo (es. il driver WinFsp che
rilascia le sue risorse con un lieve ritardo). Se anche cosi' continua a
fallire, il programma mostra un messaggio con il percorso esatto e il
motivo del fallimento, con un pulsante "Riprova" per tentare di nuovo
sul posto (utile per capire cosa sta succedendo davvero sul tuo sistema,
invece di far sparire il problema in silenzio).

Pulsante e menu "Trasferimenti in corso"
---------------------------------------------
Selezionando un mount attivo con la cache accesa, il pulsante
"Trasferimenti in corso" (disponibile anche col tasto destro sull'elenco)
apre una finestra con l'elenco dei file attualmente in coda o in
caricamento verso il cloud per quel mount: nome, dimensione, stato (in
caricamento / in attesa), numero di tentativi. La finestra si aggiorna da
sola ogni 2 secondi mentre resta aperta.

Non mostra una percentuale di avanzamento per singolo file: quell'
informazione non esiste nell'API di rclone (verificato nel codice
sorgente). Non e' nemmeno possibile annullare un singolo trasferimento
dall'elenco: verificato che rclone non lo supporta in modo affidabile
(segnalazioni reali confermano che anche il comando pensato per questo,
"job/stop", non interrompe davvero il caricamento).

Menu del tasto destro sull'elenco principale
---------------------------------------------------
Clic destro su una voce: Modifica, Elimina, Monta/Smonta (cambia a
seconda dello stato), Apri percorso, Trasferimenti in corso — le stesse
azioni dei pulsanti, comode senza dover spostare il mouse fino in fondo
alla finestra.

Avviso in "Smonta tutto" con trasferimenti in corso
----------------------------------------------------------
Se almeno uno dei mount attivi ha trasferimenti in coda, il messaggio di
conferma di "Smonta tutto" aggiunge un avviso: i trasferimenti verranno
sospesi e ripresi al prossimo montaggio, ma fino ad allora i file
restano corrotti sul cloud — meglio smontare i mount uno alla volta in
quel caso, per poter vedere l'avviso specifico di ciascuno.

Nota tecnica: la cancellazione NON controlla prima se la cartella esiste
(Directory.Exists) — quel metodo, per comportamento documentato di .NET,
restituisce "false" anche quando la cartella esiste ma non e' accessibile
per un errore qualsiasi (permessi, risorsa ancora agganciata da un
driver...), facendo credere per errore che non ci sia piu' nulla da
cancellare. Ci si affida solo all'esito reale del tentativo di
cancellazione.

Altra nota tecnica: rclone (scritto in Go) aggiunge di sua iniziativa ai
percorsi che riporta il prefisso Windows dei "percorsi estesi" (\\?\, per
bypassare il limite storico di 260 caratteri). Le API di System.IO in
.NET Framework pero' non lo gestiscono in modo affidabile e lo rifiutano
con "caratteri non validi nel percorso": il programma lo toglie appena
riceve il percorso da rclone, prima di usarlo in qualsiasi operazione sul
file system.

Cambio radicale: nuovo sistema di preset (versione 1.4.0)
---------------------------------------------------------------
mounts.json e presets.json sono passati alla versione 2/3 del loro
formato: ogni mount ora salva solo un flag "usa un preset" (con il nome
del preset) oppure il proprio elenco libero di opzioni personalizzate,
al posto dei vecchi campi fissi (VfsCacheMode, BufferSize, DirectIO,
ExtraArgs, ecc., che non esistono piu'). Ogni preset in presets.json
porta il proprio elenco di opzioni gia' pronte per rclone, senza uno
schema comune imposto: provider diversi possono avere opzioni del tutto
diverse tra loro (es. OneDrive ha --tpslimit, Google Drive ha
--drive-chunk-size, nessuno dei due ha entrambi).

QUESTO E' UN CAMBIO NON COMPATIBILE con le versioni precedenti: i mount
configurati con una versione precedente del programma NON verranno letti
correttamente da questa versione. Non c'e' (ancora) una migrazione
automatica: se hai mount gia' configurati, tienine da parte una copia di
mounts.json prima di aggiornare.

Sono inclusi 7 preset specifici per provider verificati con ricerche
mirate (documentazione ufficiale di rclone dove disponibile, altrimenti
segnalazioni concordanti di piu' utenti reali, dichiarato onestamente
preset per preset nel campo "Notes" di ciascuno): OneDrive, Google Drive,
Dropbox, FTP, SFTP, Mega, WebDAV.

Nella finestra Nuovo/Modifica mount, al posto del pulsante "Parametri
avanzati" c'e' ora l'elenco a discesa dei preset (mostra sempre TUTTI i
preset disponibili, senza alcun filtro per tipo di cloud: la scelta e'
sempre libera) e un pulsante "Personalizza".

Il pulsante "Personalizza" apre un editor a tabella libera
parametro/valore (nessuno schema fisso di campi): ogni riga ha un
pulsante "-" per eliminarla, un pulsante "+" sotto la tabella ne aggiunge
una vuota. Confermando con OK, quelle diventano le opzioni personalizzate
di quel mount (non piu' legate a nessun preset con nome). Il pulsante
"Salva come nuova" (in basso a sinistra) chiede un nome e aggiunge il set
corrente direttamente a presets.json come un preset vero e proprio,
riutilizzabile per qualunque altro mount: da quel momento il mount
modificato torna a "usa un preset" su quello appena creato.

Quando un mount ha opzioni personalizzate (non salvate come preset con
nome), l'elenco a discesa mostra selezionata una voce speciale
"Personalizzato" (non un preset vero, non esiste in presets.json):
compare in fondo all'elenco, sempre presente. Serve a non dare mai
l'impressione fuorviante che il mount stia usando un preset con nome
qualsiasi quando in realta' no, e a non perdere le opzioni personalizzate
riaprendo la finestra (prima si "smarrivano" visivamente, restando pero'
salvate correttamente). Non si puo' usare "Personalizzato" come nome per
"Salva come nuova": e' riservato.

Finestra "Informazioni" riscritta (v1.3.0)
-------------------------------------------------
Mostra tre sezioni: "Rclone Mount Manager" con la sua versione (in
evidenza, grassetto e carattere piu' grande, letta direttamente dal file
.exe in esecuzione), poi "rclone" e "WinFsp" con le rispettive versioni
(carattere normale). Ogni sezione ha due pulsanti, Licenza e Sito web:

- Rclone Mount Manager: la licenza e' quella gia' inclusa (LICENSE.txt),
  il sito e' https://github.com/abccorsicad/rclone-mount-manager
- rclone: la licenza si apre nel browser (https://rclone.org/licence/,
  non e' un file spedito col programma), il sito e' https://rclone.org
- WinFsp: la licenza e' un file locale nella cartella di installazione
  di WinFsp (license.txt), il sito e' https://winfsp.dev/

La versione di rclone si legge eseguendo "rclone version" (stesso
comando gia' usato per verificarne la disponibilita') e prendendone la
prima riga. La cartella di installazione di WinFsp si trova leggendo
l'ImagePath del servizio Windows "WinFsp.Launcher" (sempre installato
insieme a WinFsp) e risalendo alla cartella radice: e' piu' affidabile
di un percorso fisso, perche' quello vero e' cambiato piu' volte fra le
versioni di WinFsp. Se il servizio non si trova, si prova comunque con
le due cartelle Program Files piu' comuni come ripiego. La versione di
WinFsp si legge dalle informazioni file di uno dei suoi eseguibili
principali (winfsp-x64.dll, winfsp-x86.dll, launchctl-x64.exe o
launchctl-x86.exe, il primo trovato). Se rclone o WinFsp non si
riescono a rilevare, la finestra lo dice chiaramente invece di lasciare
il campo vuoto o indovinare.

L'autore ("Matteo Trasi - ABC Corsi - 2026") compare subito sotto al
nome del programma, prima dei suoi due pulsanti Licenza/Sito web (non
piu' in fondo alla finestra).

La finestra si dimensiona da sola sul contenuto vero, invece di un
ClientSize fisso indovinato a mano (che lasciava spazio vuoto in
fondo, o a volte anche a destra): nuovo modulo riutilizzabile,
FormSizing.FitToContent(form, control), pensato per essere richiamato
da qualunque altra finestra dopo aver costruito tutti i suoi controlli.
Il ridimensionamento avviene una volta sola, al momento della
chiamata: dopo, la finestra resta liberamente ridimensionabile a mano
come qualunque altra finestra Sizable (non torna a "scattare" alla
dimensione calcolata se l'utente la ingrandisce o la rimpicciolisce).

Lo stesso modulo e' ora applicato anche a MountEditForm.cs (Nuovo/
Modifica mount): il ridimensionamento avviene alla fine del
costruttore, quando tutta la visibilita' dei campi e' ormai decisa (es.
il gruppo tipo cloud nascosto in Modifica). Restano identiche a prima
la possibilita' di ridimensionare la finestra a mano e l'eventuale
comparsa della barra di scorrimento se il contenuto e' comunque piu'
alto dello schermo disponibile.

Nota per chi lavora su questo file in futuro: durante questa modifica
e' emerso un difetto preesistente, non legato al ridimensionamento e
non corretto qui (fuori dallo scopo di questa richiesta): in
BuildCredentialPanels(), la variabile "y" pensata per impilare i
sotto-pannelli delle credenziali (webdav/sftp/ftp/s3) uno sotto
l'altro non viene mai incrementata, quindi restano tutti sovrapposti
alla stessa posizione (0,0) — innocuo perche' ne e' visibile sempre e
solo uno alla volta, ma vale la pena saperlo se in futuro si tocca
quella parte.

links.json rinominato in startupDownloadLinks.json (v1.3.0)
-------------------------------------------------------------------
Il vecchio nome dava l'impressione che contenesse anche i dati di
licenza (li conteneva davvero, in campi mai letti da nessuna parte):
la finestra Informazioni ora rileva licenze e versioni in modo
dinamico e indipendente (vedi sopra), quindi quei campi ("version",
"license_type", "license_url") sono stati tolti anche dal file. Resta
solo cio' che serve davvero: l'URL da cui scaricare rclone e WinFsp se
mancano al primo avvio. Settings.cs: il campo si chiama ora
StartupDownloadLinksJsonPath (era LinksJsonPath).

Lingue: un solo modulo .cs incorporato (v1.3.0)
------------------------------------------------------
Prima ogni lingua aveva il proprio file .cs (DefaultStrings.cs per
l'italiano, EnglishStrings.cs, FrenchStrings.cs, ecc.), usato sia per
generare i file lang-*.json sia come ripiego se mancava una chiave.
Questo duplicava gli stessi testi in due posti (rischio di disallineamento
se si modificava solo uno dei due). Ora restano solo i file lang-*.json
(l'unica fonte vera per ciascuna lingua, comprese tutte le 7 diverse
dall'italiano/inglese) e un solo modulo .cs, EnglishStrings.cs, tenuto
come ultima rete di sicurezza incorporata nel programma (per creare un
file lang-xx.json che non esiste ancora, o completare chiavi mancanti
dopo un aggiornamento) e perche' le finestre del primo avvio (sotto)
sono sempre in inglese fisso, prima che una lingua sia stata scelta.
Nota: se lang-fr.json (o un'altra lingua diversa dall'inglese) dovesse
mancare del tutto, verrebbe ricreato con testo INGLESE sotto quel nome
(non c'e' piu' un modulo .cs francese da cui generarlo correttamente) —
un caso limite raro (il file e' spedito col programma), ma da sapere.

Disclaimer e scelta della lingua al primo avvio (v1.3.0)
------------------------------------------------------------------
Al primissimo avvio (mai piu' dopo, salvo cancellare settings.json),
prima di qualunque altra cosa, compaiono in sequenza due finestre
SEMPRE in inglese fisso (nessuna lingua e' ancora stata scelta, quindi
non si puo' usare il sistema di traduzione per il loro testo):

1. FirstRunDisclaimer.cs — testo di manleva standard (garanzia "AS IS",
   nessuna responsabilita' per danni). OK prosegue, Annulla chiude
   subito tutto il programma, senza aprire nient'altro.
2. FirstRunChooseLang.cs — elenco delle lingue disponibili, letto
   direttamente dai file lang-*.json presenti (ciascuna mostrata col
   proprio nome, es. "Italiano", "Français", "العربية"): nessuna lingua
   codificata in anticipo nel programma, basta aggiungere un file per
   renderla scegliibile. La scelta viene salvata in settings.json
   (LanguageCode + FirstRunCompleted=true) e usata da quel momento in
   poi per tutto il resto del programma, comprese le finestre gia'
   esistenti di verifica componenti e ripresa di una configurazione
   rclone presente.

Elenco principale: aggiornamento in place, niente piu' scroll azzerato
------------------------------------------------------------------------
Ad ogni aggiornamento automatico dell'elenco (ogni 5s) o dopo un'azione
manuale, RefreshList() ricreava tutti gli elementi della lista da zero
(Items.Clear() + ricostruzione): la selezione veniva preservata a
parte, ma la posizione di scorrimento no, tornando sempre in cima.

Un primo tentativo di correzione (catturare e poi "restaurare" la
posizione di scorrimento per corrispondenza col nome del mount, con lo
stesso schema gia' usato per la selezione) si e' rivelato insufficiente:
se non c'era ancora nessuna selezione (es. l'utente stava solo
scorrendo un elenco lungo per scegliere cosa cliccare), non c'era nulla
da "restaurare" e la vista tornava comunque in cima ad ogni refresh
automatico, rendendo impossibile scorrere con calma.

La correzione vera (RefreshList() in MainForm.cs): non si svuota piu'
l'elenco. Si costruisce una mappa RemoteName->riga gia' presente, e per
ogni mount si aggiorna solo il TESTO delle celle della riga esistente
(se il mount c'era gia'), oppure si aggiunge una riga nuova (se e'
comparso), oppure si rimuove quella non piu' presente (se e' stato
eliminato) — mai un Clear() dell'intero elenco. Cosi' WinForms non ha
alcun motivo di toccare scroll o selezione da solo, in nessun caso:
sono l'oggetto ListViewItem stesso a restare invariato (stessa
istanza, non solo stesso testo), non un valore ricostruito da
riparare a posteriori. Verificato con test dedicati: l'oggetto riga
resta letteralmente lo stesso dopo un refresh senza modifiche reali;
la selezione e lo scroll restano intatti anche senza alcuna selezione
attiva; l'eliminazione di un mount (anche quello in cima alla vista)
rimuove solo quella riga senza toccare le altre; l'aggiunta di un
mount nuovo non disturba le righe gia' presenti.

Finestra "Trasferimenti in corso" riscritta per tutti i mount insieme (v1.3.0)
----------------------------------------------------------------------
Il pulsante "Trasferimenti in corso" (e la relativa voce nel menu File)
apre ora un'unica finestra che mostra TUTTI i mount rclone attivi in
questo momento, non solo quello selezionato — rileva ogni processo
rclone.exe con --rc attivo, comunque sia stato avviato (anche a mano da
riga di comando, non solo da questo programma). Un albero a due livelli
(riga padre = mount, righe figlie = singoli file, con freccia ↑upload/
↓download e percentuale se disponibile), aggiornato ogni 2 secondi.

Logica di rilevamento (sviluppata e verificata in un progetto satellite
separato, RcloneInstanceMonitor, poi riportata qui riusando le
strutture RC gia' esistenti invece di duplicarle): combina core/stats
(endpoint globale al processo rclone, non specifico alla cache VFS —
cattura anche i mount --direct-io, che scrivono comunque in modo
sequenziale verso il cloud) e vfs/queue (solo mount con cache attiva,
per i nomi dei file ancora solo in coda). Un elemento di core/stats
resta nell'elenco anche un po' DOPO che rclone lo ha gia' completato
con successo (rimosso solo piu' tardi da rclone stesso): viene escluso
controllando il campo completed_at (RcloneRcClient.CoreTransferItem.
IsActive). La direzione (upload/download) e' dedotta dal campo dstFs
(IsUpload): presente=upload, assente=download — verificato leggendo il
codice sorgente di rclone stesso (fs/accounting/transfer.go e i punti
che chiamano NewTransfer/operations.Copy), non solo la documentazione.

Per questo TUTTI i mount vengono ora avviati con --rc, non piu' solo
quelli con cache VFS attiva: senza --rc un mount non avrebbe alcun
endpoint da interrogare, restando invisibile a questa finestra. Tolta
di conseguenza la colonna "Trasferimenti in corso" dall'elenco
principale (e le chiamate RC ripetute ad ogni refresh a 5s che la
alimentavano): quell'informazione vive ora solo nella nuova finestra
dedicata, con un refresh proprio piu' frequente (2s) mirato a quello
scopo soltanto.
