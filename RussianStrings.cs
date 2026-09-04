// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Collections.Generic;

namespace RcloneMountManager
{
    /// <summary>Russian translation of every UI string. Mirrors DefaultStrings.cs key-for-key.</summary>
    public static class RussianStrings
    {
        public static Dictionary<string, string> Build()
        {
            return new Dictionary<string, string>
            {
                { "_meta.language_name", "Русский" },

                { "common.ok", "ОК" },
                { "common.cancel", "Отмена" },
                { "common.error", "Ошибка" },
                { "common.missingdata", "Недостаточно данных" },
                { "common.invaliddata", "Неверные данные" },
                { "common.yes", "Да" },
                { "common.no", "Нет" },
                { "common.filter.zip", "Zip-файлы (*.zip)|*.zip" },
                { "common.close", "Закрыть" },

                { "mainform.title", "Менеджер монтирования rclone" },
                { "mainform.menu.file", "Файл" },
                { "mainform.menu.import", "Импорт..." },
                { "mainform.menu.export", "Экспорт..." },
                { "mainform.menu.rclonepath", "Путь к rclone.exe..." },
                { "mainform.menu.dependencies", "Проверить компоненты (rclone/WinFsp)..." },
                { "mainform.menu.exit", "Выход" },
                { "mainform.menu.about", "О программе" },
                { "mainform.menu.view", "Вид" },
                { "mainform.menu.columns", "Столбцы" },
                { "mainform.menu.language", "Язык" },

                { "mainform.column.name", "Имя" },
                { "mainform.column.remote", "Remote" },
                { "mainform.column.type", "Тип" },
                { "mainform.column.mountpoint", "Точка монтирования" },
                { "mainform.column.status", "Последнее действие" },
                { "mainform.column.running", "Смонтирован" },

                { "mainform.button.new", "Новый" },
                { "mainform.button.mount", "Смонтировать" },
                { "mainform.button.unmount", "Отмонтировать" },
                { "mainform.button.edit", "Изменить" },
                { "mainform.button.delete", "Удалить" },
                { "mainform.button.openpath", "Открыть путь" },
                { "mainform.button.rclonegui", "Веб-настройка" },
                { "mainform.button.unmountall", "Отключить все" },
                { "mainform.unmountall.confirm", "Будет завершено {0} активных процессов rclone, независимо от того, к какому монтированию они относятся. Продолжить?" },
                { "mainform.unmountall.none", "В данный момент нет активных процессов rclone." },
                { "mainform.rclonegui.failed", "Не удалось запустить rclone gui:\n{0}" },

                { "mainform.status.unconfigured", "Не настроено" },
                { "mainform.status.active", "Активно" },
                { "mainform.status.inactive", "Неактивно" },
                { "mainform.status.remotemissing", "Remote не найден в rclone" },

                { "mainform.error.readremotes", "Не удалось прочитать remote из rclone:\n{0}\n\nПроверьте путь к rclone.exe в меню Файл > Путь к rclone.exe..." },

                { "mainform.delete.mountactive.title", "Монтирование активно" },
                { "mainform.delete.mountactive", "Сначала отмонтируйте диск: нельзя удалить активное монтирование." },
                { "mainform.delete.confirm.title", "Подтвердите удаление" },
                { "mainform.delete.confirm", "Удалить \"{0}\"?\n\nОн будет удалён как из списка этой программы, так и из rclone (\"rclone config delete\"): вы не сможете смонтировать его снова, пока не настроите заново. Файлы в облаке затронуты не будут." },
                { "mainform.delete.rclonefailed", "Удаление из rclone не удалось:\n{0}" },

                { "mainform.openpath.failed", "Не удалось открыть \"{0}\":\n{1}" },

                { "mainform.mount.startfailed", "Не удалось запустить монтирование:\n{0}" },
                { "mainform.mount.failed.title", "Ошибка монтирования" },
                { "mainform.mount.failed", "Монтирование \"{0}\" не удалось (rclone завершился, код {1}).\n\n{2}" },
                { "mainform.mount.nodetails", "Подробности недоступны." },
                { "mainform.mount.timeout.title", "Ошибка монтирования" },
                { "mainform.mount.timeout", "Диск \"{0}\" не смонтирован по истечении {1} секунд. Проверьте правильность точки монтирования и наличие необходимых папок, затем повторите попытку." },
                { "mainform.unmount.failed", "Не удалось завершить процесс монтирования:\n{0}" },

                { "mainform.export.title", "Экспорт конфигурации" },
                { "mainform.export.message", "Файл также будет содержать учётные данные монтирований (пароли/ключи, токены OAuth), защищённые паролем, который вы зададите здесь. Выберите надёжный пароль." },
                { "mainform.export.done", "Экспорт завершён." },
                { "mainform.export.failed", "Ошибка экспорта:\n{0}" },

                { "mainform.import.title", "Импорт конфигурации" },
                { "mainform.import.confirm", "Импорт заменит список монтирований этой программы и выделенный файл конфигурации rclone ({0}): текущее содержимое будет заменено содержимым резервной копии, включая remote.\n\nПродолжить?" },
                { "mainform.import.password.message", "Введите пароль импортируемого файла." },
                { "mainform.import.done", "Монтирования и конфигурация rclone импортированы." },
                { "mainform.import.done.noconfig", "Монтирования импортированы. Резервная копия не содержала конфигурации rclone: текущая осталась без изменений." },
                { "mainform.import.failed", "Ошибка импорта:\n{0}" },

                { "mainform.rclonepath.filter", "rclone.exe|rclone.exe|Все файлы|*.*" },

                { "mainform.bootstrap.title", "Отдельная конфигурация rclone" },
                { "mainform.bootstrap.message", "Эта программа использует отдельный файл конфигурации rclone (отличный от системного), чтобы его можно было экспортировать/импортировать как резервную копию.\n\nНайден системный rclone.conf с уже настроенными remote:\n{0}\n\nСкопировать его как отправную точку?" },
                { "mainform.bootstrap.copyfailed", "Копирование не удалось:\n{0}" },

                { "mountedit.title.new", "Новое монтирование" },
                { "mountedit.title.edit", "Изменить монтирование: {0}" },

                { "mountedit.group.rclone", "rclone" },
                { "mountedit.group.cloudtype", "Тип облака и учётные данные" },
                { "mountedit.group.mount", "Монтирование" },

                { "mountedit.field.remoteid", "Внутренний id rclone" },
                { "mountedit.field.displayname", "Отображаемое имя" },
                { "mountedit.field.service", "Служба" },
                { "mountedit.field.webdavurl", "URL WebDAV" },
                { "mountedit.field.vendor", "Провайдер" },
                { "mountedit.field.user", "Пользователь" },
                { "mountedit.field.password", "Пароль" },
                { "mountedit.field.host", "Хост" },
                { "mountedit.field.port", "Порт" },
                { "mountedit.field.provider", "Провайдер" },
                { "mountedit.field.accesskey", "Access Key ID" },
                { "mountedit.field.secretkey", "Secret Access Key" },
                { "mountedit.field.endpoint", "Endpoint (не-AWS)" },
                { "mountedit.field.region", "Регион" },
                { "mountedit.field.notes", "Примечания" },

                { "mountedit.cloud.drive", "Google Drive (OAuth)" },
                { "mountedit.cloud.onedrive", "Microsoft OneDrive (OAuth)" },
                { "mountedit.cloud.dropbox", "Dropbox (OAuth)" },
                { "mountedit.cloud.webdav", "WebDAV / Nextcloud / ownCloud" },
                { "mountedit.cloud.sftp", "SFTP" },
                { "mountedit.cloud.ftp", "FTP" },
                { "mountedit.cloud.s3", "S3 / S3-совместимое хранилище" },

                { "mountedit.oauth.hint", "Аутентификация OAuth: нажатие \"Войти\" открывает окно rclone, ведущее к входу в браузере." },
                { "mountedit.ftp.explicittls", "Использовать FTPS (явный TLS)" },
                { "mountedit.ftp.nocheckcert", "Не проверять сертификат сервера" },

                { "mountedit.button.configure", "Настроить в rclone" },
                { "mountedit.button.login", "Войти (откроется браузер)" },
                { "mountedit.button.advancedparams", "Дополнительные параметры..." },

                { "mountedit.mount.driveletter", "Буква диска" },
                { "mountedit.mount.folder", "Папка NTFS" },
                { "mountedit.warning.driveinuse", "⚠ Этот диск сейчас уже подключён" },
                { "mountedit.warning.folderexists", "⚠ Выбранный путь уже существует" },
                { "mountedit.mount.networkmode", "Показывать как сетевой диск в проводнике (--network-mode)" },
                { "mountedit.mount.autostart", "Запускать автоматически при входе в систему" },

                { "mountedit.remote.alreadyconfigured", "Remote уже настроен в rclone." },
                { "mountedit.remote.alreadyconfigured.type", "Remote уже настроен в rclone (тип: {0})." },
                { "mountedit.remote.willusesame", "Remote уже присутствует в rclone: будут использованы существующие учётные данные." },
                { "mountedit.remote.configured", "✓ Remote настроен в rclone." },
                { "mountedit.remote.notcreated", "Похоже, remote не был создан: повторите попытку или проверьте введённые данные." },

                { "mountedit.error.needname", "Укажите внутренний id remote перед его настройкой." },
                { "mountedit.error.invalidname", "Недопустимый внутренний id rclone: {0}" },
                { "mountedit.error.configurefailed", "Ошибка настройки:\n{0}" },
                { "mountedit.error.selectname", "Выберите или введите внутренний id remote rclone." },
                { "mountedit.error.configurefirst", "Сначала настройте remote в rclone с помощью соответствующей кнопки." },
                { "mountedit.error.needmountpoint", "Укажите точку монтирования." },

                { "advparams.title", "Дополнительные параметры" },
                { "advparams.field.preset", "Пресет параметров" },
                { "advparams.field.vfsmode", "Режим кэша VFS" },
                { "advparams.field.buffersize", "Размер буфера (--buffer-size)" },
                { "advparams.field.directio", "Прямой ввод-вывод (--direct-io)" },
                { "advparams.field.chunksize", "Размер блока чтения (--vfs-read-chunk-size)" },
                { "advparams.field.chunksizelimit", "Предел размера блока (--vfs-read-chunk-size-limit)" },
                { "advparams.field.cachemaxsize", "Макс. размер кэша (--vfs-cache-max-size)" },
                { "advparams.field.cachemaxage", "Макс. возраст кэша (--vfs-cache-max-age)" },
                { "advparams.field.extraargs", "Дополнительные параметры" },

                { "advparams.button.save", "Сохранить" },
                { "advparams.button.saveas", "Сохранить как..." },
                { "advparams.button.delete", "Удалить" },

                { "advparams.presets.title", "Пресеты" },
                { "advparams.saved", "Пресет \"{0}\" сохранён." },
                { "advparams.saveas.title", "Сохранить как" },
                { "advparams.saveas.message", "Имя нового пресета:" },
                { "advparams.duplicatename.title", "Имя уже занято" },
                { "advparams.duplicatename", "Пресет с таким именем уже существует." },
                { "advparams.lastone", "Нельзя удалить последний оставшийся пресет." },
                { "advparams.delete.confirm.title", "Подтвердите удаление" },
                { "advparams.delete.confirm", "Удалить пресет \"{0}\"?" },

                { "passwordprompt.password", "Пароль" },
                { "passwordprompt.confirm", "Подтвердите пароль" },
                { "passwordprompt.error.empty", "Введите пароль." },
                { "passwordprompt.error.mismatch", "Пароли не совпадают." },
                { "textprompt.error.empty", "Введите значение." },

                { "dependencies.title", "Дополнительные компоненты" },
                { "dependencies.alreadyok", "rclone и WinFsp присутствуют и работают." },
                { "dependencies.explain.title", "Требуются дополнительные компоненты" },
                { "dependencies.explain.intro", "Для корректной работы этому интерфейсу нужны два программных компонента:" },
                { "dependencies.explain.rclone", "1. rclone (лицензия MIT) — управляет подключением и синхронизацией с облачными сервисами." },
                { "dependencies.explain.rclone.already", "1. rclone (лицензия MIT) — уже установлен на этом ПК: повторная загрузка не потребуется." },
                { "dependencies.explain.winfsp", "2. WinFsp (лицензия GPLv3/FLOSS) — позволяет монтировать облачные диски прямо в проводнике Windows." },
                { "dependencies.explain.winfsp.already", "2. WinFsp (лицензия GPLv3/FLOSS) — уже установлен на этом ПК: переустановка не потребуется." },
                { "dependencies.explain.footer", "При нажатии \"Продолжить\" приложение загрузит rclone и запустит официальный установщик WinFsp." },
                { "dependencies.explain.footer.rcloneonly", "При нажатии \"Продолжить\" приложение загрузит только rclone (WinFsp уже установлен)." },
                { "dependencies.explain.footer.winfsponly", "При нажатии \"Продолжить\" приложение запустит только официальный установщик WinFsp (rclone уже присутствует)." },
                { "dependencies.explain.continue", "Продолжить" },

                { "dependencies.progress.title", "Установка компонентов" },
                { "dependencies.progress.starting", "Подготовка..." },
                { "dependencies.progress.rclone", "Загрузка rclone..." },
                { "dependencies.progress.winfsp", "Загрузка WinFsp..." },
                { "dependencies.progress.winfsp.running", "Запуск установщика WinFsp..." },

                { "dependencies.rclone.exemissing", "rclone.exe не найден в загруженном архиве." },
                { "dependencies.installfailed", "Ошибка установки:\n{0}" },
                { "dependencies.installdone", "Установка завершена." },

                { "about.title", "О программе" },
                { "about.program", "Rclone Mount Manager" },
                { "about.credits", "Matteo Trasi - ABC Corsi - 2026" },
                { "about.button.license", "Читать лицензию..." },

                { "license.title", "Лицензия" },
                { "license.notfound", "Файл LICENSE.txt не найден рядом с программой." },
                { "license.loaderror", "Не удалось прочитать лицензию:\n{0}" },
                { "license.button.rclone", "Официальный сайт rclone" },
                { "license.button.winfsp", "Официальный сайт WinFsp" },

                { "language.restart.title", "Язык" },
                { "language.restart.message", "Программа перезапустится, чтобы применить новый язык." },

                { "mount.createfolder.title", "Папка отсутствует" },
                { "mount.createfolder.message", "Папка выше точки монтирования не существует:\n{0}\n\nСоздать её?" },
                { "mount.createfolder.create", "Создать" },
                { "mount.createfolder.ignore", "Игнорировать" },
                { "mount.createfolder.failed", "Не удалось создать папку:\n{0}" },
            };
        }
    }
}
