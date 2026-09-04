// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Collections.Generic;

namespace RcloneMountManager
{
    /// <summary>French translation of every UI string. Mirrors DefaultStrings.cs key-for-key.</summary>
    public static class FrenchStrings
    {
        public static Dictionary<string, string> Build()
        {
            return new Dictionary<string, string>
            {
                { "_meta.language_name", "Français" },

                { "common.ok", "OK" },
                { "common.cancel", "Annuler" },
                { "common.error", "Erreur" },
                { "common.missingdata", "Données manquantes" },
                { "common.invaliddata", "Données invalides" },
                { "common.yes", "Oui" },
                { "common.no", "Non" },
                { "common.filter.zip", "Fichiers zip (*.zip)|*.zip" },
                { "common.close", "Fermer" },

                { "mainform.title", "Gestionnaire de montages rclone" },
                { "mainform.menu.file", "Fichier" },
                { "mainform.menu.import", "Importer..." },
                { "mainform.menu.export", "Exporter..." },
                { "mainform.menu.rclonepath", "Chemin de rclone.exe..." },
                { "mainform.menu.dependencies", "Vérifier les composants (rclone/WinFsp)..." },
                { "mainform.menu.exit", "Quitter" },
                { "mainform.menu.about", "À propos" },
                { "mainform.menu.view", "Affichage" },
                { "mainform.menu.columns", "Colonnes" },
                { "mainform.menu.language", "Langue" },

                { "mainform.column.name", "Nom" },
                { "mainform.column.remote", "Remote" },
                { "mainform.column.type", "Type" },
                { "mainform.column.mountpoint", "Point de montage" },
                { "mainform.column.status", "Dernière action" },
                { "mainform.column.running", "Monté" },

                { "mainform.button.new", "Nouveau" },
                { "mainform.button.mount", "Monter" },
                { "mainform.button.unmount", "Démonter" },
                { "mainform.button.edit", "Modifier" },
                { "mainform.button.delete", "Supprimer" },
                { "mainform.button.openpath", "Ouvrir le chemin" },
                { "mainform.button.rclonegui", "Config. navigateur" },
                { "mainform.button.unmountall", "Tout démonter" },
                { "mainform.unmountall.confirm", "{0} processus rclone actifs vont être arrêtés, quel que soit le montage auquel ils appartiennent. Continuer ?" },
                { "mainform.unmountall.none", "Aucun processus rclone actif pour le moment." },
                { "mainform.rclonegui.failed", "Impossible de démarrer rclone gui :\n{0}" },

                { "mainform.status.unconfigured", "Non configuré" },
                { "mainform.status.active", "Actif" },
                { "mainform.status.inactive", "Inactif" },
                { "mainform.status.remotemissing", "Remote introuvable dans rclone" },

                { "mainform.error.readremotes", "Impossible de lire les remotes depuis rclone :\n{0}\n\nVérifiez le chemin de rclone.exe depuis Fichier > Chemin de rclone.exe..." },

                { "mainform.delete.mountactive.title", "Montage actif" },
                { "mainform.delete.mountactive", "Démontez d'abord le disque : impossible de supprimer un montage actif." },
                { "mainform.delete.confirm.title", "Confirmer la suppression" },
                { "mainform.delete.confirm", "Supprimer \"{0}\" ?\n\nIl sera retiré à la fois de la liste de ce programme et de rclone (\"rclone config delete\") : vous ne pourrez plus le monter tant que vous ne l'aurez pas reconfiguré entièrement. Les fichiers dans le cloud ne sont pas touchés." },
                { "mainform.delete.rclonefailed", "La suppression depuis rclone a échoué :\n{0}" },

                { "mainform.openpath.failed", "Impossible d'ouvrir \"{0}\" :\n{1}" },

                { "mainform.mount.startfailed", "Impossible de démarrer le montage :\n{0}" },
                { "mainform.mount.failed.title", "Échec du montage" },
                { "mainform.mount.failed", "Le montage de \"{0}\" a échoué (rclone s'est arrêté, code {1}).\n\n{2}" },
                { "mainform.mount.nodetails", "Aucun détail disponible." },
                { "mainform.mount.timeout.title", "Échec du montage" },
                { "mainform.mount.timeout", "Le disque \"{0}\" n'est pas monté après {1} secondes. Vérifiez que le point de montage est correct et que les dossiers nécessaires existent, puis réessayez." },
                { "mainform.unmount.failed", "Impossible d'arrêter le processus de montage :\n{0}" },

                { "mainform.export.title", "Exporter la configuration" },
                { "mainform.export.message", "Le fichier contiendra aussi les identifiants des montages (mots de passe/clés, jetons OAuth), protégés par le mot de passe que vous définissez ici. Choisissez un mot de passe fort." },
                { "mainform.export.done", "Exportation terminée." },
                { "mainform.export.failed", "L'exportation a échoué :\n{0}" },

                { "mainform.import.title", "Importer la configuration" },
                { "mainform.import.confirm", "L'importation remplacera à la fois la liste des montages de ce programme et le fichier de configuration rclone dédié ({0}) : le contenu actuel sera remplacé par celui de la sauvegarde, remotes compris.\n\nContinuer ?" },
                { "mainform.import.password.message", "Entrez le mot de passe du fichier à importer." },
                { "mainform.import.done", "Montages et configuration rclone importés." },
                { "mainform.import.done.noconfig", "Montages importés. La sauvegarde ne contenait pas de configuration rclone : celle en cours n'a pas été modifiée." },
                { "mainform.import.failed", "L'importation a échoué :\n{0}" },

                { "mainform.rclonepath.filter", "rclone.exe|rclone.exe|Tous les fichiers|*.*" },

                { "mainform.bootstrap.title", "Configuration rclone dédiée" },
                { "mainform.bootstrap.message", "Ce programme utilise un fichier de configuration rclone dédié (séparé de celui du système), afin de pouvoir l'exporter/importer comme sauvegarde.\n\nUn rclone.conf système a été trouvé avec des remotes déjà configurés :\n{0}\n\nVoulez-vous le copier comme point de départ ?" },
                { "mainform.bootstrap.copyfailed", "La copie a échoué :\n{0}" },

                { "mountedit.title.new", "Nouveau montage" },
                { "mountedit.title.edit", "Modifier le montage : {0}" },

                { "mountedit.group.rclone", "rclone" },
                { "mountedit.group.cloudtype", "Type de cloud et identifiants" },
                { "mountedit.group.mount", "Montage" },

                { "mountedit.field.remoteid", "Identifiant interne rclone" },
                { "mountedit.field.displayname", "Nom affiché" },
                { "mountedit.field.service", "Service" },
                { "mountedit.field.webdavurl", "URL WebDAV" },
                { "mountedit.field.vendor", "Fournisseur" },
                { "mountedit.field.user", "Utilisateur" },
                { "mountedit.field.password", "Mot de passe" },
                { "mountedit.field.host", "Hôte" },
                { "mountedit.field.port", "Port" },
                { "mountedit.field.provider", "Fournisseur" },
                { "mountedit.field.accesskey", "Access Key ID" },
                { "mountedit.field.secretkey", "Secret Access Key" },
                { "mountedit.field.endpoint", "Endpoint (non-AWS)" },
                { "mountedit.field.region", "Région" },
                { "mountedit.field.notes", "Notes" },

                { "mountedit.cloud.drive", "Google Drive (OAuth)" },
                { "mountedit.cloud.onedrive", "Microsoft OneDrive (OAuth)" },
                { "mountedit.cloud.dropbox", "Dropbox (OAuth)" },
                { "mountedit.cloud.webdav", "WebDAV / Nextcloud / ownCloud" },
                { "mountedit.cloud.sftp", "SFTP" },
                { "mountedit.cloud.ftp", "FTP" },
                { "mountedit.cloud.s3", "S3 / stockage compatible S3" },

                { "mountedit.oauth.hint", "Authentification OAuth : cliquer sur \"Se connecter\" ouvre une fenêtre rclone qui mène à la connexion dans le navigateur." },
                { "mountedit.ftp.explicittls", "Utiliser FTPS (TLS explicite)" },
                { "mountedit.ftp.nocheckcert", "Ne pas vérifier le certificat du serveur" },

                { "mountedit.button.configure", "Configurer dans rclone" },
                { "mountedit.button.login", "Se connecter (ouvre le navigateur)" },
                { "mountedit.button.advancedparams", "Paramètres avancés..." },

                { "mountedit.mount.driveletter", "Lettre de lecteur" },
                { "mountedit.mount.folder", "Dossier NTFS" },
                { "mountedit.warning.driveinuse", "⚠ Ce disque est déjà monté actuellement" },
                { "mountedit.warning.folderexists", "⚠ Le chemin choisi existe déjà" },
                { "mountedit.mount.networkmode", "Afficher comme lecteur réseau dans l'Explorateur de fichiers (--network-mode)" },
                { "mountedit.mount.autostart", "Démarrer automatiquement à la connexion" },

                { "mountedit.remote.alreadyconfigured", "Remote déjà configuré dans rclone." },
                { "mountedit.remote.alreadyconfigured.type", "Remote déjà configuré dans rclone (type : {0})." },
                { "mountedit.remote.willusesame", "Remote déjà présent dans rclone : les identifiants existants seront utilisés." },
                { "mountedit.remote.configured", "✓ Remote configuré dans rclone." },
                { "mountedit.remote.notcreated", "Le remote ne semble pas avoir été créé : réessayez ou vérifiez les données saisies." },

                { "mountedit.error.needname", "Indiquez l'identifiant interne du remote avant de le configurer." },
                { "mountedit.error.invalidname", "Identifiant interne rclone invalide : {0}" },
                { "mountedit.error.configurefailed", "La configuration a échoué :\n{0}" },
                { "mountedit.error.selectname", "Sélectionnez ou saisissez l'identifiant interne du remote rclone." },
                { "mountedit.error.configurefirst", "Configurez d'abord le remote dans rclone avec le bouton prévu à cet effet." },
                { "mountedit.error.needmountpoint", "Indiquez le point de montage." },

                { "advparams.title", "Paramètres avancés" },
                { "advparams.field.preset", "Préréglage des paramètres" },
                { "advparams.field.vfsmode", "Mode de cache VFS" },
                { "advparams.field.buffersize", "Taille du buffer (--buffer-size)" },
                { "advparams.field.directio", "E/S directes (--direct-io)" },
                { "advparams.field.chunksize", "Taille des blocs de lecture (--vfs-read-chunk-size)" },
                { "advparams.field.chunksizelimit", "Limite de taille des blocs (--vfs-read-chunk-size-limit)" },
                { "advparams.field.cachemaxsize", "Taille max. du cache (--vfs-cache-max-size)" },
                { "advparams.field.cachemaxage", "Âge max. du cache (--vfs-cache-max-age)" },
                { "advparams.field.extraargs", "Paramètres supplémentaires" },

                { "advparams.button.save", "Enregistrer" },
                { "advparams.button.saveas", "Enregistrer sous..." },
                { "advparams.button.delete", "Supprimer" },

                { "advparams.presets.title", "Préréglages" },
                { "advparams.saved", "Préréglage \"{0}\" enregistré." },
                { "advparams.saveas.title", "Enregistrer sous" },
                { "advparams.saveas.message", "Nom du nouveau préréglage :" },
                { "advparams.duplicatename.title", "Nom déjà utilisé" },
                { "advparams.duplicatename", "Un préréglage portant ce nom existe déjà." },
                { "advparams.lastone", "Vous ne pouvez pas supprimer le dernier préréglage restant." },
                { "advparams.delete.confirm.title", "Confirmer la suppression" },
                { "advparams.delete.confirm", "Supprimer le préréglage \"{0}\" ?" },

                { "passwordprompt.password", "Mot de passe" },
                { "passwordprompt.confirm", "Confirmer le mot de passe" },
                { "passwordprompt.error.empty", "Saisissez un mot de passe." },
                { "passwordprompt.error.mismatch", "Les deux mots de passe ne correspondent pas." },
                { "textprompt.error.empty", "Saisissez une valeur." },

                { "dependencies.title", "Composants supplémentaires" },
                { "dependencies.alreadyok", "rclone et WinFsp sont tous deux présents et fonctionnels." },
                { "dependencies.explain.title", "Composants supplémentaires requis" },
                { "dependencies.explain.intro", "Pour fonctionner correctement, cette interface a besoin de deux composants logiciels :" },
                { "dependencies.explain.rclone", "1. rclone (licence MIT) – Gère la connexion et la synchronisation avec les services cloud." },
                { "dependencies.explain.rclone.already", "1. rclone (licence MIT) – déjà présent sur ce PC : il ne sera pas retéléchargé." },
                { "dependencies.explain.winfsp", "2. WinFsp (licence GPLv3/FLOSS) – Permet de monter les disques cloud directement dans l'Explorateur Windows." },
                { "dependencies.explain.winfsp.already", "2. WinFsp (licence GPLv3/FLOSS) – déjà installé sur ce PC : il ne sera pas réinstallé." },
                { "dependencies.explain.footer", "En cliquant sur \"Continuer\", l'application téléchargera rclone et lancera l'installateur officiel de WinFsp." },
                { "dependencies.explain.footer.rcloneonly", "En cliquant sur \"Continuer\", l'application téléchargera uniquement rclone (WinFsp est déjà installé)." },
                { "dependencies.explain.footer.winfsponly", "En cliquant sur \"Continuer\", l'application lancera uniquement l'installateur officiel de WinFsp (rclone est déjà présent)." },
                { "dependencies.explain.continue", "Continuer" },

                { "dependencies.progress.title", "Installation des composants" },
                { "dependencies.progress.starting", "Préparation..." },
                { "dependencies.progress.rclone", "Téléchargement de rclone en cours..." },
                { "dependencies.progress.winfsp", "Téléchargement de WinFsp en cours..." },
                { "dependencies.progress.winfsp.running", "Démarrage de l'installateur WinFsp..." },

                { "dependencies.rclone.exemissing", "rclone.exe introuvable dans le zip téléchargé." },
                { "dependencies.installfailed", "L'installation a échoué :\n{0}" },
                { "dependencies.installdone", "Installation terminée." },

                { "about.title", "À propos" },
                { "about.program", "Rclone Mount Manager" },
                { "about.credits", "Matteo Trasi - ABC Corsi - 2026" },
                { "about.button.license", "Lire la licence..." },

                { "license.title", "Licence" },
                { "license.notfound", "LICENSE.txt introuvable à côté du programme." },
                { "license.loaderror", "Impossible de lire la licence :\n{0}" },
                { "license.button.rclone", "Site officiel de rclone" },
                { "license.button.winfsp", "Site officiel de WinFsp" },

                { "language.restart.title", "Langue" },
                { "language.restart.message", "Le programme va redémarrer pour appliquer la nouvelle langue." },

                { "mount.createfolder.title", "Dossier manquant" },
                { "mount.createfolder.message", "Le dossier au-dessus du point de montage n'existe pas :\n{0}\n\nVoulez-vous le créer ?" },
                { "mount.createfolder.create", "Créer" },
                { "mount.createfolder.ignore", "Ignorer" },
                { "mount.createfolder.failed", "Impossible de créer le dossier :\n{0}" },
            };
        }
    }
}
