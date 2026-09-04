// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Collections.Generic;

namespace RcloneMountManager
{
    /// <summary>Simplified Chinese translation of every UI string. Mirrors DefaultStrings.cs key-for-key.</summary>
    public static class ChineseStrings
    {
        public static Dictionary<string, string> Build()
        {
            return new Dictionary<string, string>
            {
                { "_meta.language_name", "中文" },

                { "common.ok", "确定" },
                { "common.cancel", "取消" },
                { "common.error", "错误" },
                { "common.missingdata", "缺少数据" },
                { "common.invaliddata", "数据无效" },
                { "common.yes", "是" },
                { "common.no", "否" },
                { "common.filter.zip", "Zip 文件 (*.zip)|*.zip" },
                { "common.close", "关闭" },

                { "mainform.title", "Rclone 挂载管理器" },
                { "mainform.menu.file", "文件" },
                { "mainform.menu.import", "导入..." },
                { "mainform.menu.export", "导出..." },
                { "mainform.menu.rclonepath", "rclone.exe 路径..." },
                { "mainform.menu.dependencies", "检查组件（rclone/WinFsp）..." },
                { "mainform.menu.exit", "退出" },
                { "mainform.menu.about", "关于" },
                { "mainform.menu.view", "查看" },
                { "mainform.menu.columns", "列" },
                { "mainform.menu.language", "语言" },

                { "mainform.column.name", "名称" },
                { "mainform.column.remote", "远程" },
                { "mainform.column.type", "类型" },
                { "mainform.column.mountpoint", "挂载点" },
                { "mainform.column.status", "上次操作" },
                { "mainform.column.running", "已挂载" },

                { "mainform.button.new", "新建" },
                { "mainform.button.mount", "挂载" },
                { "mainform.button.unmount", "卸载" },
                { "mainform.button.edit", "编辑" },
                { "mainform.button.delete", "删除" },
                { "mainform.button.openpath", "打开路径" },
                { "mainform.button.rclonegui", "浏览器配置" },
                { "mainform.button.unmountall", "全部卸载" },
                { "mainform.unmountall.confirm", "将终止 {0} 个正在运行的 rclone 进程，无论它们属于哪个挂载。是否继续？" },
                { "mainform.unmountall.none", "目前没有正在运行的 rclone 进程。" },
                { "mainform.rclonegui.failed", "无法启动 rclone gui：\n{0}" },

                { "mainform.status.unconfigured", "未配置" },
                { "mainform.status.active", "已启用" },
                { "mainform.status.inactive", "未启用" },
                { "mainform.status.remotemissing", "在 rclone 中未找到该远程" },

                { "mainform.error.readremotes", "无法从 rclone 读取远程列表：\n{0}\n\n请通过 文件 > rclone.exe 路径... 检查 rclone.exe 的路径。" },

                { "mainform.delete.mountactive.title", "挂载正在使用中" },
                { "mainform.delete.mountactive", "请先卸载该磁盘：无法删除正在使用中的挂载。" },
                { "mainform.delete.confirm.title", "确认删除" },
                { "mainform.delete.confirm", "删除“{0}”？\n\n它将同时从本程序的列表和 rclone 中移除（“rclone config delete”）：在重新配置之前将无法再次挂载它。云端文件不会受到影响。" },
                { "mainform.delete.rclonefailed", "从 rclone 中删除失败：\n{0}" },

                { "mainform.openpath.failed", "无法打开“{0}”：\n{1}" },

                { "mainform.mount.startfailed", "无法启动挂载：\n{0}" },
                { "mainform.mount.failed.title", "挂载失败" },
                { "mainform.mount.failed", "挂载“{0}”失败（rclone 已退出，代码 {1}）。\n\n{2}" },
                { "mainform.mount.nodetails", "没有可用的详细信息。" },
                { "mainform.mount.timeout.title", "挂载失败" },
                { "mainform.mount.timeout", "{1} 秒后磁盘“{0}”仍未挂载。请检查挂载点是否正确，以及所需的文件夹是否存在，然后重试。" },
                { "mainform.unmount.failed", "无法终止挂载进程：\n{0}" },

                { "mainform.export.title", "导出配置" },
                { "mainform.export.message", "该文件还将包含挂载的凭据（密码/密钥、OAuth 令牌），并使用您在此设置的密码进行保护。请选择一个强密码。" },
                { "mainform.export.done", "导出完成。" },
                { "mainform.export.failed", "导出失败：\n{0}" },

                { "mainform.import.title", "导入配置" },
                { "mainform.import.confirm", "导入将覆盖本程序的挂载列表以及专用的 rclone 配置文件（{0}）：当前内容将被备份中的内容替换，包括所有远程配置。\n\n是否继续？" },
                { "mainform.import.password.message", "请输入要导入文件的密码。" },
                { "mainform.import.done", "已导入挂载和 rclone 配置。" },
                { "mainform.import.done.noconfig", "已导入挂载。该备份不包含 rclone 配置：当前配置未被修改。" },
                { "mainform.import.failed", "导入失败：\n{0}" },

                { "mainform.rclonepath.filter", "rclone.exe|rclone.exe|所有文件|*.*" },

                { "mainform.bootstrap.title", "专用 rclone 配置" },
                { "mainform.bootstrap.message", "本程序使用一个独立于系统的专用 rclone 配置文件，以便可以将其导出/导入作为备份。\n\n发现了一个已配置远程的系统 rclone.conf：\n{0}\n\n是否将其复制作为起点？" },
                { "mainform.bootstrap.copyfailed", "复制失败：\n{0}" },

                { "mountedit.title.new", "新建挂载" },
                { "mountedit.title.edit", "编辑挂载：{0}" },

                { "mountedit.group.rclone", "rclone" },
                { "mountedit.group.cloudtype", "云类型与凭据" },
                { "mountedit.group.mount", "挂载" },

                { "mountedit.field.remoteid", "rclone 内部 ID" },
                { "mountedit.field.displayname", "显示名称" },
                { "mountedit.field.service", "服务" },
                { "mountedit.field.webdavurl", "WebDAV 网址" },
                { "mountedit.field.vendor", "厂商" },
                { "mountedit.field.user", "用户名" },
                { "mountedit.field.password", "密码" },
                { "mountedit.field.host", "主机" },
                { "mountedit.field.port", "端口" },
                { "mountedit.field.provider", "提供商" },
                { "mountedit.field.accesskey", "Access Key ID" },
                { "mountedit.field.secretkey", "Secret Access Key" },
                { "mountedit.field.endpoint", "Endpoint（非 AWS）" },
                { "mountedit.field.region", "区域" },
                { "mountedit.field.notes", "备注" },

                { "mountedit.cloud.drive", "Google Drive（OAuth）" },
                { "mountedit.cloud.onedrive", "Microsoft OneDrive（OAuth）" },
                { "mountedit.cloud.dropbox", "Dropbox（OAuth）" },
                { "mountedit.cloud.webdav", "WebDAV / Nextcloud / ownCloud" },
                { "mountedit.cloud.sftp", "SFTP" },
                { "mountedit.cloud.ftp", "FTP" },
                { "mountedit.cloud.s3", "S3 / 兼容 S3 的存储" },

                { "mountedit.oauth.hint", "OAuth 身份验证：点击“登录”会打开一个 rclone 窗口，引导您在浏览器中完成登录。" },
                { "mountedit.ftp.explicittls", "使用 FTPS（显式 TLS）" },
                { "mountedit.ftp.nocheckcert", "不验证服务器证书" },

                { "mountedit.button.configure", "在 rclone 中配置" },
                { "mountedit.button.login", "登录（打开浏览器）" },
                { "mountedit.button.advancedparams", "高级参数..." },

                { "mountedit.mount.driveletter", "驱动器盘符" },
                { "mountedit.mount.folder", "NTFS 文件夹" },
                { "mountedit.warning.driveinuse", "⚠ 该盘符目前已被占用" },
                { "mountedit.warning.folderexists", "⚠ 所选路径已存在" },
                { "mountedit.mount.networkmode", "在文件资源管理器中显示为网络驱动器（--network-mode）" },
                { "mountedit.mount.autostart", "登录时自动启动" },

                { "mountedit.remote.alreadyconfigured", "该远程已在 rclone 中配置。" },
                { "mountedit.remote.alreadyconfigured.type", "该远程已在 rclone 中配置（类型：{0}）。" },
                { "mountedit.remote.willusesame", "该远程已存在于 rclone 中：将使用现有凭据。" },
                { "mountedit.remote.configured", "✓ 该远程已在 rclone 中配置。" },
                { "mountedit.remote.notcreated", "该远程似乎尚未创建：请重试或检查输入的数据。" },

                { "mountedit.error.needname", "请在配置前输入该远程的内部 ID。" },
                { "mountedit.error.invalidname", "rclone 内部 ID 无效：{0}" },
                { "mountedit.error.configurefailed", "配置失败：\n{0}" },
                { "mountedit.error.selectname", "请选择或输入 rclone 远程的内部 ID。" },
                { "mountedit.error.configurefirst", "请先使用相应按钮在 rclone 中配置该远程。" },
                { "mountedit.error.needmountpoint", "请输入挂载点。" },

                { "advparams.title", "高级参数" },
                { "advparams.field.preset", "参数预设" },
                { "advparams.field.vfsmode", "VFS 缓存模式" },
                { "advparams.field.buffersize", "缓冲区大小（--buffer-size）" },
                { "advparams.field.directio", "直接 I/O（--direct-io）" },
                { "advparams.field.chunksize", "读取块大小（--vfs-read-chunk-size）" },
                { "advparams.field.chunksizelimit", "读取块大小上限（--vfs-read-chunk-size-limit）" },
                { "advparams.field.cachemaxsize", "缓存最大大小（--vfs-cache-max-size）" },
                { "advparams.field.cachemaxage", "缓存最长保留时间（--vfs-cache-max-age）" },
                { "advparams.field.extraargs", "附加参数" },

                { "advparams.button.save", "保存" },
                { "advparams.button.saveas", "另存为..." },
                { "advparams.button.delete", "删除" },

                { "advparams.presets.title", "预设" },
                { "advparams.saved", "预设“{0}”已保存。" },
                { "advparams.saveas.title", "另存为" },
                { "advparams.saveas.message", "新预设的名称：" },
                { "advparams.duplicatename.title", "名称重复" },
                { "advparams.duplicatename", "已存在同名的预设。" },
                { "advparams.lastone", "无法删除最后一个剩余的预设。" },
                { "advparams.delete.confirm.title", "确认删除" },
                { "advparams.delete.confirm", "删除预设“{0}”？" },

                { "passwordprompt.password", "密码" },
                { "passwordprompt.confirm", "确认密码" },
                { "passwordprompt.error.empty", "请输入密码。" },
                { "passwordprompt.error.mismatch", "两次输入的密码不一致。" },
                { "textprompt.error.empty", "请输入一个值。" },

                { "dependencies.title", "附加组件" },
                { "dependencies.alreadyok", "rclone 和 WinFsp 均已安装并可正常运行。" },
                { "dependencies.explain.title", "需要附加组件" },
                { "dependencies.explain.intro", "为了正常运行，本图形界面需要两个软件组件：" },
                { "dependencies.explain.rclone", "1. rclone（MIT 许可证）——负责与云服务的连接和同步。" },
                { "dependencies.explain.rclone.already", "1. rclone（MIT 许可证）——本机已存在：不会重新下载。" },
                { "dependencies.explain.winfsp", "2. WinFsp（GPLv3/FLOSS 许可证）——可让您直接在 Windows 资源管理器中挂载云盘。" },
                { "dependencies.explain.winfsp.already", "2. WinFsp（GPLv3/FLOSS 许可证）——本机已安装：不会重新安装。" },
                { "dependencies.explain.footer", "点击“继续”后，应用程序将下载 rclone 并启动 WinFsp 官方安装程序。" },
                { "dependencies.explain.footer.rcloneonly", "点击“继续”后，应用程序将仅下载 rclone（WinFsp 已安装）。" },
                { "dependencies.explain.footer.winfsponly", "点击“继续”后，应用程序将仅启动 WinFsp 官方安装程序（rclone 已存在）。" },
                { "dependencies.explain.continue", "继续" },

                { "dependencies.progress.title", "正在安装组件" },
                { "dependencies.progress.starting", "正在准备..." },
                { "dependencies.progress.rclone", "正在下载 rclone..." },
                { "dependencies.progress.winfsp", "正在下载 WinFsp..." },
                { "dependencies.progress.winfsp.running", "正在启动 WinFsp 安装程序..." },

                { "dependencies.rclone.exemissing", "在下载的压缩包中未找到 rclone.exe。" },
                { "dependencies.installfailed", "安装失败：\n{0}" },
                { "dependencies.installdone", "安装完成。" },

                { "about.title", "关于" },
                { "about.program", "Rclone Mount Manager" },
                { "about.credits", "Matteo Trasi - ABC Corsi - 2026" },
                { "about.button.license", "阅读许可证..." },

                { "license.title", "许可证" },
                { "license.notfound", "在程序旁未找到 LICENSE.txt 文件。" },
                { "license.loaderror", "无法读取许可证：\n{0}" },
                { "license.button.rclone", "rclone 官方网站" },
                { "license.button.winfsp", "WinFsp 官方网站" },

                { "language.restart.title", "语言" },
                { "language.restart.message", "程序将重新启动以应用新语言。" },

                { "mount.createfolder.title", "文件夹不存在" },
                { "mount.createfolder.message", "挂载点上层的文件夹不存在：\n{0}\n\n是否要创建它？" },
                { "mount.createfolder.create", "创建" },
                { "mount.createfolder.ignore", "忽略" },
                { "mount.createfolder.failed", "无法创建文件夹：\n{0}" },
            };
        }
    }
}
