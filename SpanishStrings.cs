// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Collections.Generic;

namespace RcloneMountManager
{
    /// <summary>Spanish translation of every UI string. Mirrors DefaultStrings.cs key-for-key.</summary>
    public static class SpanishStrings
    {
        public static Dictionary<string, string> Build()
        {
            return new Dictionary<string, string>
            {
                { "_meta.language_name", "Español" },

                { "common.ok", "Aceptar" },
                { "common.cancel", "Cancelar" },
                { "common.error", "Error" },
                { "common.missingdata", "Faltan datos" },
                { "common.invaliddata", "Datos no válidos" },
                { "common.yes", "Sí" },
                { "common.no", "No" },
                { "common.filter.zip", "Archivos zip (*.zip)|*.zip" },
                { "common.close", "Cerrar" },

                { "mainform.title", "Gestor de montajes rclone" },
                { "mainform.menu.file", "Archivo" },
                { "mainform.menu.import", "Importar..." },
                { "mainform.menu.export", "Exportar..." },
                { "mainform.menu.rclonepath", "Ruta de rclone.exe..." },
                { "mainform.menu.dependencies", "Comprobar componentes (rclone/WinFsp)..." },
                { "mainform.menu.exit", "Salir" },
                { "mainform.menu.about", "Acerca de" },
                { "mainform.menu.view", "Ver" },
                { "mainform.menu.columns", "Columnas" },
                { "mainform.menu.language", "Idioma" },

                { "mainform.column.name", "Nombre" },
                { "mainform.column.remote", "Remote" },
                { "mainform.column.type", "Tipo" },
                { "mainform.column.mountpoint", "Punto de montaje" },
                { "mainform.column.status", "Última acción" },
                { "mainform.column.running", "Montado" },

                { "mainform.button.new", "Nuevo" },
                { "mainform.button.mount", "Montar" },
                { "mainform.button.unmount", "Desmontar" },
                { "mainform.button.edit", "Editar" },
                { "mainform.button.delete", "Eliminar" },
                { "mainform.button.openpath", "Abrir ruta" },
                { "mainform.button.rclonegui", "Config. navegador" },
                { "mainform.button.unmountall", "Desmontar todo" },
                { "mainform.unmountall.confirm", "Se terminarán {0} procesos rclone activos, sin importar a qué montaje pertenezcan. ¿Continuar?" },
                { "mainform.unmountall.none", "No hay procesos rclone activos en este momento." },
                { "mainform.rclonegui.failed", "No se pudo iniciar rclone gui:\n{0}" },

                { "mainform.status.unconfigured", "No configurado" },
                { "mainform.status.active", "Activo" },
                { "mainform.status.inactive", "Inactivo" },
                { "mainform.status.remotemissing", "Remote no encontrado en rclone" },

                { "mainform.error.readremotes", "No se pudieron leer los remotes de rclone:\n{0}\n\nComprueba la ruta de rclone.exe desde Archivo > Ruta de rclone.exe..." },

                { "mainform.delete.mountactive.title", "Montaje activo" },
                { "mainform.delete.mountactive", "Desmonta primero la unidad: no puedes eliminar un montaje activo." },
                { "mainform.delete.confirm.title", "Confirmar eliminación" },
                { "mainform.delete.confirm", "¿Eliminar \"{0}\"?\n\nSe eliminará tanto de la lista de este programa como de rclone (\"rclone config delete\"): no podrás volver a montarlo hasta que lo reconfigures desde cero. Los archivos en la nube no se ven afectados." },
                { "mainform.delete.rclonefailed", "La eliminación desde rclone falló:\n{0}" },

                { "mainform.openpath.failed", "No se pudo abrir \"{0}\":\n{1}" },

                { "mainform.mount.startfailed", "No se pudo iniciar el montaje:\n{0}" },
                { "mainform.mount.failed.title", "Error al montar" },
                { "mainform.mount.failed", "El montaje de \"{0}\" falló (rclone se cerró, código {1}).\n\n{2}" },
                { "mainform.mount.nodetails", "No hay detalles disponibles." },
                { "mainform.mount.timeout.title", "Error al montar" },
                { "mainform.mount.timeout", "La unidad \"{0}\" no está montada después de {1} segundos. Comprueba que el punto de montaje sea correcto y que existan las carpetas necesarias, luego vuelve a intentarlo." },
                { "mainform.unmount.failed", "No se pudo detener el proceso de montaje:\n{0}" },

                { "mainform.export.title", "Exportar configuración" },
                { "mainform.export.message", "El archivo también contendrá las credenciales de los montajes (contraseñas/claves, tokens OAuth), protegidas con la contraseña que definas aquí. Elige una contraseña segura." },
                { "mainform.export.done", "Exportación completada." },
                { "mainform.export.failed", "La exportación falló:\n{0}" },

                { "mainform.import.title", "Importar configuración" },
                { "mainform.import.confirm", "La importación sobrescribirá tanto la lista de montajes de este programa como el archivo de configuración de rclone dedicado ({0}): el contenido actual se reemplazará por el de la copia de seguridad, remotes incluidos.\n\n¿Continuar?" },
                { "mainform.import.password.message", "Introduce la contraseña del archivo a importar." },
                { "mainform.import.done", "Montajes y configuración de rclone importados." },
                { "mainform.import.done.noconfig", "Montajes importados. La copia de seguridad no contenía una configuración de rclone: la actual no se ha modificado." },
                { "mainform.import.failed", "La importación falló:\n{0}" },

                { "mainform.rclonepath.filter", "rclone.exe|rclone.exe|Todos los archivos|*.*" },

                { "mainform.bootstrap.title", "Configuración de rclone dedicada" },
                { "mainform.bootstrap.message", "Este programa usa un archivo de configuración de rclone dedicado (separado del del sistema), para poder exportarlo/importarlo como copia de seguridad.\n\nSe encontró un rclone.conf del sistema con remotes ya configurados:\n{0}\n\n¿Quieres copiarlo como punto de partida?" },
                { "mainform.bootstrap.copyfailed", "La copia falló:\n{0}" },

                { "mountedit.title.new", "Nuevo montaje" },
                { "mountedit.title.edit", "Editar montaje: {0}" },

                { "mountedit.group.rclone", "rclone" },
                { "mountedit.group.cloudtype", "Tipo de nube y credenciales" },
                { "mountedit.group.mount", "Montaje" },

                { "mountedit.field.remoteid", "id interno de rclone" },
                { "mountedit.field.displayname", "Nombre mostrado" },
                { "mountedit.field.service", "Servicio" },
                { "mountedit.field.webdavurl", "URL de WebDAV" },
                { "mountedit.field.vendor", "Proveedor" },
                { "mountedit.field.user", "Usuario" },
                { "mountedit.field.password", "Contraseña" },
                { "mountedit.field.host", "Host" },
                { "mountedit.field.port", "Puerto" },
                { "mountedit.field.provider", "Proveedor" },
                { "mountedit.field.accesskey", "Access Key ID" },
                { "mountedit.field.secretkey", "Secret Access Key" },
                { "mountedit.field.endpoint", "Endpoint (no AWS)" },
                { "mountedit.field.region", "Región" },
                { "mountedit.field.notes", "Notas" },

                { "mountedit.cloud.drive", "Google Drive (OAuth)" },
                { "mountedit.cloud.onedrive", "Microsoft OneDrive (OAuth)" },
                { "mountedit.cloud.dropbox", "Dropbox (OAuth)" },
                { "mountedit.cloud.webdav", "WebDAV / Nextcloud / ownCloud" },
                { "mountedit.cloud.sftp", "SFTP" },
                { "mountedit.cloud.ftp", "FTP" },
                { "mountedit.cloud.s3", "S3 / almacenamiento compatible con S3" },

                { "mountedit.oauth.hint", "Autenticación OAuth: al hacer clic en \"Iniciar sesión\" se abre una ventana de rclone que lleva al inicio de sesión en el navegador." },
                { "mountedit.ftp.explicittls", "Usar FTPS (TLS explícito)" },
                { "mountedit.ftp.nocheckcert", "No verificar el certificado del servidor" },

                { "mountedit.button.configure", "Configurar en rclone" },
                { "mountedit.button.login", "Iniciar sesión (abre el navegador)" },
                { "mountedit.button.advancedparams", "Parámetros avanzados..." },

                { "mountedit.mount.driveletter", "Letra de unidad" },
                { "mountedit.mount.folder", "Carpeta NTFS" },
                { "mountedit.warning.driveinuse", "⚠ Esta unidad ya está montada actualmente" },
                { "mountedit.warning.folderexists", "⚠ La ruta elegida ya existe" },
                { "mountedit.mount.networkmode", "Mostrar como unidad de red en el Explorador de archivos (--network-mode)" },
                { "mountedit.mount.autostart", "Iniciar automáticamente al iniciar sesión" },

                { "mountedit.remote.alreadyconfigured", "Remote ya configurado en rclone." },
                { "mountedit.remote.alreadyconfigured.type", "Remote ya configurado en rclone (tipo: {0})." },
                { "mountedit.remote.willusesame", "Remote ya presente en rclone: se usarán las credenciales existentes." },
                { "mountedit.remote.configured", "✓ Remote configurado en rclone." },
                { "mountedit.remote.notcreated", "El remote no parece haberse creado: vuelve a intentarlo o comprueba los datos introducidos." },

                { "mountedit.error.needname", "Indica el id interno del remote antes de configurarlo." },
                { "mountedit.error.invalidname", "Id interno de rclone no válido: {0}" },
                { "mountedit.error.configurefailed", "La configuración falló:\n{0}" },
                { "mountedit.error.selectname", "Selecciona o escribe el id interno del remote de rclone." },
                { "mountedit.error.configurefirst", "Configura primero el remote en rclone con el botón correspondiente." },
                { "mountedit.error.needmountpoint", "Indica el punto de montaje." },

                { "advparams.title", "Parámetros avanzados" },
                { "advparams.field.preset", "Preajuste de parámetros" },
                { "advparams.field.vfsmode", "Modo de caché VFS" },
                { "advparams.field.buffersize", "Tamaño del búfer (--buffer-size)" },
                { "advparams.field.directio", "E/S directa (--direct-io)" },
                { "advparams.field.chunksize", "Tamaño de bloque de lectura (--vfs-read-chunk-size)" },
                { "advparams.field.chunksizelimit", "Límite de tamaño de bloque (--vfs-read-chunk-size-limit)" },
                { "advparams.field.cachemaxsize", "Tamaño máx. de caché (--vfs-cache-max-size)" },
                { "advparams.field.cachemaxage", "Antigüedad máx. de caché (--vfs-cache-max-age)" },
                { "advparams.field.extraargs", "Parámetros adicionales" },

                { "advparams.button.save", "Guardar" },
                { "advparams.button.saveas", "Guardar como..." },
                { "advparams.button.delete", "Eliminar" },

                { "advparams.presets.title", "Preajustes" },
                { "advparams.saved", "Preajuste \"{0}\" guardado." },
                { "advparams.saveas.title", "Guardar como" },
                { "advparams.saveas.message", "Nombre del nuevo preajuste:" },
                { "advparams.duplicatename.title", "Nombre duplicado" },
                { "advparams.duplicatename", "Ya existe un preajuste con este nombre." },
                { "advparams.lastone", "No puedes eliminar el último preajuste restante." },
                { "advparams.delete.confirm.title", "Confirmar eliminación" },
                { "advparams.delete.confirm", "¿Eliminar el preajuste \"{0}\"?" },

                { "passwordprompt.password", "Contraseña" },
                { "passwordprompt.confirm", "Confirmar contraseña" },
                { "passwordprompt.error.empty", "Introduce una contraseña." },
                { "passwordprompt.error.mismatch", "Las dos contraseñas no coinciden." },
                { "textprompt.error.empty", "Introduce un valor." },

                { "dependencies.title", "Componentes adicionales" },
                { "dependencies.alreadyok", "rclone y WinFsp están presentes y funcionando." },
                { "dependencies.explain.title", "Componentes adicionales necesarios" },
                { "dependencies.explain.intro", "Para funcionar correctamente, esta interfaz necesita dos componentes de software:" },
                { "dependencies.explain.rclone", "1. rclone (licencia MIT) – Gestiona la conexión y sincronización con los servicios en la nube." },
                { "dependencies.explain.rclone.already", "1. rclone (licencia MIT) – ya presente en este PC: no se volverá a descargar." },
                { "dependencies.explain.winfsp", "2. WinFsp (licencia GPLv3/FLOSS) – Permite montar discos en la nube directamente en el Explorador de Windows." },
                { "dependencies.explain.winfsp.already", "2. WinFsp (licencia GPLv3/FLOSS) – ya instalado en este PC: no se reinstalará." },
                { "dependencies.explain.footer", "Al hacer clic en \"Continuar\", la aplicación descargará rclone e iniciará el instalador oficial de WinFsp." },
                { "dependencies.explain.footer.rcloneonly", "Al hacer clic en \"Continuar\", la aplicación descargará solo rclone (WinFsp ya está instalado)." },
                { "dependencies.explain.footer.winfsponly", "Al hacer clic en \"Continuar\", la aplicación iniciará solo el instalador oficial de WinFsp (rclone ya está presente)." },
                { "dependencies.explain.continue", "Continuar" },

                { "dependencies.progress.title", "Instalando componentes" },
                { "dependencies.progress.starting", "Preparando..." },
                { "dependencies.progress.rclone", "Descargando rclone..." },
                { "dependencies.progress.winfsp", "Descargando WinFsp..." },
                { "dependencies.progress.winfsp.running", "Iniciando el instalador de WinFsp..." },

                { "dependencies.rclone.exemissing", "No se encontró rclone.exe en el zip descargado." },
                { "dependencies.installfailed", "La instalación falló:\n{0}" },
                { "dependencies.installdone", "Instalación completada." },

                { "about.title", "Acerca de" },
                { "about.program", "Rclone Mount Manager" },
                { "about.credits", "Matteo Trasi - ABC Corsi - 2026" },
                { "about.button.license", "Leer la licencia..." },

                { "license.title", "Licencia" },
                { "license.notfound", "No se encontró LICENSE.txt junto al programa." },
                { "license.loaderror", "No se pudo leer la licencia:\n{0}" },
                { "license.button.rclone", "Sitio web oficial de rclone" },
                { "license.button.winfsp", "Sitio web oficial de WinFsp" },

                { "language.restart.title", "Idioma" },
                { "language.restart.message", "El programa se reiniciará para aplicar el nuevo idioma." },

                { "mount.createfolder.title", "Carpeta faltante" },
                { "mount.createfolder.message", "La carpeta superior al punto de montaje no existe:\n{0}\n\n¿Quieres crearla?" },
                { "mount.createfolder.create", "Crear" },
                { "mount.createfolder.ignore", "Ignorar" },
                { "mount.createfolder.failed", "No se pudo crear la carpeta:\n{0}" },
            };
        }
    }
}
