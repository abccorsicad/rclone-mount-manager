// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Collections.Generic;

namespace RcloneMountManager
{
    /// <summary>
    /// English translation of every UI string, written to lang-en.json the
    /// first time that language is selected (or when new keys appear after
    /// an update). The only language module left as C# source: every other
    /// language now lives purely in its lang-&lt;code&gt;.json file (the sole
    /// source of truth for that language), with no matching .cs module —
    /// this one is kept as the sole built-in fallback (bootstrap a missing
    /// lang-xx.json, or fill in keys missing from an outdated one), and
    /// because the fixed-English first-run screens need it before any
    /// language has been chosen.
    /// </summary>
    public static class EnglishStrings
    {
        public static Dictionary<string, string> Build()
        {
            return new Dictionary<string, string>
            {
                { "_meta.language_name", "English" },

                // ---- common ----
                { "common.ok", "OK" },
                { "common.cancel", "Cancel" },
                { "common.error", "Error" },
                { "common.missingdata", "Missing data" },
                { "common.invaliddata", "Invalid data" },
                { "common.yes", "Yes" },
                { "common.no", "No" },
                { "common.filter.zip", "Zip files (*.zip)|*.zip" },
                { "common.close", "Close" },

                // ---- main window ----
                { "mainform.title", "Rclone Mount Manager" },
                { "mainform.menu.file", "File" },
                { "mainform.menu.import", "Import..." },
                { "mainform.menu.export", "Export..." },
                { "mainform.menu.rclonepath", "rclone.exe path..." },
                { "mainform.menu.dependencies", "Check components (rclone/WinFsp)..." },
                { "mainform.menu.exit", "Exit" },
                { "mainform.menu.about", "About" },
                { "mainform.menu.view", "View" },
                { "mainform.menu.columns", "Columns" },
                { "mainform.menu.language", "Language" },

                { "mainform.column.name", "Name" },
                { "mainform.column.remote", "Remote" },
                { "mainform.column.type", "Type" },
                { "mainform.column.mountpoint", "Mount point" },
                { "mainform.column.status", "Last action" },
                { "mainform.column.running", "Mounted" },
                { "mainform.column.transfers", "Pending transfers" },
                { "mainform.transfers.direct", "Direct transfer" },
                { "mainform.transfers.unresolved", "Not available" },

                { "mainform.button.new", "New" },
                { "mainform.button.mount", "Mount" },
                { "mainform.button.unmount", "Unmount" },
                { "mainform.button.edit", "Edit" },
                { "mainform.button.delete", "Delete" },
                { "mainform.button.openpath", "Open path" },
                { "mainform.button.rclonegui", "Browser Config" },
                { "mainform.button.unmountall", "Unmount All" },
                { "mainform.unmountall.confirm", "{0} active rclone processes will be terminated, regardless of which mount they belong to. Continue?" },
                { "mainform.unmountall.none", "No rclone processes are currently active." },
                { "mainform.button.transfers", "Active Transfers" },
                { "mainform.unmountall.pendingwarning", "Warning: active transfers will be suspended (resumed at next mount) and will remain corrupted in the cloud until completed — better to unmount one at a time." },
                { "transfers.title", "Transfers — {0}" },
                { "transfers.column.name", "File name" },
                { "transfers.column.size", "Size" },
                { "transfers.column.status", "Status" },
                { "transfers.column.tries", "Tries" },
                { "transfers.status.uploading", "Uploading" },
                { "transfers.status.waiting", "Waiting" },
                { "transfers.unavailable", "Could not reach rclone for this mount." },
                { "transfers.none", "No transfers in progress right now." },
                { "mainform.rclonegui.failed", "Could not start rclone gui:\n{0}" },

                { "mainform.status.unconfigured", "Not configured" },
                { "mainform.status.active", "Active" },
                { "mainform.status.inactive", "Inactive" },
                { "mainform.status.remotemissing", "Remote not found in rclone" },

                { "mainform.error.readremotes", "Could not read remotes from rclone:\n{0}\n\nCheck the rclone.exe path from File > rclone.exe path..." },

                { "mainform.delete.mountactive.title", "Mount active" },
                { "mainform.delete.mountactive", "Unmount the drive first: you can't delete an active mount." },
                { "mainform.delete.confirm.title", "Confirm deletion" },
                { "mainform.delete.confirm", "Delete \"{0}\"?\n\nIt will be removed both from this program's list and from rclone (\"rclone config delete\"): you won't be able to mount it again until you reconfigure it from scratch. Files in the cloud are not touched." },
                { "mainform.delete.rclonefailed", "Deletion from rclone failed:\n{0}" },

                { "mainform.openpath.failed", "Could not open \"{0}\":\n{1}" },

                { "mainform.mount.startfailed", "Could not start the mount:\n{0}" },
                { "mainform.mount.failed.title", "Mount failed" },
                { "mainform.mount.failed", "Mounting \"{0}\" failed (rclone exited, code {1}).\n\n{2}" },
                { "mainform.mount.presetmissing", "The preset \"{0}\" no longer exists. Edit the mount and choose another one." },
                { "mainform.mount.nodetails", "No details available." },
                { "mainform.mount.timeout", "The drive \"{0}\" isn't mounted after {1} seconds. Check that the mount point is correct and that the necessary folders exist, then try again." },
                { "mainform.unmount.failed", "Could not terminate the mount process:\n{0}" },
                { "mainform.unmount.pendingconfirm.title", "Pending transfers" },
                { "mainform.unmount.pendingconfirm", "{0} file(s) queued or uploading: if you unmount now, they will remain incomplete and corrupted on the cloud (the remote file will keep the correct name, but only partial content). Unmount anyway?" },
                { "mainform.cachecleanup.error.title", "Cache cleanup failed" },
                { "mainform.cachecleanup.error.intro", "Could not fully delete this mount's cache:" },
                { "mainform.cachecleanup.error.pathline", "{0}\n→ {1}" },
                { "mainform.cachecleanup.error.nopath", "rclone did not report a path for this cache (different version?)." },
                { "mainform.cachecleanup.error.unknown", "Unknown reason." },
                { "mainform.cachecleanup.retrysuccess", "Cleanup completed successfully." },

                { "mainform.export.title", "Export configuration" },
                { "mainform.export.message", "The file will also contain the mounts' credentials (passwords/keys, OAuth tokens), protected with the password you set here. Choose a strong password." },
                { "mainform.export.done", "Export completed." },
                { "mainform.export.failed", "Export failed:\n{0}" },

                { "mainform.import.title", "Import configuration" },
                { "mainform.import.confirm", "Importing will overwrite both this program's mount list and the dedicated rclone configuration file ({0}): current content will be replaced with the backup's, remotes included.\n\nContinue?" },
                { "mainform.import.password.message", "Enter the password of the file to import." },
                { "mainform.import.done", "Mounts and rclone configuration imported." },
                { "mainform.import.done.noconfig", "Mounts imported. The backup did not contain an rclone configuration: the current one was left untouched." },
                { "mainform.import.failed", "Import failed:\n{0}" },

                { "mainform.rclonepath.filter", "rclone.exe|rclone.exe|All files|*.*" },

                { "mainform.bootstrap.title", "Dedicated rclone configuration" },
                { "mainform.bootstrap.message", "This program uses a dedicated rclone configuration file (separate from the system one), so it can be exported/imported as a backup.\n\nA system rclone.conf was found with remotes already configured:\n{0}\n\nDo you want to copy it as a starting point?" },
                { "mainform.bootstrap.copyfailed", "Copy failed:\n{0}" },

                // ---- New/Edit mount window ----
                { "mountedit.title.new", "New mount" },
                { "mountedit.title.edit", "Edit mount: {0}" },

                { "mountedit.group.rclone", "rclone" },
                { "mountedit.group.cloudtype", "Cloud type and credentials" },
                { "mountedit.group.mount", "Mounting" },

                { "mountedit.field.remoteid", "rclone internal id" },
                { "mountedit.field.displayname", "Display name" },
                { "mountedit.field.service", "Service" },
                { "mountedit.field.webdavurl", "WebDAV URL" },
                { "mountedit.field.vendor", "Vendor" },
                { "mountedit.field.user", "User" },
                { "mountedit.field.password", "Password" },
                { "mountedit.field.host", "Host" },
                { "mountedit.field.port", "Port" },
                { "mountedit.field.provider", "Provider" },
                { "mountedit.field.accesskey", "Access Key ID" },
                { "mountedit.field.secretkey", "Secret Access Key" },
                { "mountedit.field.endpoint", "Endpoint (non-AWS)" },
                { "mountedit.field.region", "Region" },
                { "mountedit.field.notes", "Notes" },

                { "mountedit.cloud.drive", "Google Drive (OAuth)" },
                { "mountedit.cloud.onedrive", "Microsoft OneDrive (OAuth)" },
                { "mountedit.cloud.dropbox", "Dropbox (OAuth)" },
                { "mountedit.cloud.webdav", "WebDAV / Nextcloud / ownCloud" },
                { "mountedit.cloud.sftp", "SFTP" },
                { "mountedit.cloud.ftp", "FTP" },
                { "mountedit.cloud.s3", "S3 / S3-compatible storage" },

                { "mountedit.oauth.hint", "OAuth authentication: clicking \"Log in\" opens an rclone window that leads to login in the browser." },
                { "mountedit.ftp.explicittls", "Use FTPS (explicit TLS)" },
                { "mountedit.ftp.nocheckcert", "Don't verify the server certificate" },

                { "mountedit.button.configure", "Configure in rclone" },
                { "mountedit.button.login", "Log in (opens browser)" },

                { "mountedit.mount.driveletter", "Drive letter" },
                { "mountedit.mount.folder", "NTFS folder" },
                { "mountedit.warning.driveinuse", "⚠ This drive is currently already mounted" },
                { "mountedit.warning.folderexists", "⚠ The chosen path already exists" },
                { "mountedit.mount.networkmode", "Show as a network drive in File Explorer (--network-mode)" },
                { "mountedit.mount.autostart", "Start automatically at login" },
                { "mountedit.field.preset", "Preset" },
                { "mountedit.customoptions.notice", "Customized parameters (not from a preset)" },
                { "mountedit.button.personalizza", "Customize" },

                { "mountedit.remote.alreadyconfigured", "Remote already configured in rclone." },
                { "mountedit.remote.alreadyconfigured.type", "Remote already configured in rclone (type: {0})." },
                { "mountedit.remote.willusesame", "Remote already present in rclone: existing credentials will be used." },
                { "mountedit.remote.configured", "✓ Remote configured in rclone." },
                { "mountedit.remote.notcreated", "The remote doesn't appear to have been created: try again or check the entered data." },

                { "mountedit.error.needname", "Enter the remote's internal id before configuring it." },
                { "mountedit.error.invalidname", "Invalid rclone internal id: {0}" },
                { "mountedit.error.configurefailed", "Configuration failed:\n{0}" },
                { "mountedit.error.selectname", "Select or type the rclone remote's internal id." },
                { "mountedit.error.configurefirst", "Configure the remote in rclone first using the button provided." },
                { "mountedit.error.needmountpoint", "Enter the mount point." },

                // ---- Advanced parameters window ----
                { "advparams.title", "Advanced parameters" },
                { "advparams.grid.parameter", "Parameter" },
                { "advparams.grid.value", "Value" },

                { "advparams.button.saveas", "Save as..." },

                { "advparams.saveas.title", "Save as" },
                { "advparams.saveas.message", "Name of the new preset:" },
                { "advparams.duplicatename.title", "Duplicate name" },
                { "advparams.duplicatename", "A preset with this name already exists." },

                // ---- generic windows (password/text) ----
                { "passwordprompt.password", "Password" },
                { "passwordprompt.confirm", "Confirm password" },
                { "passwordprompt.error.empty", "Enter a password." },
                { "passwordprompt.error.mismatch", "The two passwords don't match." },
                { "textprompt.error.empty", "Enter a value." },

                // ---- dependency check/install ----
                { "dependencies.title", "Additional components" },
                { "dependencies.alreadyok", "rclone and WinFsp are both present and working." },
                { "dependencies.explain.title", "Additional components required" },
                { "dependencies.explain.intro", "To work correctly, this GUI needs two software components:" },
                { "dependencies.explain.rclone", "1. rclone (MIT License) – Handles the connection and synchronization with cloud services." },
                { "dependencies.explain.rclone.already", "1. rclone (MIT License) – already present on this PC: it won't be downloaded again." },
                { "dependencies.explain.winfsp", "2. WinFsp (GPLv3/FLOSS License) – Lets you mount cloud drives directly in Windows Explorer." },
                { "dependencies.explain.winfsp.already", "2. WinFsp (GPLv3/FLOSS License) – already installed on this PC: it won't be reinstalled." },
                { "dependencies.explain.footer", "Clicking \"Continue\" will download rclone and launch the official WinFsp installer." },
                { "dependencies.explain.footer.rcloneonly", "Clicking \"Continue\" will download only rclone (WinFsp is already installed)." },
                { "dependencies.explain.footer.winfsponly", "Clicking \"Continue\" will launch only the official WinFsp installer (rclone is already present)." },
                { "dependencies.explain.continue", "Continue" },

                { "dependencies.progress.title", "Installing components" },
                { "dependencies.progress.starting", "Preparing..." },
                { "dependencies.progress.rclone", "Downloading rclone..." },
                { "dependencies.progress.winfsp", "Downloading WinFsp..." },
                { "dependencies.progress.winfsp.running", "Starting the WinFsp installer..." },

                { "dependencies.rclone.exemissing", "rclone.exe not found in the downloaded zip." },
                { "dependencies.installfailed", "Installation failed:\n{0}" },
                { "dependencies.installdone", "Installation completed." },

                // ---- About / license ----
                { "about.title", "About" },
                { "about.program", "Rclone Mount Manager" },
                { "about.credits", "Matteo Trasi - ABC Corsi - 2026" },
                { "about.button.license", "Read the license..." },
                { "about.button.website", "Website" },
                { "about.version.label", "v{0}" },
                { "about.version.unavailable", "version not detected" },

                { "license.title", "License" },
                { "license.notfound", "License file not found: {0}" },
                { "license.loaderror", "Could not read the license:\n{0}" },

                // ---- language ----
                { "language.restart.title", "Language" },
                { "language.restart.message", "The program will restart to apply the new language." },

                // ---- missing mount folder creation ----
                { "mount.createfolder.title", "Missing folder" },
                { "mount.createfolder.message", "The folder above the mount point doesn't exist:\n{0}\n\nDo you want to create it?" },
                { "mount.createfolder.create", "Create" },
                { "mount.createfolder.ignore", "Ignore" },
                { "mount.createfolder.failed", "Could not create the folder:\n{0}" },
            };
        }
    }
}
