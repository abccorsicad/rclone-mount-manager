// Rclone Mount Manager
// Copyright (C) 2026 Matteo Trasi - ABC Corsi - https://www.corsi-cad.it
// Licensed under the GNU General Public License v3.0 (see LICENSE.txt)

using System.Collections.Generic;

namespace RcloneMountManager
{
    /// <summary>Portuguese translation of every UI string. Mirrors DefaultStrings.cs key-for-key.</summary>
    public static class PortugueseStrings
    {
        public static Dictionary<string, string> Build()
        {
            return new Dictionary<string, string>
            {
                { "_meta.language_name", "Português" },

                { "common.ok", "OK" },
                { "common.cancel", "Cancelar" },
                { "common.error", "Erro" },
                { "common.missingdata", "Dados em falta" },
                { "common.invaliddata", "Dados inválidos" },
                { "common.yes", "Sim" },
                { "common.no", "Não" },
                { "common.filter.zip", "Ficheiros zip (*.zip)|*.zip" },
                { "common.close", "Fechar" },

                { "mainform.title", "Gestor de montagens rclone" },
                { "mainform.menu.file", "Ficheiro" },
                { "mainform.menu.import", "Importar..." },
                { "mainform.menu.export", "Exportar..." },
                { "mainform.menu.rclonepath", "Caminho do rclone.exe..." },
                { "mainform.menu.dependencies", "Verificar componentes (rclone/WinFsp)..." },
                { "mainform.menu.exit", "Sair" },
                { "mainform.menu.about", "Sobre" },
                { "mainform.menu.view", "Exibir" },
                { "mainform.menu.columns", "Colunas" },
                { "mainform.menu.language", "Idioma" },

                { "mainform.column.name", "Nome" },
                { "mainform.column.remote", "Remote" },
                { "mainform.column.type", "Tipo" },
                { "mainform.column.mountpoint", "Ponto de montagem" },
                { "mainform.column.status", "Última ação" },
                { "mainform.column.running", "Montado" },

                { "mainform.button.new", "Novo" },
                { "mainform.button.mount", "Montar" },
                { "mainform.button.unmount", "Desmontar" },
                { "mainform.button.edit", "Editar" },
                { "mainform.button.delete", "Eliminar" },
                { "mainform.button.openpath", "Abrir caminho" },
                { "mainform.button.rclonegui", "Config. navegador" },
                { "mainform.button.unmountall", "Desmontar tudo" },
                { "mainform.unmountall.confirm", "Serão terminados {0} processos rclone ativos, independentemente da montagem a que pertencem. Continuar?" },
                { "mainform.unmountall.none", "Não há processos rclone ativos no momento." },
                { "mainform.rclonegui.failed", "Não foi possível iniciar o rclone gui:\n{0}" },

                { "mainform.status.unconfigured", "Não configurado" },
                { "mainform.status.active", "Ativo" },
                { "mainform.status.inactive", "Inativo" },
                { "mainform.status.remotemissing", "Remote não encontrado no rclone" },

                { "mainform.error.readremotes", "Não foi possível ler os remotes do rclone:\n{0}\n\nVerifique o caminho do rclone.exe em Ficheiro > Caminho do rclone.exe..." },

                { "mainform.delete.mountactive.title", "Montagem ativa" },
                { "mainform.delete.mountactive", "Desmonte primeiro a unidade: não é possível eliminar uma montagem ativa." },
                { "mainform.delete.confirm.title", "Confirmar eliminação" },
                { "mainform.delete.confirm", "Eliminar \"{0}\"?\n\nSerá removido tanto da lista deste programa como do rclone (\"rclone config delete\"): não será possível montá-lo novamente até o reconfigurar do zero. Os ficheiros na nuvem não são afetados." },
                { "mainform.delete.rclonefailed", "A eliminação a partir do rclone falhou:\n{0}" },

                { "mainform.openpath.failed", "Não foi possível abrir \"{0}\":\n{1}" },

                { "mainform.mount.startfailed", "Não foi possível iniciar a montagem:\n{0}" },
                { "mainform.mount.failed.title", "Falha na montagem" },
                { "mainform.mount.failed", "A montagem de \"{0}\" falhou (o rclone terminou, código {1}).\n\n{2}" },
                { "mainform.mount.nodetails", "Nenhum detalhe disponível." },
                { "mainform.mount.timeout.title", "Falha na montagem" },
                { "mainform.mount.timeout", "A unidade \"{0}\" não está montada após {1} segundos. Verifique se o ponto de montagem está correto e se as pastas necessárias existem, depois tente novamente." },
                { "mainform.unmount.failed", "Não foi possível terminar o processo de montagem:\n{0}" },

                { "mainform.export.title", "Exportar configuração" },
                { "mainform.export.message", "O ficheiro também conterá as credenciais das montagens (palavras-passe/chaves, tokens OAuth), protegidas com a palavra-passe definida aqui. Escolha uma palavra-passe forte." },
                { "mainform.export.done", "Exportação concluída." },
                { "mainform.export.failed", "A exportação falhou:\n{0}" },

                { "mainform.import.title", "Importar configuração" },
                { "mainform.import.confirm", "A importação irá substituir tanto a lista de montagens deste programa como o ficheiro de configuração rclone dedicado ({0}): o conteúdo atual será substituído pelo da cópia de segurança, incluindo os remotes.\n\nContinuar?" },
                { "mainform.import.password.message", "Introduza a palavra-passe do ficheiro a importar." },
                { "mainform.import.done", "Montagens e configuração do rclone importadas." },
                { "mainform.import.done.noconfig", "Montagens importadas. A cópia de segurança não continha uma configuração do rclone: a atual não foi alterada." },
                { "mainform.import.failed", "A importação falhou:\n{0}" },

                { "mainform.rclonepath.filter", "rclone.exe|rclone.exe|Todos os ficheiros|*.*" },

                { "mainform.bootstrap.title", "Configuração rclone dedicada" },
                { "mainform.bootstrap.message", "Este programa usa um ficheiro de configuração rclone dedicado (separado do do sistema), para poder exportá-lo/importá-lo como cópia de segurança.\n\nFoi encontrado um rclone.conf do sistema com remotes já configurados:\n{0}\n\nDeseja copiá-lo como ponto de partida?" },
                { "mainform.bootstrap.copyfailed", "A cópia falhou:\n{0}" },

                { "mountedit.title.new", "Nova montagem" },
                { "mountedit.title.edit", "Editar montagem: {0}" },

                { "mountedit.group.rclone", "rclone" },
                { "mountedit.group.cloudtype", "Tipo de nuvem e credenciais" },
                { "mountedit.group.mount", "Montagem" },

                { "mountedit.field.remoteid", "id interno do rclone" },
                { "mountedit.field.displayname", "Nome apresentado" },
                { "mountedit.field.service", "Serviço" },
                { "mountedit.field.webdavurl", "URL WebDAV" },
                { "mountedit.field.vendor", "Fornecedor" },
                { "mountedit.field.user", "Utilizador" },
                { "mountedit.field.password", "Palavra-passe" },
                { "mountedit.field.host", "Servidor" },
                { "mountedit.field.port", "Porta" },
                { "mountedit.field.provider", "Fornecedor" },
                { "mountedit.field.accesskey", "Access Key ID" },
                { "mountedit.field.secretkey", "Secret Access Key" },
                { "mountedit.field.endpoint", "Endpoint (não-AWS)" },
                { "mountedit.field.region", "Região" },
                { "mountedit.field.notes", "Notas" },

                { "mountedit.cloud.drive", "Google Drive (OAuth)" },
                { "mountedit.cloud.onedrive", "Microsoft OneDrive (OAuth)" },
                { "mountedit.cloud.dropbox", "Dropbox (OAuth)" },
                { "mountedit.cloud.webdav", "WebDAV / Nextcloud / ownCloud" },
                { "mountedit.cloud.sftp", "SFTP" },
                { "mountedit.cloud.ftp", "FTP" },
                { "mountedit.cloud.s3", "S3 / armazenamento compatível com S3" },

                { "mountedit.oauth.hint", "Autenticação OAuth: ao clicar em \"Iniciar sessão\" abre-se uma janela do rclone que leva ao início de sessão no navegador." },
                { "mountedit.ftp.explicittls", "Usar FTPS (TLS explícito)" },
                { "mountedit.ftp.nocheckcert", "Não verificar o certificado do servidor" },

                { "mountedit.button.configure", "Configurar no rclone" },
                { "mountedit.button.login", "Iniciar sessão (abre o navegador)" },
                { "mountedit.button.advancedparams", "Parâmetros avançados..." },

                { "mountedit.mount.driveletter", "Letra da unidade" },
                { "mountedit.mount.folder", "Pasta NTFS" },
                { "mountedit.warning.driveinuse", "⚠ Esta unidade já está montada atualmente" },
                { "mountedit.warning.folderexists", "⚠ O caminho escolhido já existe" },
                { "mountedit.mount.networkmode", "Mostrar como unidade de rede no Explorador de Ficheiros (--network-mode)" },
                { "mountedit.mount.autostart", "Iniciar automaticamente ao iniciar sessão" },

                { "mountedit.remote.alreadyconfigured", "Remote já configurado no rclone." },
                { "mountedit.remote.alreadyconfigured.type", "Remote já configurado no rclone (tipo: {0})." },
                { "mountedit.remote.willusesame", "Remote já presente no rclone: serão usadas as credenciais existentes." },
                { "mountedit.remote.configured", "✓ Remote configurado no rclone." },
                { "mountedit.remote.notcreated", "O remote não parece ter sido criado: tente novamente ou verifique os dados introduzidos." },

                { "mountedit.error.needname", "Indique o id interno do remote antes de o configurar." },
                { "mountedit.error.invalidname", "Id interno do rclone inválido: {0}" },
                { "mountedit.error.configurefailed", "A configuração falhou:\n{0}" },
                { "mountedit.error.selectname", "Selecione ou digite o id interno do remote do rclone." },
                { "mountedit.error.configurefirst", "Configure primeiro o remote no rclone com o botão apropriado." },
                { "mountedit.error.needmountpoint", "Indique o ponto de montagem." },

                { "advparams.title", "Parâmetros avançados" },
                { "advparams.field.preset", "Predefinição de parâmetros" },
                { "advparams.field.vfsmode", "Modo de cache VFS" },
                { "advparams.field.buffersize", "Tamanho do buffer (--buffer-size)" },
                { "advparams.field.directio", "E/S direta (--direct-io)" },
                { "advparams.field.chunksize", "Tamanho do bloco de leitura (--vfs-read-chunk-size)" },
                { "advparams.field.chunksizelimit", "Limite do tamanho do bloco (--vfs-read-chunk-size-limit)" },
                { "advparams.field.cachemaxsize", "Tamanho máx. da cache (--vfs-cache-max-size)" },
                { "advparams.field.cachemaxage", "Idade máx. da cache (--vfs-cache-max-age)" },
                { "advparams.field.extraargs", "Parâmetros extra" },

                { "advparams.button.save", "Guardar" },
                { "advparams.button.saveas", "Guardar como..." },
                { "advparams.button.delete", "Eliminar" },

                { "advparams.presets.title", "Predefinições" },
                { "advparams.saved", "Predefinição \"{0}\" guardada." },
                { "advparams.saveas.title", "Guardar como" },
                { "advparams.saveas.message", "Nome da nova predefinição:" },
                { "advparams.duplicatename.title", "Nome duplicado" },
                { "advparams.duplicatename", "Já existe uma predefinição com este nome." },
                { "advparams.lastone", "Não é possível eliminar a última predefinição restante." },
                { "advparams.delete.confirm.title", "Confirmar eliminação" },
                { "advparams.delete.confirm", "Eliminar a predefinição \"{0}\"?" },

                { "passwordprompt.password", "Palavra-passe" },
                { "passwordprompt.confirm", "Confirmar palavra-passe" },
                { "passwordprompt.error.empty", "Introduza uma palavra-passe." },
                { "passwordprompt.error.mismatch", "As duas palavras-passe não coincidem." },
                { "textprompt.error.empty", "Introduza um valor." },

                { "dependencies.title", "Componentes adicionais" },
                { "dependencies.alreadyok", "O rclone e o WinFsp estão ambos presentes e a funcionar." },
                { "dependencies.explain.title", "Componentes adicionais necessários" },
                { "dependencies.explain.intro", "Para funcionar corretamente, esta interface precisa de dois componentes de software:" },
                { "dependencies.explain.rclone", "1. rclone (Licença MIT) – Gere a ligação e a sincronização com os serviços de nuvem." },
                { "dependencies.explain.rclone.already", "1. rclone (Licença MIT) – já presente neste PC: não será descarregado novamente." },
                { "dependencies.explain.winfsp", "2. WinFsp (Licença GPLv3/FLOSS) – Permite montar discos de nuvem diretamente no Explorador do Windows." },
                { "dependencies.explain.winfsp.already", "2. WinFsp (Licença GPLv3/FLOSS) – já instalado neste PC: não será reinstalado." },
                { "dependencies.explain.footer", "Ao clicar em \"Continuar\", a aplicação irá descarregar o rclone e iniciar o instalador oficial do WinFsp." },
                { "dependencies.explain.footer.rcloneonly", "Ao clicar em \"Continuar\", a aplicação irá descarregar apenas o rclone (o WinFsp já está instalado)." },
                { "dependencies.explain.footer.winfsponly", "Ao clicar em \"Continuar\", a aplicação irá iniciar apenas o instalador oficial do WinFsp (o rclone já está presente)." },
                { "dependencies.explain.continue", "Continuar" },

                { "dependencies.progress.title", "A instalar componentes" },
                { "dependencies.progress.starting", "A preparar..." },
                { "dependencies.progress.rclone", "A descarregar o rclone..." },
                { "dependencies.progress.winfsp", "A descarregar o WinFsp..." },
                { "dependencies.progress.winfsp.running", "A iniciar o instalador do WinFsp..." },

                { "dependencies.rclone.exemissing", "rclone.exe não encontrado no zip descarregado." },
                { "dependencies.installfailed", "A instalação falhou:\n{0}" },
                { "dependencies.installdone", "Instalação concluída." },

                { "about.title", "Sobre" },
                { "about.program", "Rclone Mount Manager" },
                { "about.credits", "Matteo Trasi - ABC Corsi - 2026" },
                { "about.button.license", "Ler a licença..." },

                { "license.title", "Licença" },
                { "license.notfound", "LICENSE.txt não encontrado junto ao programa." },
                { "license.loaderror", "Não foi possível ler a licença:\n{0}" },
                { "license.button.rclone", "Site oficial do rclone" },
                { "license.button.winfsp", "Site oficial do WinFsp" },

                { "language.restart.title", "Idioma" },
                { "language.restart.message", "O programa vai reiniciar para aplicar o novo idioma." },

                { "mount.createfolder.title", "Pasta em falta" },
                { "mount.createfolder.message", "A pasta acima do ponto de montagem não existe:\n{0}\n\nDeseja criá-la?" },
                { "mount.createfolder.create", "Criar" },
                { "mount.createfolder.ignore", "Ignorar" },
                { "mount.createfolder.failed", "Não foi possível criar a pasta:\n{0}" },
            };
        }
    }
}
