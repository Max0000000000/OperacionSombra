using System;
using System.Collections.Generic;

namespace OperacionSombra.Core
{
    public enum Language
    {
        ES, EN, PT, FR, IT, DE, JA, RU
    }

    public static class LanguageManager
    {
        public static Language CurrentLanguage { get; set; } = Language.ES;

        private static readonly Dictionary<string, string[]> Translations = new Dictionary<string, string[]>
        {
            { "app_title", new string[] {
                "Operación Sombra — Escape Room",
                "Operation Shadow — Escape Room",
                "Operação Sombra — Escape Room",
                "Opération Ombre — Escape Room",
                "Operazione Ombra — Escape Room",
                "Operation Schatten — Escape Room",
                "オペレーション・シャドウ — 脱出ゲーム",
                "Операция Тень — Эскейп-рум"
            } },
            { "narrative_intro", new string[] {
                "Agente, has recuperado los archivos cifrados de la base militar secreta, pero tu presencia ha sido detectada. La base ha entrado en confinamiento de seguridad extremo y el sistema de autodestrucción ha sido activado para sepultarte aquí. ¡Debes hackear los controles y escapar antes de que todo vuele por los aires!",
                "Agent, you have retrieved the encrypted files from the secret military base, but your presence has been detected. The base has entered extreme security lockdown and the self-destruct system has been activated to bury you here. You must hack the controls and escape before everything blows up!",
                "Agente, você recuperou os arquivos criptografados da base militar secreta, mas sua presença foi detectada. A base entrou em confinamento de segurança extremo e o sistema de autodestruição foi ativado para enterrar você aqui. Você deve hackear os controles e escapar antes que tudo exploda!",
                "Agent, vous avez récupéré les fichiers chiffrés de la base militaire secrète, mais votre présence a été détectée. La base est entrée en confinement de sécurité extrême et le système d'autodestruction a été activé pour vous enterrer ici. Vous devez pirater les commandes et vous échapper avant que tout n'explose !",
                "Agente, hai recuperato i file crittografati dalla base militare segreta, ma la tua presenza è stata rilevata. La base è entrata in un blocco di sicurezza estremo e il sistema di autodistruzione è stato attivato per seppellirti qui. Devi hackerare i controlli e fuggire prima che salti tutto in aria!",
                "Agent, Sie haben die verschlüsselten Dateien aus dem geheimen Militärstützpunkt geborgen, aber Ihre Anwesenheit wurde entdeckt. Die Basis befindet sich im extremen Sicherheits-Lockdown und das Selbstzerstörungssystem wurde aktiviert, um Sie hier zu begraben. Sie müssen die Kontrollen hacken und entkommen, bevor alles in die Luft fliegt!",
                "エージェント、秘密軍事基地から暗号化されたファイルを回収しましたが、侵入が感知されました。基地は厳重なセキュリティロックダウンに入り、あなたを閉じ込めるために自己破壊システムが起動しました。すべてが爆発する前にコントロールをハックして脱出してください！",
                "Агент, вы извлекли зашифрованные файлы из секретной военной базы, но ваше присутствие было обнаружено. На базе объявлен режим максимальной изоляции, и запущена система самоуничтожения, чтобы похоронить вас здесь. Вы должны взломать системы управления и сбежать, пока все не взлетело на воздух!"
            } },
            { "player_name_label", new string[] {
                "NOMBRE DEL AGENTE:",
                "AGENT NAME:",
                "NOME DO AGENTE:",
                "NOM DE L'AGENT :",
                "NOME DELL'AGENTE:",
                "AGENTENNAME:",
                "エージェント名:",
                "ИМЯ АГЕНТА:"
            } },
            { "play_button", new string[] {
                "INICIAR MISIÓN",
                "START MISSION",
                "INICIAR MISSÃO",
                "COMMENCER LA MISSION",
                "INIZIA MISSIONE",
                "MISSION STARTEN",
                "ミッション開始",
                "НАЧАТЬ МИССИЮ"
            } },
            { "load_button", new string[] {
                "CARGAR PARTIDA",
                "LOAD GAME",
                "CARREGAR JOGO",
                "CHARGER PARTIE",
                "CARICA PARTITA",
                "SPIEL LADEN",
                "ゲームをロード",
                "ЗАГРУЗИТЬ ИГРУ"
            } },
            { "language_label", new string[] {
                "IDIOMA / LANGUAGE:",
                "IDIOMA / LANGUAGE:",
                "IDIOMA / LANGUAGE:",
                "IDIOMA / LANGUAGE:",
                "IDIOMA / LANGUAGE:",
                "IDIOMA / LANGUAGE:",
                "言語 / LANGUAGE:",
                "ЯЗЫК / LANGUAGE:"
            } },
            { "save_button", new string[] {
                "GUARDAR",
                "SAVE",
                "SALVAR",
                "SAUVEGARDER",
                "SALVA",
                "SPEICHERN",
                "保存",
                "СОХРАНИТЬ"
            } },
            { "pista_button", new string[] {
                "PISTA",
                "HINT",
                "PISTA",
                "INDICE",
                "INDIZIO",
                "HINWEIS",
                "ヒント",
                "ПОДСКАЗКА"
            } },
            { "reception_narrative", new string[] {
                "Agente, estás en la recepción. Hay un cuadro sospechoso en la pared.\nEncuentra el código de acceso.",
                "Agent, you are in the reception. There is a suspicious painting on the wall.\nFind the access code.",
                "Agente, você está na recepção. Há um quadro suspeito na parede.\nEncontre o código de acesso.",
                "Agent, vous êtes à la réception. Il y a un tableau suspect sur le mur.\nTrouvez le code d'accès.",
                "Agente, sei nella reception. C'è un quadro sospetto sulla parete.\nTrova il codice di accesso.",
                "Agent, Sie befinden sich an der Rezeption. An der Wand hängt ein verdächtiges Gemälde.\nFinden Sie den Zugangscode.",
                "エージェント、あなたは受付にいます。壁に不審な絵画があります。\nアクセスコードを見つけてください。",
                "Агент, вы в приемной. На стене висит подозрительная картина.\nНайдите код доступа."
            } },
            { "morse_discovered", new string[] {
                "HAS DESCUBIERTO UNA INSCRIPCIÓN OCULTA DETRÁS DEL CUADRO.",
                "YOU HAVE DISCOVERED A HIDDEN INSCRIPTION BEHIND THE PAINTING.",
                "VOCÊ DESCOBRIU UMA INSCRIÇÃO OCULTA ATRÁS DO QUADRO.",
                "VOUS AVEZ DÉCOUVERT UNE INSCRIPTION CACHÉE DERRIÈRE LE TABLEAU.",
                "HAI SCOPERTO UN'ISCRIZIONE NASCOSTA DIETRO IL QUADRO.",
                "SIE HABEN EINE VERSTECKTE INSCHRIFT HINTER DEM GEMÄLDE ENTDECKT.",
                "絵画の裏に隠された碑文を発見しました。",
                "ВЫ ОБНАРУЖИЛИ СКРЫТУЮ НАДПИСЬ ЗА КАРТИНОЙ."
            } },
            { "morse_verify", new string[] {
                "VERIFICAR CÓDIGO",
                "VERIFY CODE",
                "VERIFICAR CÓDIGO",
                "VÉRIFIER LE CODE",
                "VERIFICA CODICE",
                "CODE ÜBERPRÜFEN",
                "コード確認",
                "ПРОВЕРИТЬ КОД"
            } },
            { "morse_autocomplete", new string[] {
                "AUTO-COMPLETAR",
                "AUTO-COMPLETE",
                "AUTO-COMPLETAR",
                "AUTO-COMPLÉTER",
                "AUTO-COMPLETA",
                "AUTO-AUSFÜLLEN",
                "自動入力",
                "АВТОЗАПОЛНЕНИЕ"
            } },
            { "morse_correct", new string[] {
                "CÓDIGO CORRECTO. ACCESO CONCEDIDO.",
                "CORRECT CODE. ACCESS GRANTED.",
                "CÓDIGO CORRETO. ACESSO CONCEDIDO.",
                "CODE CORRECT. ACCÈS AUTORISÉ.",
                "CODICE CORRETTO. ACCESSO CONSENTITO.",
                "KORREKTER CODE. ZUGRIFF GEWÄHRT.",
                "正しいコード。アクセスが許可されました。",
                "ВЕРНЫЙ КОД. ДОСТУП ПРЕДОСТАВЛЕН."
            } },
            { "morse_incorrect", new string[] {
                "CÓDIGO INCORRECTO. INTENTA DE NUEVO.",
                "INCORRECT CODE. TRY AGAIN.",
                "CÓDIGO INCORRETO. TENTE NOVAMENTE.",
                "CODE INCORRECT. RÉESSAYEZ.",
                "CODICE ERRATO. RIPROVA.",
                "FALSCHER CODE. VERSUCHEN SIE ES ERNEUT.",
                "不正なコード。もう一度お試しください。",
                "НЕВЕРНЫЙ КОД. ПОПРОБУЙТЕ СНОВА."
            } },
            { "office_narrative", new string[] {
                "Los archivos de Inteligencia están desordenados. Reconstruye el documento\nen las ranuras del receptor para encontrar las coordenadas del servidor.",
                "Intelligence files are messy. Reconstruct the document\nin the receiver slots to find the server coordinates.",
                "Os arquivos de Inteligência estão desorganizados. Reconstrua o documento\nnas fendas do receptor para encontrar as coordenadas del servidor.",
                "Les fichiers de renseignement sont en désordre. Reconstituez le document\ndans les fentes du récepteur pour trouver les coordonnées du serveur.",
                "I file dell'Intelligence sono disordinati. Ricostruisci il documento\nnegli slot del ricevitore per trovare le coordinate del server.",
                "Die Geheimdienstakten sind unordentlich. Rekonstruieren Sie das Dokument\nin den Empfängerschlitzen, um die Serverkoordinaten zu finden.",
                "情報ファイルが乱れています。サーバーの座標を見つけるために、\nレシーバーのスロットでドキュメントを再構成してください。",
                "Файлы разведки перепутаны. Восстановите документ\nв слотах приемника, чтобы найти координаты сервера."
            } },
            { "office_verify", new string[] {
                "VERIFICAR ORDEN",
                "VERIFY ORDER",
                "VERIFICAR ORDEM",
                "VÉRIFIER L'ORDRE",
                "VERIFICA ORDINE",
                "REIHENFOLGE PRÜFEN",
                "順序確認",
                "ПРОВЕРИТЬ ПОРЯДОК"
            } },
            { "office_auto", new string[] {
                "AUTO-ORDENAR",
                "AUTO-SORT",
                "AUTO-ORDENAR",
                "TRI AUTOMATIQUE",
                "AUTO-ORDINA",
                "AUTO-SORTIEREN",
                "自動整列",
                "АВТОСОРТИРОВКА"
            } },
            { "office_instruction_hover", new string[] {
                "Pasa el cursor aquí →",
                "Hover cursor here →",
                "Passe o cursor aqui →",
                "Passer le curseur ici →",
                "Passa il cursore qui →",
                "Bewege den Cursor hierher →",
                "ここにカーソルを置く →",
                "Наведите курсор сюда →"
            } },
            { "office_continue", new string[] {
                "CONTINUAR A SALA 3",
                "CONTINUE TO ROOM 3",
                "CONTINUAR PARA SALA 3",
                "CONTINUER VERS LA SALLE 3",
                "CONTINUA ALLA STANZA 3",
                "WEITER ZU RAUM 3",
                "ルーム3へ進む",
                "ПРОДОЛЖИТЬ В ЗАЛ 3"
            } },
            { "office_state_initial", new string[] {
                "Haz clic o arrastra los fragmentos para moverlos al otro lado.",
                "Click or drag the fragments to move them to the other side.",
                "Clique ou arraste os fragmentos para movê-los para o outro lado.",
                "Cliquez ou glissez les fragments pour les déplacer de l'autre côté.",
                "Fai clic o trascina i frammenti para spostarli dall'altro lato.",
                "Klicken oder ziehen Sie die Fragmente, um sie auf die andere Seite zu bewegen.",
                "フラグメントをクリックまたはドラッグして反対側に移動します。",
                "Нажмите или перетащите фрагменты, чтобы переместить их."
            } },
            { "office_state_correct", new string[] {
                "ORDEN CORRECTO.\n\nFalta decodificar la clave censurada.",
                "CORRECT ORDER.\n\nStill need to decode the censored key.",
                "ORDEM CORRETA.\n\nAinda é necessário decodificar a chave censurada.",
                "ORDRE CORRECT.\n\nIl reste à décoder la clé censurée.",
                "ORDINE CORRETTO.\n\nBisogna ancora decodificare la chiave censurata.",
                "KORREKTE REIHENFOLGE.\n\nDer zensierte Schlüssel muss noch decodiert werden.",
                "正しい順序。\n\n検閲されたキーをデコードする必要があります。",
                "ВЕРНЫЙ ПОРЯДОК.\n\nНужно расшифровать цензурированный ключ."
            } },
            { "office_state_incorrect", new string[] {
                "DOCUMENTO INCOHERENTE.\nRevisa la secuencia de las páginas.",
                "INCOHERENT DOCUMENT.\nCheck the sequence of the pages.",
                "DOCUMENTO INCOERENTE.\nVerifique a sequência das páginas.",
                "DOCUMENT INCOHÉRENT.\nVérifiez la séquence des pages.",
                "DOCUMENTO INCOERENTE.\nControlla la sequenza delle pagine.",
                "INKOHÄRENTES DOKUMENT.\nÜberprüfen Sie die Reihenfolge der Seiten.",
                "不整合なドキュメント。\nページの順序を確認してください。",
                "НЕСВЯЗНЫЙ ДОКУМЕНТ.\nПроверьте последовательность страниц."
            } },
            { "office_revealed", new string[] {
                "CLAVE REVELADA: XOR\n(Guardado en base de datos)",
                "KEY REVEALED: XOR\n(Saved to database)",
                "CHAVE REVELADA: XOR\n(Salva no banco de dados)",
                "CLÉ RÉVÉLÉE : XOR\n(Enregistrée dans la base de données)",
                "CHIAVE RIVELATA: XOR\n(Salvata nel database)",
                "SCHLÜSSEL ENTHÜLLT: XOR\n(In Datenbank gespeichert)",
                "明かされたキー: XOR\n(データベースに保存されました)",
                "КЛЮЧ РАСКРЫТ: XOR\n(Сохранено в базе данных)"
            } },
            { "office_part_a_title", new string[] {
                "OPERACIÓN SOMBRA — Parte 3/4",
                "OPERATION SHADOW — Part 3/4",
                "OPERAÇÃO SOMBRA — Parte 3/4",
                "OPÉRATION OMBRE — Partie 3/4",
                "OPERAZIONE OMBRA — Parte 3/4",
                "OPERATION SCHATTEN — Teil 3/4",
                "オペレーション・シャドウ — パート 3/4",
                "ОПЕРАЦИЯ ТЕНЬ — Часть 3/4"
            } },
            { "office_part_a_text", new string[] {
                "...servidor en sector",
                "...server in sector",
                "...servidor no setor",
                "...serveur dans le secteur",
                "...server nel settore",
                "...Server im Sektor",
                "...セクター内のサーバー",
                "...сервер в секторе"
            } },
            { "office_part_b_title", new string[] {
                "CLASIFICADO — Parte 1/4",
                "CLASSIFIED — Part 1/4",
                "CLASSIFICADO — Parte 1/4",
                "CLASSIFIÉ — Partie 1/4",
                "CLASSIFICATO — Parte 1/4",
                "GEHEIM — Teil 1/4",
                "機密情報 — パート 1/4",
                "СЕКРЕТНО — Часть 1/4"
            } },
            { "office_part_b_text", new string[] {
                "Objetivo: extraer datos del",
                "Objective: extract data from",
                "Objetivo: extrair dados do",
                "Objectif : extraire les données du",
                "Obiettivo: estrarre dati dal",
                "Ziel: Daten extrahieren aus dem",
                "目的: 次からデータを抽出する",
                "Цель: извлечь данные из"
            } },
            { "office_part_c_title", new string[] {
                "Parte 2/4",
                "Part 2/4",
                "Parte 2/4",
                "Partie 2/4",
                "Parte 2/4",
                "Teil 2/4",
                "パート 2/4",
                "Часть 2/4"
            } },
            { "office_part_c_text", new string[] {
                "sistema central. Acceso mediante",
                "central system. Access via",
                "sistema central. Acesso via",
                "système central. Accès via",
                "sistema centrale. Accesso tramite",
                "Zentralsystem. Zugriff über",
                "中央システム。以下経由でアクセス",
                "центральной системы. Доступ через"
            } },
            { "office_part_d_title", new string[] {
                "Parte 4/4 — Destruir tras leer",
                "Part 4/4 — Destroy after reading",
                "Parte 4/4 — Destruir após ler",
                "Partie 4/4 — Détruire après lecture",
                "Parte 4/4 — Distruggere dopo la lettura",
                "Teil 4/4 — Nach dem Lesen vernichten",
                "パート 4/4 — 読後に破棄すること",
                "Часть 4/4 — Уничтожить после прочтения"
            } },
            { "office_part_d_text", new string[] {
                "CLAVE: ",
                "KEY: ",
                "CHAVE: ",
                "CLÉ : ",
                "CHIAVE: ",
                "SCHLÜSSEL: ",
                "キー: ",
                "КЛЮЧ: "
            } },
            { "servers_narrative", new string[] {
                "Tienes acceso al terminal de red del Servidor Alpha.\nInyecta el código descifrado antes de que rastreen tu conexión.",
                "You have access to the Alpha Server network terminal.\nInject the decrypted code before they trace your connection.",
                "Você tem acesso ao terminal de rede do Servidor Alpha.\nInjete o código decifrado antes que rastreiem sua conexão.",
                "Vous avez accès au terminal réseau du Serveur Alpha.\nInjectez le code décrypté avant que votre connexion ne soit tracée.",
                "Hai accesso al terminale di rete del Server Alpha.\nInietta il codice decifrato prima che traccino la tua connessione.",
                "Sie haben Zugriff auf das Netzwerkterminal von Server Alpha.\nInjizieren Sie den entschlüsselten Code, bevor Ihre Verbindung zurückverfolgt wird.",
                "アルファサーバー of ネットワーク端末へのアクセス権があります。\n接続が追跡される前に、復号化されたコードを注入してください。",
                "У вас есть доступ к сетевому терминалу Сервера Альфа.\nВнедрите расшифрованный код до того, как они отследят ваше подключение."
            } },
            { "servers_tracking_warn", new string[] {
                "⚠ ADVERTENCIA: RASTREO ENEMIGO DETECTADO — 90s PARA INTRUSIÓN",
                "⚠ WARNING: ENEMY TRACING DETECTED — 90s TO INTRUSION",
                "⚠ AVISO: RASTREAMENTO INIMIGO DETECTADO — 90s PARA INTRUSÃO",
                "⚠ ATTENTION : TRACAGE ENNEMI DÉTECTÉ — 90s AVANT INTRUSION",
                "⚠ AVVERTIMENTO: TRACCIAMENTO NEMICO RILEVATO — 90s ALL'INTRUSIONE",
                "⚠ WARNUNG: FEINDLICHE VERFOLGUNG ERKANNT — 90s BIS ZUR INTRUSION",
                "⚠ 警告: 敵の追跡を検出 — 侵入まで90秒",
                "⚠ ПРЕДУПРЕЖДЕНИЕ: ОБНАРУЖЕНО ОТСЛЕЖИВАНИЕ — 90с ДО ВТОРЖЕНИЯ"
            } },
            { "servers_tracking_alert", new string[] {
                "⚠ ALERTA DE RASTREO — {0}s PARA COMPROMETER EL NODO",
                "⚠ TRACE ALERT — {0}s TO COMPROMISE THE NODE",
                "⚠ ALERTA DE RASTREAMENTO — {0}s PARA COMPROMETER O NODO",
                "⚠ ALERTE DE TRACAGE — {0}s AVANT COMPROMISSION DU NŒUD",
                "⚠ ALLERTA TRACCIAMENTO — {0}s PER COMPROMETTERE IL NODO",
                "⚠ VERFOLGUNGSALARM — {0}s BIS ZUR NNODE-KOMPROMITTIERUNG",
                "⚠ 追跡アラート — ノード侵害まで{0}秒",
                "⚠ СИГНАЛ ОТСЛЕЖИВАНИЯ — {0}с ДО КОМПРОМЕТАЦИИ УЗЛА"
            } },
            { "servers_continue", new string[] {
                "CONTINUAR A SALA 4",
                "CONTINUE TO ROOM 4",
                "CONTINUAR PARA SALA 4",
                "CONTINUER VERS LA SALLE 4",
                "CONTINUA ALLA STANZA 4",
                "WEITER ZU RAUM 4",
                "ルーム4へ進む",
                "ПРОДОЛЖИТЬ В ZAЛ 4"
            } },
            { "servers_execute", new string[] {
                "EJECUTAR",
                "EXECUTE",
                "EXECUTAR",
                "EXÉCUTER",
                "ESEGUI",
                "AUSFÜHREN",
                "実行",
                "ВЫПОЛНИТЬ"
            } },
            { "servers_btn_help", new string[] {
                "AYUDA",
                "HELP",
                "AJUDA",
                "AIDE",
                "AIUTO",
                "HILFE",
                "ヘルプ",
                "ПОМОЩЬ"
            } },
            { "servers_btn_scan", new string[] {
                "ESCANEAR",
                "SCAN",
                "ESCANEAR",
                "ANALYSER",
                "SCANSIONA",
                "SCANNEN",
                "スキャン",
                "СКАНИРОВАТЬ"
            } },
            { "servers_btn_connect", new string[] {
                "CONECTAR AL SERVIDOR",
                "CONNECT TO SERVER",
                "CONECTAR AO SERVIDOR",
                "SE CONNECTER AU SERVEUR",
                "CONNETTI AL SERVER",
                "MIT SERVER VERBINDEN",
                "サーバーに接続",
                "ПОДКЛЮЧИТЬСЯ К СЕРВЕРУ"
            } },
            { "servers_btn_inject", new string[] {
                "INYECTAR CLAVE",
                "INJECT KEY",
                "INJETAR CHAVE",
                "INJECTER LA CLÉ",
                "INIETTA CHIAVE",
                "SCHLÜSSEL INJIZIEREN",
                "キーを注入",
                "ВНЕДРИТЬ КЛЮЧ"
            } },
            { "servers_cli_welcome", new string[] {
                "Escribe 'help' para ver la lista de comandos autorizados.",
                "Type 'help' to see the list of authorized commands.",
                "Digite 'help' para ver a lista de comandos autorizados.",
                "Tapez 'help' pour voir la liste des commandes autorisées.",
                "Digita 'help' per vedere l'elenco dei comandi autorizzati.",
                "Geben Sie 'help' ein, um die Liste der autorisierten Befehle anzuzeigen.",
                "認可されたコマンドのリストを表示するには 'help' と入力してください。",
                "Введите 'help' для просмотра списка разрешенных команд."
            } },
            { "servers_cli_help_out", new string[] {
                "Comandos autorizados:\n  help               Muestra esta ayuda.\n  scan               Escanea la red interna.\n  connect [nombre]   Establece conexión con un dispositivo.\n  inject [clave]     Inyecta un código criptográfico de acceso.\n",
                "Authorized commands:\n  help               Shows this help.\n  scan               Scans the internal network.\n  connect [name]     Establishes connection with a device.\n  inject [key]       Injects a cryptographic access code.\n",
                "Comandos autorizados:\n  help               Mostra esta ajuda.\n  scan               Escaneia a rede interna.\n  connect [nome]     Estabelece conexão com um dispositivo.\n  inject [chave]     Injeta um código criptográfico de acesso.\n",
                "Commandes autorisées :\n  help               Affiche cette aide.\n  scan               Analyse le réseau interne.\n  connect [nom]      Établit une connexion avec un appareil.\n  inject [clé]       Injecte un code d'accès cryptographique.\n",
                "Comandi autorizzati:\n  help               Mostra questo aiuto.\n  scan               Scansiona la rete interna.\n  connect [nome]     Stabilisce la connessione con un dispositivo.\n  inject [chiave]    Inietta un codice di accesso crittografico.\n",
                "Autorisierte Befehle:\n  help               Zeigt diese Hilfe an.\n  scan               Scant das interne Netzwerk.\n  connect [Name]     Stellt eine Verbindung mit einem Gerät her.\n  inject [Schlüssel] Injiziert einen kryptografischen Zugangscode.\n",
                "認可されたコマンド:\n  help               このヘルプを表示します。\n  scan               内部ネットワークをスキャンします。\n  connect [名前]     デバイスとの接続を確立します。\n  inject [キー]       暗号化されたアクセスコードを注入します。\n",
                "Разрешенные команды:\n  help               Показать эту справку.\n  scan               Сканировать внутреннюю сеть.\n  connect [имя]      Установить соединение с устройством.\n  inject [ключ]      Внедрить криптографический код доступа.\n"
            } },
            { "servers_cli_scan_out", new string[] {
                "Escaneando red interna...\nDispositivos detectados en subred:\n  [1] FIREWALL_SHIELD\n  [2] SERVIDOR_ALPHA (Coordenadas activas)\n  [3] TERMINAL_GUEST\n",
                "Scanning internal network...\nDevices detected in subnet:\n  [1] FIREWALL_SHIELD\n  [2] SERVIDOR_ALPHA (Active coordinates)\n  [3] TERMINAL_GUEST\n",
                "Escaneando rede interna...\nDispositivos detectados na sub-rede:\n  [1] FIREWALL_SHIELD\n  [2] SERVIDOR_ALPHA (Coordenadas ativas)\n  [3] TERMINAL_GUEST\n",
                "Analyse du réseau interne...\nAppareils détectés dans le sous-réseau :\n  [1] FIREWALL_SHIELD\n  [2] SERVIDOR_ALPHA (Coordonnées actives)\n  [3] TERMINAL_GUEST\n",
                "Scansione della rete interna in corso...\nDispositivi rilevati nella sottorete:\n  [1] FIREWALL_SHIELD\n  [2] SERVIDOR_ALPHA (Coordinate attive)\n  [3] TERMINAL_GUEST\n",
                "Scannen des internen Netzwerks...\nIm Subnetz erkannte Geräte:\n  [1] FIREWALL_SHIELD\n  [2] SERVIDOR_ALPHA (Aktive Koordinaten)\n  [3] TERMINAL_GUEST\n",
                "内部ネットワークをスキャン中...\nサブネット内で検出されたデバイス:\n  [1] FIREWALL_SHIELD\n  [2] SERVIDOR_ALPHA (アクティブな座標)\n  [3] TERMINAL_GUEST\n",
                "Сканирование внутренней сети...\nОбнаруженные устройства в подсети:\n  [1] FIREWALL_SHIELD\n  [2] SERVIDOR_ALPHA (Активные координаты)\n  [3] TERMINAL_GUEST\n"
            } },
            { "servers_cli_connect_success", new string[] {
                "Estableciendo túnel SSH seguro con SERVIDOR_ALPHA...\nCONEXIÓN ESTABLECIDA.\nSERVIDOR_ALPHA requiere autenticación en puerto 22.\nIntroduce la clave de acceso usando: inject [clave]\n",
                "Establishing secure SSH tunnel with SERVIDOR_ALPHA...\nCONNECTION ESTABLISHED.\nSERVIDOR_ALPHA requires authentication on port 22.\nEnter the access key using: inject [key]\n",
                "Estabelecendo túnel SSH seguro com SERVIDOR_ALPHA...\nCONEXÃO ESTABELECIDA.\nSERVIDOR_ALPHA requer autenticação na porta 22.\nInsira a chave de acesso usando: inject [chave]\n",
                "Établissement d'un tunnel SSH sécurisé avec SERVIDOR_ALPHA...\nCONNEXION ÉTABLIE.\nSERVIDOR_ALPHA requiert une authentification sur le port 22.\nSaisissez la clé d'accès en utilisant : inject [clé]\n",
                "Creazione di un tunnel SSH sicuro con SERVIDOR_ALPHA...\nCONNESSIONE STABILITA.\nSERVIDOR_ALPHA richiede l'autenticazione sulla porta 22.\nInserisci la chiave di accesso usando: inject [chiave]\n",
                "Sicherer SSH-Tunnel mit SERVIDOR_ALPHA wird aufgebaut...\nVERBINDUNG HERGESTELLT.\nSERVIDOR_ALPHA erfordert Authentifizierung auf Port 22.\nGeben Sie den Zugriffsschlüssel ein mit: inject [Schlüssel]\n",
                "SERVIDOR_ALPHA との安全な SSH トンネルを確立中...\n接続が確立されました。\nSERVIDOR_ALPHA はポート 22 での認証を必要とします。\n次の形式でアクセスキーを入力してください: inject [キー]\n",
                "Установка безопасного SSH-туннеля с SERVIDOR_ALPHA...\nСОЕДИНЕНИЕ УСТАНОВЛЕНО.\nSERVIDOR_ALPHA требует аутентификации на порту 22.\nВведите ключ доступа с помощью: inject [ключ]\n"
            } },
            { "servers_cli_connect_error", new string[] {
                "ERROR: Conexión denegada a '{0}'. Red no accesible.\n",
                "ERROR: Connection denied to '{0}'. Network not accessible.\n",
                "ERRO: Conexão negada a '{0}'. Rede não acessível.\n",
                "ERREUR : Connexion refusée à '{0}'. Réseau non accessible.\n",
                "ERRORE: Connessione negata a '{0}'. Rete non accessibile.\n",
                "FEHLER: Verbindung zu '{0}' verweigert. Netzwerk nicht erreichbar.\n",
                "エラー: '{0}' への接続が拒否されました。ネットワークにアクセスできません。\n",
                "ОШИБКА: Отказано в подключении к '{0}'. Сеть недоступна.\n"
            } },
            { "servers_cli_inject_no_connection", new string[] {
                "ERROR: Debes conectarte a un servidor primero con 'connect [servidor]'.\n",
                "ERROR: You must connect to a server first using 'connect [server]'.\n",
                "ERRO: Você deve se conectar a um servidor primero com 'connect [servidor]'.\n",
                "ERREUR : Vous devez d'abord vous connecter à un serveur avec 'connect [serveur]'.\n",
                "ERRORE: Devi prima connetterti a un server con 'connect [server]'.\n",
                "FEHLER: Sie müssen sich zuerst mit einem Server verbinden über 'connect [Server]'.\n",
                "エラー: まず 'connect [サーバー]' を使用してサーバーに接続する必要があります。\n",
                "ОШИБКА: Сначала необходимо подключиться к серверу с помощью 'connect [сервер]'.\n"
            } },
            { "servers_cli_inject_success", new string[] {
                "AUTENTICACIÓN EXITOSA.\nACCESO DE ADMINISTRADOR CONCEDIDO.\nINICIANDO EXTRACCIÓN DE REGISTROS DE SEGURIDAD...\n",
                "AUTHENTICATION SUCCESSFUL.\nADMINISTRATOR ACCESS GRANTED.\nSTARTING SECURITY LOGS EXTRACTION...\n",
                "AUTENTICAÇÃO BEM SUCEDIDA.\nACESSO DE ADMINISTRADOR CONCEDIDO.\nINICIANDO EXTRAÇÃO DE REGISTROS DE SEGURANÇA...\n",
                "AUTHENTIFICATION RÉUSSIE.\nACCÈS ADMINISTRATEUR AUTORISÉ.\nDÉBUT DE L'EXTRACTION DES LOGS DE SÉCURITÉ...\n",
                "AUTENTICAZIONE RIUSCITA.\nACCESSO DI AMMINISTRATORE CONSENTITO.\nAVVIO ESTRAZIONE REGISTRI DI SICUREZZA...\n",
                "AUTHENTIFIZIERUNG ERFOLGREICH.\nADMINISTRATOR-ZUGRIFF GEWÄHRT.\nSTART DER EXTRAKTION DER SICHERHEITSPROTOKOLLE...\n",
                "認証に成功しました。\n管理者アクセスが許可されました。\nセキュリティログの抽出を開始中...\n",
                "АУТЕНТИФИКАЦИЯ УСПЕШНА.\nДОСТУП АДМИНИСТРАТОРА ПРЕДОСТАВЛЕН.\nЗАПУСК ИЗВЛЕЧЕНИЯ ЖУРНАЛОВ БЕЗОПАСНОСТИ...\n"
            } },
            { "servers_cli_inject_error", new string[] {
                "AUTENTICACIÓN FALLIDA para clave '{0}'. Intento registrado.\n",
                "AUTHENTICATION FAILED for key '{0}'. Attempt registered.\n",
                "AUTENTICAÇÃO FALHOU para a chave '{0}'. Tentativa registrada.\n",
                "ÉCHEC D'AUTHENTIFICATION pour la clé '{0}'. Tentative enregistrée.\n",
                "AUTENTICAZIONE FALLITA per la chiave '{0}'. Tentativo registrato.\n",
                "AUTHENTIFIZIERUNG FEHLGESCHLAGEN für Schlüssel '{0}'. Versuch registriert.\n",
                "キー '{0}' の認証に失敗しました。試行が記録されました。\n",
                "АУТЕНТИФИКАЦИЯ НЕУДАЧНА для ключа '{0}'. Попытка зарегистрирована.\n"
            } },
            { "servers_cli_unknown_command", new string[] {
                "Comando '{0}' no reconocido. Escribe 'help' para ver opciones.\n",
                "Command '{0}' not recognized. Type 'help' to see options.\n",
                "Comando '{0}' não reconhecido. Digite 'help' para ver opções.\n",
                "Commande '{0}' non reconnue. Tapez 'help' pour voir les options.\n",
                "Comando '{0}' non riconosciuto. Digita 'help' per vedere le opzioni.\n",
                "Befehl '{0}' nicht erkannt. Geben Sie 'help' ein, um Optionen anzuzeigen.\n",
                "コマンド '{0}' は認識されません。オプションを表示するには 'help' と入力してください。\n",
                "Команда '{0}' не распознана. Введите 'help' для просмотра доступных вариантов.\n"
            } },
            { "servers_firewall_intrusion", new string[] {
                "¡RASTREADO POR EL CORTAFUEGOS! Penalización: -180s al tiempo global.",
                "TRACED BY FIREWALL! Penalty: -180s to global time.",
                "RASTREADO PELO CORTA-FOGO! Penalidade: -180s ao tempo global.",
                "TRACÉ PAR LE PARE-FEU ! Pénalité : -180s sur le temps global.",
                "TRACCIATO DAL FIREWALL! Penalità: -180s al tempo globale.",
                "VOM FIREWALL ZURÜCKVERFOLGT! Strafe: -180s auf die Gesamtzeit.",
                "ファイアウォールによって追跡されました！ペナルティ: グローバル時間から -180秒。",
                "ОТСЛЕЖЕНО ФАЙРВОЛОМ! Штраф: -180с от общего времени."
            } },
            { "servers_intrusion_title", new string[] {
                "Intrusión Completa",
                "Intrusion Complete",
                "Intrusão Completa",
                "Intrusion Complète",
                "Intrusione Completa",
                "Intrusion vollständig",
                "侵入完了",
                "Вторжение завершено"
            } },
            { "servers_cli_log_text", new string[] {
                "MISIÓN PARCIAL COMPLETA. APAGADO COMPLETO REQUERIDO EN SALA DE CONTROL.",
                "PARTIAL MISSION COMPLETE. FULL SHUTDOWN REQUIRED IN CONTROL ROOM.",
                "MISSÃO PARCIAL COMPLETA. DESLIGAMENTO COMPLETO REQUERIDO NA SALA DE CONTROLE.",
                "MISSION PARTIELLE COMPLÈTE. ARRÊT COMPLET REQUIS DANS LA SALLE DE CONTRÔLE.",
                "MISSIONE PARZIALE COMPLETATA. SPEGNIMENTO COMPLETO RICHIESTO NELLA SALA DI CONTROLLO.",
                "TEILMISSION ABGESCHLOSSEN. VOLLSTÄNDIGE ABSCHALTUNG IM KONTROLLRAUM ERFORDERLICH.",
                "部分ミッション完了。コントロールルームで完全なシャットダウンが必要です。",
                "ЧАСТИЧНАЯ МИССИЯ ЗАВЕРШЕНА. ТРЕБУЕТСЯ ПОЛНОЕ ВЫКЛЮЧЕНИЕ В КОМНАТЕ УПРАВЛЕНИЯ."
            } },
            { "servers_cli_extracted_alert", new string[] {
                "LOGS EXTRAÍDOS: SECUENCIA DE CONTROL REVELADA EN LOS REGISTROS.",
                "LOGS EXTRACTED: CONTROL SEQUENCE REVEALED IN THE RECORDS.",
                "LOGS EXTRAÍDOS: SEQUÊNCIA DE CONTROLE REVELADA NOS REGISTROS.",
                "LOGS EXTRAITS : SÉQUENCE DE CONTRÔLE RÉVÉLÉE DANS LES ENREGISTREMENTS.",
                "REGISTRI ESTRATTI: SEQUENZA DI CONTROLLO RIVELATA NEI REGISTRI.",
                "PROTOKOLLE EXTRAHIERT: STEUERUNGSREIHENFOLGE IN DEN PROTOKOLLEN ENTHÜLLT.",
                "ログが抽出されました：レコード内に制御シーケンスが明らかになりました。",
                "ЖУРНАЛЫ ИЗВЛЕЧЕНЫ: ПОСЛЕДОВАТЕЛЬНОСТЬ УПРАВЛЕНИЯ РАСКРЫТА В ЗАПИСЯХ."
            } },
            { "control_narrative", new string[] {
                "Corta el suministro eléctrico de la bóveda.\nConecta los cables correctos y activa la secuencia de botones.",
                "Cut the vault power supply.\nConnect the correct cables and activate the button sequence.",
                "Corte o fornecimento de energia da abóboda.\nConecte os cabos corretos e ative a sequência de botões.",
                "Coupez l'alimentation de la chambre forte.\nConnectez les bons câbles et activez la séquence de boutons.",
                "Interrompi l'alimentazione della cassaforte.\nConnetti i cavi corretti e attiva la sequenza di pulsanti.",
                "Trennen Sie die Stromversorgung des Tresors.\nVerbinden Sie die richtigen Kabel und aktivieren Sie die Tastenreihenfolge.",
                "保管庫の電源を切ります。\n正しいケーブルを接続し、ボタンシーケンスをアクティブにします。",
                "Отключите электроснабжение хранилища.\nПодключите правильные кабели и активируйте последовательность кнопок."
            } },
            { "control_state_initial", new string[] {
                "Conecta: Rojo (Caliente) → C | Azul (Frío) → A | Verde (Medio) → B",
                "Connect: Red (Hot) → C | Blue (Cold) → A | Green (Medium) → B",
                "Conecte: Vermelho (Quente) → C | Azul (Frio) → A | Verde (Médio) → B",
                "Connectez : Rouge (Chaud) → C | Bleu (Froid) → A | Vert (Moyen) → B",
                "Connetti: Rosso (Caldo) → C | Blu (Freddo) → A | Verde (Medio) → B",
                "Verbinden: Rot (Heiß) → C | Blau (Kalt) → A | Grün (Mittel) → B",
                "接続: 赤 (熱) → C | 青 (冷) → A | 緑 (中) → B",
                "Подключение: Красный (Горячий) → C | Синий (Холодный) → A | Зеленый (Средний) → B"
            } },
            { "control_lock", new string[] {
                "⚠ BOTONERA BLOQUEADA SIN FLUJO DE ENERGÍA",
                "⚠ KEYPAD LOCKED WITHOUT POWER FLOW",
                "⚠ TECLADO BLOQUEADO SEM FLUXO DE ENERGIA",
                "⚠ CLAVIER BLOQUÉ SANS COURANT ÉLECTRIQUE",
                "⚠ TASTIERA BLOCCATA SENZA FLUSSO DI ENERGIA",
                "⚠ TASTENFELD OHNE STROMFLUSS GESPERRT",
                "⚠ 電源フローがないためキーパッドがロックされています",
                "⚠ ПАНЕЛЬ ЗАБЛОКИРОВАНА БЕЗ ПОДАЧИ ЭНЕРГИИ"
            } },
            { "control_unlock", new string[] {
                "⚡ FLUJO ELÉCTRICO DESACTIVADO. BOTONERA ACTIVA.",
                "⚡ POWER FLOW DEACTIVATED. KEYPAD ACTIVE.",
                "⚡ FLUXO DE ENERGIA DESATIVADO. TECLADO ATIVO.",
                "⚡ COURANT DÉSACTIVÉ. CLAVIER ACTIF.",
                "⚡ FLUSSO DI ENERGIA DISATTIVATO. TASTIERA ATTIVA.",
                "⚡ STROMFLUSS DEAKTIVIERT. TASTENFELD AKTIV.",
                "⚡ 電源フロー無効。キーパッド有効。",
                "⚡ ПОДАЧА ЭНЕРГИИ ОТКЛЮЧЕНА. ПАНЕЛЬ АКТИВНА."
            } },
            { "control_code_accepted", new string[] {
                "SECUENCIA DE APAGADO ACEPTADA. BÓVEDA INESTABLE. ¡ESCAPE!",
                "SHUTDOWN SEQUENCE ACCEPTED. VAULT UNSTABLE. ESCAPE!",
                "SEQUÊNCIA DE DESLIGAMENTO ACEITA. ABÓBODA INSTÁVEL. ESCAPE!",
                "SÉQUENCE D'ARRÊT ACCEPTÉE. CHAMBRE INSTABLE. ÉCHAPPEZ-VOUS !",
                "SEQUENZA DI SPEGNIMENTO ACCETTATA. CASSAFORTE INSTABILE. FUGGI!",
                "ABSCHALTREIHENFOLGE AKZEPTIERT. TRESOR INSTABIL. FLIEHEN!",
                "シャットダウンシーケンスが承認されました。保管庫が不安定です。脱出してください！",
                "ПОСЛЕДОВАТЕЛЬНОСТЬ ВЫКЛЮЧЕНИЯ ПРИНЯТА. ХРАНИЛИЩЕ НЕСТАБИЛЬНО. БЕГИТЕ!"
            } },
            { "control_sequence_label", new string[] {
                "SECUENCIA: [ {0} ]",
                "SEQUENCE: [ {0} ]",
                "SEQUÊNCIA: [ {0} ]",
                "SÉQUENCE : [ {0} ]",
                "SEQUENZA: [ {0} ]",
                "REIHENFOLGE: [ {0} ]",
                "シーケンス: [ {0} ]",
                "ПОСЛЕДОВАТЕЛЬНОСТЬ: [ {0} ]"
            } },
            { "control_cables_connected", new string[] {
                "Suministro eléctrico principal cortado. Introduce la secuencia de botones.",
                "Main power supply cut. Enter the button sequence.",
                "Fornecimento elétrico principal cortado. Insira a sequência de botões.",
                "Alimentation principale coupée. Saisissez la séquence de boutons.",
                "Alimentazione principale interrotta. Inserisci la sequenza di pulsanti.",
                "Hauptstromversorgung unterbrochen. Geben Sie die Tastenreihenfolge ein.",
                "主電源が切断されました。ボタンシーケンスを入力してください。",
                "Главное электроснабжение отключено. Введите последовательность кнопок."
            } },
            { "vault_narrative", new string[] {
                "¡Última oportunidad! El sistema de autodestrucción ha bloqueado la esclusa.\nResuelve el puzzle y descifra el código final antes de que se selle.",
                "Last chance! The self-destruct system has locked the airlock.\nSolve the puzzle and decode the final code before it seals.",
                "Última chance! O sistema de autodestruição bloqueou a eclusa.\nResolva o quebra-cabeça e decifre o código final antes que ela sele.",
                "Dernière chance ! Le système d'autodestruction a bloqué le sas.\nRésolvez le puzzle et décryptez le code final avant qu'il ne se scelle.",
                "Ultima occasione! Il sistema di autodistruzione ha bloccato la camera d'equilibrio.\nRisolvi il puzzle e decifra il codice finale prima che si sigilli.",
                "Letzte Chance! Das Selbstzerstörungssystem hat die Schleuse verriegelt.\nLösen Sie das Rätsel und entziffern Sie den Endcode, bevor sie sich schließt.",
                "ラストチャンス！自己破壊システムがエアロックをロックしました。\n封印される前にパズルを解き、最終コードを解読してください。",
                "Последний шанс! Система самоуничтожения заблокировала шлюз.\nРешите головоломку и расшифруйте финальный код, пока он не загерметизировался."
            } },
            { "vault_timer_label", new string[] {
                "⚠ LA BÓVEDA SE SELLARÁ EN {0} SEGUNDOS.",
                "⚠ THE VAULT WILL SEAL IN {0} SECONDS.",
                "⚠ A ABÓBODA SE SELARÁ EM {0} SEGUNDOS.",
                "⚠ LA CHAMBRE FORTE SE SCELLERA DANS {0} SECONDES.",
                "⚠ LA CASSAFORTE SI SIGILLERÀ TRA {0} SECONDI.",
                "⚠ DER TRESOR WIRD IN {0} SEKUNDEN VERSCHLOSSEN.",
                "⚠ 保管庫は{0}秒後に封印されます。",
                "⚠ ХРАНИЛИЩЕ БУДЕТ ЗАГЕРMЕТИЗИРОВАНО ЧЕРЕЗ {0} СЕКУНД."
            } },
            { "vault_verify", new string[] {
                "VERIFICAR PUZZLE",
                "VERIFY PUZZLE",
                "VERIFICAR PUZZLE",
                "VÉRIFIER LE PUZZLE",
                "VERIFICA PUZZLE",
                "RÄTSEL PRÜFEN",
                "パズル確認",
                "ПРОВЕРИТЬ ПАЗЛ"
            } },
            { "vault_auto", new string[] {
                "AUTO-RESOLVER",
                "AUTO-SOLVE",
                "AUTO-RESOLVER",
                "AUTO-RÉSOLUTION",
                "AUTO-RISOLVI",
                "AUTO-LÖSEN",
                "自動解決",
                "АВТО-РЕШЕНИЕ"
            } },
            { "vault_open_btn", new string[] {
                "ABRIR BÓVEDA",
                "OPEN VAULT",
                "ABRIR ABÓBODA",
                "OUVRIR LA CHAMBRE",
                "APRI CASSAFORTE",
                "TRESOR ÖFFNEN",
                "保管庫を開ける",
                "ОТКРЫТЬ ХРАНИЛИЩЕ"
            } },
            { "vault_code_placeholder", new string[] {
                "CÓDIGO",
                "CODE",
                "CÓDIGO",
                "CODE",
                "CODICE",
                "CODE",
                "コード",
                "КОД"
            } },
            { "vault_solved_state", new string[] {
                "⚡ PUZZLE CORRECTAMENTE RECONSTRUIDO.\nDescifra el código para abrir la esclusa.",
                "⚡ PUZZLE CORRECTLY RECONSTRUCTED.\nDecode the code to open the airlock.",
                "⚡ QUEBRA-CABEÇA CORRETAMENTE RECONSTRUÍDO.\nDecifre o código para abrir a eclusa.",
                "⚡ PUZZLE CORRECTEMENT RECONSTITUÉ.\nDécryptez le code pour ouvrir le sas.",
                "⚡ PUZZLE CORRETTAMENTE RICOSTRUITO.\nDecifra il codice per aprire la camera d'equilibrio.",
                "⚡ RÄTSEL KORREKT REKONSTRUIERT.\nEntziffern Sie den Code, um die Schleuse zu öffnen.",
                "⚡ パズルが正しく再構成されました。\nエアロックを開けるためにコードを解読してください。",
                "⚡ ПАЗЛ УСПЕШНО ВОССТАНОВЛЕН.\nРасшифруйте код, чтобы открыть шлюз."
            } },
            { "vault_unaligned_state", new string[] {
                "PUZZLE DESALINEADO. CONTINÚA REORDENANDO.",
                "UNALIGNED PUZZLE. KEEP REORDERING.",
                "QUEBRA-CABEÇA DESALINHADO. CONTINUE REORDENANDO.",
                "PUZZLE DÉSALIGNÉ. CONTINUEZ À RÉORDONNER.",
                "PUZZLE DISALLINEATO. CONTINUA A RIORDINARE.",
                "FEHLANGEPASSTES RÄTSEL. WEITER REIHENFOLGE ÄNDERN.",
                "整列されていないパズル。並び替えを続けてください。",
                "ПАЗЛ НЕ ВЫРОВНЕН. ПРОДОЛЖАЙТЕ ПЕРЕСТАВЛЯТЬ."
            } },
            { "vault_incorrect_code", new string[] {
                "CÓDIGO DE ACCESO INCORRECTO. INTENTA DE NUEVO.",
                "INCORRECT ACCESS CODE. TRY AGAIN.",
                "CÓDIGO DE ACESSO INCORRETO. TENTE NOVAMENTE.",
                "CODE D'ACCÈS INCORRECT. RÉESSAYEZ.",
                "CODICE DI ACCESSO ERRATO. RIPROVA.",
                "FALSCHER ZUGANGSCODE. VERSUCHEN SIE ES ERNEUT.",
                "アクセスコードが正しくありません。もう一度お試しください。",
                "НЕВЕРНЫЙ КОД ДОСТУПА. ПОПРОБУЙТЕ СНОВА."
            } },
            { "vault_open_state", new string[] {
                "🔒 BÓVEDA ABIERTA. ESCAPE EXITOSO.",
                "🔒 VAULT OPEN. ESCAPE SUCCESSFUL.",
                "🔒 ABÓBODA ABERTA. ESCAPE BEM SUCEDIDO.",
                "🔒 CHAMBRE OUVERTE. ÉCHAPPE RÉUSSIE.",
                "🔒 CASSAFORTE APERTA. FUGA RIUSCITA.",
                "🔒 TRESOR GEÖFFNET. FLUCHT ERFOLGREICH.",
                "🔒 保管庫開口。脱出成功。",
                "🔒 ХРАНИЛИЩЕ ОТКРЫТО. ПОБЕГ УСПЕШЕН."
            } },
            { "vault_instructions", new string[] {
                "Haz clic en dos piezas para intercambiarlas.",
                "Click on two pieces to swap them.",
                "Clique em duas peças para trocá-las.",
                "Cliquez sur deux pièces pour les échanger.",
                "Fai clic su due pezzi per scambiarli.",
                "Klicken Sie auf zwei Teile, um sie zu tauschen.",
                "2つのピースをクリックして入れ替えます。",
                "Нажмите на две детали, чтобы поменять их местами."
            } },
            { "vault_warning_unresolved", new string[] {
                "Debes reconstruir el puzzle de la esclusa primero para poder leer el código.",
                "You must reconstruct the airlock puzzle first to read the code.",
                "Você deve reconstruir o quebra-cabeça da eclusa primeiro para ler o código.",
                "Vous devez d'abord reconstituer le puzzle du sas pour lire le code.",
                "Devi prima ricostruire il puzzle della camera d'equilibrio per leggere il codice.",
                "Sie müssen zuerst das Schleusenrätsel reconstruieren, um den Code zu lesen.",
                "コードを読み取るには、まずエアロックのパズルを再構成する必要があります。",
                "Сначала необходимо собрать пазл шлюза, чтобы прочитать код."
            } },
            { "vault_warning_unresolved_title", new string[] {
                "Puzzle No Resuelto",
                "Puzzle Unresolved",
                "Quebra-cabeça não resolvido",
                "Puzzle non résolu",
                "Puzzle non risolto",
                "Rätsel ungelöst",
                "パズル未解決",
                "Головоломка не решена"
            } },
            { "vault_code_readable", new string[] {
                "CÓDIGO DE EXTRACCIÓN LEGIBLE.\nDecodificación César -3 requerida.",
                "EXTRACTION CODE READABLE.\nCaesar -3 Decryption required.",
                "CÓDIGO DE EXTRAÇÃO LEGÍVEL.\nDecodificação César -3 requerida.",
                "CODE D'EXTRACTION LISIBLE.\nDécryptage César -3 requis.",
                "CODICE DI ESTRAZIONE LEGGIBILE.\nDecodifica Cesare -3 richiesta.",
                "EXTRAKTIONSCODE LESBAR.\nCaesar -3 Decodierung erforderlich.",
                "抽出コードが読み取り可能です。\nシーザー -3 デコードが必要です。",
                "КОД ИЗВЛЕЧЕНИЯ ЧИТАЕМЫЙ.\nТребуется расшифровка Цезарь -3."
            } },
            { "vault_helper_guide", new string[] {
                "Guía de Decodificación (César -3):\nD➔A | K➔H | P➔M | Q➔N\nR➔O | S➔P | W➔T\nEjemplo: SKDQWRP ➔ P H A N T O M",
                "Decryption Guide (Caesar -3):\nD➔A | K➔H | P➔M | Q➔N\nR➔O | S➔P | W➔T\nExample: SKDQWRP ➔ P H A N T O M",
                "Guia de Decodificação (César -3):\nD➔A | K➔H | P➔M | Q➔N\nR➔O | S➔P | W➔T\nExemplo: SKDQWRP ➔ P H A N T O M",
                "Guide de décryptage (César -3) :\nD➔A | K➔H | P➔M | Q➔N\nR➔O | S➔P | W➔T\nExemple : SKDQWRP ➔ P H A N T O M",
                "Guida alla decodifica (Cesare -3):\nD➔A | K➔H | P➔M | Q➔N\nR➔O | S➔P | W➔T\nEsempio: SKDQWRP ➔ P H A N T O M",
                "Entschlüsselungsanleitung (Caesar -3):\nD➔A | K➔H | P➔M | Q➔N\nR➔O | S➔P | W➔T\nBeispiel: SKDQWRP ➔ P H A N T O M",
                "復号ガイド (シーザー -3):\nD➔A | K➔H | P➔M | Q➔N\nR➔O | S➔P | W➔T\n例: SKDQWRP ➔ P H A N T O M",
                "Руководство по расшифровке (Цезарь -3):\nD➔A | K➔H | P➔M | Q➔N\nR➔O | S➔P | W➔T\nПример: SKDQWRP ➔ P H A N T O M"
            } },
            { "vault_gameover_reason", new string[] {
                "LA BÓVEDA SE SELLÓ POR COMPLETO. MISIÓN FALLIDA.",
                "THE VAULT SEALED COMPLETELY. MISSION FAILED.",
                "A ABÓBODA SE SELOU COMPLETAMENTE. MISSÃO FALHOU.",
                "LA SAS S'EST COMPLETEMENT SCELLÉ. MISSION ÉCHOUÉE.",
                "LA CASSAFORTE SI È SIGILLATA COMPLETAMENTE. MISSIONE FALLITA.",
                "DER TRESOR WURDE VOLLSTÄNDIG VERSCHLOSSEN. MISSION FEHLGESCHLAGEN.",
                "保管庫は完全に封印されました。ミッション失敗。",
                "ХРАНИЛИЩЕ ПОЛНОСТЬЮ ЗАГЕРМЕТИЗИРОВАНО. МИССИЯ ПРОВАЛЕНА."
            } },
            { "victory_title", new string[] {
                "MISIÓN COMPLETADA CON ÉXITO",
                "MISSION ACCOMPLISHED SUCCESSFULLY",
                "MISSÃO COMPLETADA COM SUCESSO",
                "MISSION ACCOMPLIE AVEC SUCCÈS",
                "MISSIONE COMPLETATA CON SUCCESSO",
                "MISSION ERFOLGREICH ABGESCHLOSSEN",
                "ミッションが正常に完了しました",
                "МИССИЯ УСПЕШНО ЗАВЕРШЕНА"
            } },
            { "victory_agent", new string[] {
                "Agente: {0}",
                "Agent: {0}",
                "Agente: {0}",
                "Agent : {0}",
                "Agente: {0}",
                "Agent: {0}",
                "エージェント: {0}",
                "Агент: {0}"
            } },
            { "victory_time", new string[] {
                "Tiempo Restante: {0}s",
                "Time Remaining: {0}s",
                "Tempo Restante: {0}s",
                "Temps restant : {0}s",
                "Tempo Rimasto: {0}s",
                "Verbleibende Zeit: {0}s",
                "残り時間: {0}秒",
                "Оставшееся время: {0}с"
            } },
            { "victory_hints", new string[] {
                "Pistas Usadas: {0}/3",
                "Hints Used: {0}/3",
                "Pistas Usadas: {0}/3",
                "Indices utilisés : {0}/3",
                "Indizi Usati: {0}/3",
                "Verwendete Hinweise: {0}/3",
                "使用したヒント: {0}/3",
                "Использовано подсказок: {0}/3"
            } },
            { "victory_score", new string[] {
                "Puntuación Final: {0}",
                "Final Score: {0}",
                "Pontuação Final: {0}",
                "Score final : {0}",
                "Punteggio Finale: {0}",
                "Endpunktzahl: {0}",
                "最終スコア: {0}",
                "Итоговый счет: {0}"
            } },
            { "victory_rank", new string[] {
                "Rango: {0}",
                "Rank: {0}",
                "Classificação: {0}",
                "Rang : {0}",
                "Rango: {0}",
                "Rang: {0}",
                "ランク: {0}",
                "Ранг: {0}"
            } },
            { "rank_elite", new string[] {
                "★★★ (AGENTE DE ÉLITE)",
                "★★★ (ELITE AGENT)",
                "★★★ (AGENTE DE ELITE)",
                "★★★ (AGENT D'ÉLITE)",
                "★★★ (AGENTE D'ELITE)",
                "★★★ (ELITE-AGENT)",
                "★★★ (エリートエージェント)",
                "★★★ (ЭЛИТНЫЙ АГЕНТ)"
            } },
            { "rank_field", new string[] {
                "★★☆ (AGENTE DE CAMPO)",
                "★★☆ (FIELD AGENT)",
                "★★☆ (AGENTE DE CAMPO)",
                "★★☆ (AGENT DE TERRAIN)",
                "★★☆ (AGENTE OPERATIVO)",
                "★★☆ (FELDAGENT)",
                "★★☆ (フィールドエージェント)",
                "★★☆ (ОПЕРАТИВНИК)"
            } },
            { "rank_rookie", new string[] {
                "★☆☆ (AGENTE RECLUTA)",
                "★☆☆ (ROOKIE AGENT)",
                "★☆☆ (AGENTE RECRUTA)",
                "★☆☆ (AGENT RECRUE)",
                "★☆☆ (AGENTE RECLUTA)",
                "★☆☆ (REKRUTENAGENT)",
                "★☆☆ (ルーキーエージェント)",
                "★☆☆ (АГЕНТ-РЕКРУТ)"
            } },
            { "victory_play_again", new string[] {
                "REPETIR MISIÓN",
                "PLAY AGAIN",
                "JOGAR NOVAMENTE",
                "REJOUER",
                "GIOCA ANCORA",
                "NOCHMAL SPIELEN",
                "もう一度プレイ",
                "ИГРАТЬ СНОВА"
            } },
            { "gameover_title", new string[] {
                "FIN DE LA PARTIDA",
                "GAME OVER",
                "FIM DE JOGO",
                "PARTIE TERMINÉE",
                "GAME OVER",
                "SPIEL VORBEI",
                "ゲームオーバー",
                "ИГРА ОКОНЧЕНА"
            } },
            { "gameover_retry", new string[] {
                "REINTENTAR DESDE EL INICIO",
                "RETRY FROM START",
                "TENTAR NOVAMENTE DO INÍCIO",
                "RÉESSAYER DEPUIS LE DÉBUT",
                "RIPROVA DALL'INIZIO",
                "VON VORNE VERSUCHEN",
                "最初からやり直す",
                "ПОПРОБОВАТЬ СНАЧАЛА"
            } },
            { "gameover_menu", new string[] {
                "MENÚ PRINCIPAL",
                "MAIN MENU",
                "MENU PRINCIPAL",
                "MENU PRINCIPAL",
                "MENU PRINCIPALE",
                "HAUPTMENÜ",
                "メインメニュー",
                "ГЛАВНОЕ МЕНЮ"
            } },
            { "gameover_score", new string[] {
                "Puntuación: 0",
                "Score: 0",
                "Pontuação: 0",
                "Score : 0",
                "Punteggio: 0",
                "Punktzahl: 0",
                "スコア: 0",
                "Счет: 0"
            } },
            { "gameover_timeout_reason", new string[] {
                "EL TIEMPO SE HA AGOTADO. MISIÓN FALLIDA.",
                "TIME HAS EXPIRED. MISSION FAILED.",
                "O TEMPO ESGOTOU-SE. MISSÃO FALHOU.",
                "LE TEMPS EST ÉCOULÉ. MISSION ÉCHOUÉE.",
                "IL TEMPO È SCADUTO. MISSIONE FALLITA.",
                "DIE ZEIT IST ABGELAUFEN. MISSION FEHLGESCHLAGEN.",
                "制限時間が終了しました。ミッション失敗。",
                "ВРЕМЯ ИСТЕКЛО. МИССИЯ ПРОВАЛЕНА."
            } },
            { "hint_limit_title", new string[] {
                "Límite Excedido",
                "Limit Exceeded",
                "Limite Excedido",
                "Limite Dépassée",
                "Limite Superato",
                "Limit überschritten",
                "制限超過",
                "Превышен лимит"
            } },
            { "save_confirm", new string[] {
                "Partida guardada correctamente.",
                "Game saved successfully.",
                "Jogo salvo com sucesso.",
                "Partie sauvegardée avec succès.",
                "Partita salvata correttamente.",
                "Spiel erfolgreich gespeichert.",
                "ゲームが正常に保存されました。",
                "Игра успешно сохранена."
            } },
            { "save_confirm_title", new string[] {
                "Guardado Exitoso",
                "Save Successful",
                "Salvo com Sucesso",
                "Sauvegarde réussie",
                "Salvataggio Riuscito",
                "Speichern erfolgreich",
                "保存成功",
                "Сохранение успешно"
            } },
            { "hint_limit", new string[] {
                "Has agotado las 3 pistas disponibles para esta misión.",
                "You have exhausted the 3 hints available for this mission.",
                "Você esgotou as 3 pistas disponíveis para esta missão.",
                "Vous avez épuisé les 3 indices disponibles pour cette mission.",
                "Hai esaurito i 3 indizi disponibili per questa missione.",
                "Sie haben die 3 für diese Mission verfügbaren Hinweise aufgebraucht.",
                "このミッションで利用可能な3つのヒントを使い果たしました。",
                "Вы исчерпали 3 подсказки, доступные для этой миссии."
            } },
            { "hint_title", new string[] {
                "PISTA REVELADA (Penalización: -120s) - Pista {0}/3",
                "HINT REVEALED (Penalty: -120s) - Hint {0}/3",
                "PISTA REVELADA (Penalidade: -120s) - Hint {0}/3",
                "INDICE RÉVÉLÉ (Pénalité : -120s) - Indice {0}/3",
                "INDIZIO RIVELATO (Penalità: -120s) - Indizio {0}/3",
                "HINWEIS ENTHÜLLT (Strafe: -120s) - Hinweis {0}/3",
                "明かされたヒント (ペナルティ: -120秒) - ヒント {0}/3",
                "ПОДСКАЗКА РАСКРЫТА (Штраф: -120с) - Подсказка {0}/3"
            } },
            { "hint_room_1", new string[] {
                "El mensaje está en puntos y rayas. Busca en el cuadro.",
                "The message is in dots and dashes. Look at the painting.",
                "A mensagem está em pontos e traços. Olhe para o quadro.",
                "Le message est en points et en tirets. Regardez le tableau.",
                "Il messaggio è in punti e trattini. Guarda il quadro.",
                "Die Nachricht besteht aus Punkten und Strichen. Schauen Sie auf das Bild.",
                "メッセージはドットとダッシュです。絵画を見てください。",
                "Сообщение состоит из точек и тире. Посмотрите на картину."
            } },
            { "hint_room_2", new string[] {
                "El documento tiene partes numeradas. Sigue la secuencia lógica.",
                "The document has numbered parts. Follow the logical sequence.",
                "O documento tem partes numeradas. Siga a sequência lógica.",
                "Le document contient des parties numérotées. Suivez la séquence logique.",
                "Il documento ha parti numerate. Segui la sequenza logica.",
                "Das Dokument hat nummerierte Teile. Folgen Sie der logischen Reihenfolge.",
                "ドキュメントには番号付きのパーツがあります。論理的なシーケンスに従ってください。",
                "Документ состоит из пронумерованных частей. Следуйте логической последовательности."
            } },
            { "hint_room_3", new string[] {
                "Recuerda la clave que encontraste en los archivos de la oficina.",
                "Remember the key you found in the office files.",
                "Lembre-se da chave que você encontrou nos arquivos do escritório.",
                "Rappelez-vous de la clé trouvée dans les fichiers du bureau.",
                "Ricorda la chiave che hai trovato nei file dell'ufficio.",
                "Erinnern Sie sich an den Schlüssel, den Sie in den Büroakten gefunden haben.",
                "オフィスのファイルで見つけたキーを思い出してください。",
                "Вспомните ключ, который вы нашли в офисных файлах."
            } },
            { "hint_room_4", new string[] {
                "La secuencia la viste en los logs del servidor. Los cables tienen un orden lógico: frío al principio, caliente al final.",
                "You saw the sequence in the server logs. The cables have a logical order: cold at start, hot at the end.",
                "Você viu a sequência nos logs del servidor. Os cabos têm uma ordem lógica: frio no início, quente no final.",
                "Vous avez vu la séquence dans les logs du serveur. Les câbles ont un ordre logique : froid au début, chaud à la fin.",
                "Hai visto la sequenza nei log del server. I cavi hanno un ordine logico: freddo all'inizio, caldo alla fine.",
                "Sie haben die Reihenfolge in den Serverprotokollen gesehen. Die Kabel haben eine logische Reihenfolge: kalt am Anfang, heiß am Ende.",
                "サーバーログでシーケンスを見ました。ケーブルには論理的な順序があります：最初は冷たく、最後は熱いです。",
                "Вы видели последовательность в логах сервера. Кабели имеют логический порядок: холодный в начале, горячий в конце."
            } },
            { "hint_room_5", new string[] {
                "El texto del puzzle está cifrado igual que el código que encontraste al inicio.",
                "The text of the puzzle is encrypted the same way as the code you found at the start.",
                "O texto do quebra-cabeça está criptografado da mesma forma que o código encontrado no início.",
                "Le texte du puzzle est crypté de la même manière que le code trouvé au début.",
                "Il testo del puzzle è crittografato allo stesso modo del codice trovato all'inizio.",
                "Der Rätseltext ist genauso verschlüsselt wie der Code, den Sie zu Beginn gefunden haben.",
                "パズルのテキストは、最初に見つけたコードと同じ方法で暗号化されています。",
                "Текст головоломки зашифрован так же, как и код, найденный в начале."
            } },
            { "hint_default", new string[] {
                "Busca pistas a tu alrededor.",
                "Look for hints around you.",
                "Procure por pistas ao seu redor.",
                "Cherchez des indices autour de vous.",
                "Cerca indizi intorno a te.",
                "Suchen Sie nach Hinweisen in Ihrer Umgebung.",
                "周囲のヒントを探してください。",
                "Ищите подсказки вокруг себя."
            } }
        };

        public static string GetText(string key)
        {
            if (Translations.TryGetValue(key, out string[]? arr))
            {
                int idx = (int)CurrentLanguage;
                if (idx >= 0 && idx < arr.Length)
                {
                    return arr[idx];
                }
            }
            return key;
        }
    }
}
