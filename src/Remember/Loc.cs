using System.Collections.Generic;

namespace Remember;

public enum Language { PortugueseBrazil, Japanese, English, German, French }

public static class Loc
{
    public static Language Current = Language.PortugueseBrazil;

    public static readonly string[] LanguageNames = { "Português (Brasil)", "日本語", "English", "Deutsch", "Français" };

    // Order of each array: pt-BR, ja, en, de, fr
    public static readonly IReadOnlyDictionary<string, string[]> Table = new Dictionary<string, string[]>
    {
        // Thoughts: first person, as the character would think them.
        ["gear"] = new[] { "Devo consertar meus equipamentos.", "装備を修理しないと。", "I should repair my gear.", "Ich sollte meine Ausrüstung reparieren.", "Je devrais réparer mon équipement." },
        ["squadMission"] = new[] { "Acho que meu Adventurer Squadron já voltou da missão.", "冒険者小隊、そろそろ任務から戻ったかな。", "I think my Adventurer Squadron is back from its mission.", "Ich glaube, mein Trupp ist vom Einsatz zurück.", "Je crois que mon escouade est rentrée de mission." },
        ["squadTraining"] = new[] { "Acho que meu esquadrão já terminou o treinamento.", "小隊の訓練、もう終わった頃かな。", "My squadron must have finished training by now.", "Mein Trupp müsste inzwischen mit dem Training fertig sein.", "Mon escouade doit avoir fini son entraînement." },
        ["retainer"] = new[] { "Acho que meus ajudantes já voltaram: {0}.", "リテイナーたちが戻った頃かな：{0}", "I think my retainers are back: {0}.", "Ich glaube, meine Gehilfen sind zurück: {0}.", "Je crois que mes servants sont rentrés : {0}." },
        ["voyage"] = new[] { "Acho que nossas embarcações já voltaram: {0}.", "うちの探索船、もう帰ってきたかな：{0}", "I think our company vessels are back: {0}.", "Ich glaube, unsere Schiffe sind zurück: {0}.", "Je crois que nos vaisseaux sont rentrés : {0}." },
        ["spiritbond"] = new[] { "Tenho equipamento com 100% de vínculo. Posso extrair matéria.", "錬精度が100%になった装備がある。マテリア精製できるな。", "I have gear at 100% spiritbond. I can extract materia.", "Ich habe Ausrüstung mit 100 % Bindung. Ich kann Materia extrahieren.", "J'ai de l'équipement à 100 % de symbiose. Je peux en tirer des matérias." },
        ["inventory"] = new[] { "Minha bolsa está quase cheia. Preciso liberar espaço.", "荷物がいっぱいになりそうだ。整理しないと。", "My bags are almost full. I should make some room.", "Mein Inventar ist fast voll. Ich sollte Platz schaffen.", "Mon inventaire est presque plein. Je devrais faire de la place." },
        ["leves"] = new[] { "Minhas permissões de leve estão quase no limite. Vou usar algumas.", "リーヴ受注権が貯まりすぎだ。使わないと。", "My levequest allowances are nearly capped. I should use some.", "Meine Freibrief-Berechtigungen sind fast am Limit. Ich sollte ein paar nutzen.", "Mes autorisations de mandat sont presque au maximum. Je devrais en utiliser." },
        ["map"] = new[] { "Já posso procurar um novo mapa do tesouro.", "また宝の地図を探しに行けるな。", "I can look for a new treasure map now.", "Ich kann wieder nach einer Schatzkarte suchen.", "Je peux de nouveau chercher une carte au trésor." },
        ["bingo"] = new[] { "Completei meu Wondrous Tails. Preciso entregar.", "クロの空想帳が埋まった。届けに行こう。", "My Wondrous Tails is complete. I should turn it in.", "Mein Wondrous-Tails-Heft ist voll. Ich sollte es abgeben.", "Mon carnet de Khloé est complet. Je devrais aller le rendre." },

        ["water"] = new[] { "Preciso beber um pouco de água.", "水を飲まないと。", "I should drink some water.", "Ich sollte etwas Wasser trinken.", "Je devrais boire un peu d'eau." },

        // Window
        ["aWater"] = new[] { "Lembrete de beber água", "水分補給のリマインダー", "Drink water reminder", "Erinnerung zum Wassertrinken", "Rappel de boire de l'eau" },
        ["waterEvery"] = new[] { "a cada (minutos de jogo)", "間隔（プレイ時間・分）", "every (minutes of play)", "alle (Spielminuten)", "toutes les (minutes de jeu)" },
        ["tabAgenda"] = new[] { "Agenda", "予定", "Agenda", "Planer", "Agenda" },
        ["tabLanguage"] = new[] { "Idioma", "言語", "Language", "Sprache", "Langue" },
        ["tabCalendar"] = new[] { "Calendário", "カレンダー", "Calendar", "Kalender", "Calendrier" },
        ["tabWeekly"] = new[] { "Diários", "毎日", "Daily", "Täglich", "Quotidiens" },
        ["alertsHelp"] = new[] { "Cada aviso aparece uma vez quando você entra no jogo e só volta quando o evento acontecer de novo. Você pode escrever as frases do seu jeito.", "各お知らせはログイン時に一度表示され、次に同じ出来事が起きるまで繰り返しません。セリフは自由に書き換えられます。", "Each alert shows once when you log in and returns only when the event happens again. You can rewrite the lines.", "Jeder Hinweis erscheint einmal beim Einloggen und erst wieder, wenn das Ereignis erneut eintritt. Du kannst die Sätze umschreiben.", "Chaque alerte s'affiche une fois à la connexion, puis seulement quand l'événement se reproduit. Vous pouvez réécrire les phrases." },
        ["names"] = new[] { "{0} mostra os nomes.", "{0} には名前が入ります。", "{0} shows the names.", "{0} zeigt die Namen.", "{0} affiche les noms." },
        ["restore"] = new[] { "Restaurar", "元に戻す", "Reset", "Zurücksetzen", "Rétablir" },
        ["voiceHelp"] = new[] { "Clique em \"Usar voz\": seu personagem fará o /huh e o Remember passará a usar esse som enquanto faz o /think.\nFique parado, em pé e longe de outros jogadores.", "「声を使う」を押すと、キャラクターが /huh をします。以後、/think のときにその声が鳴ります。\n周りに人がいない場所で、立ち止まって押してください。", "Click \"Use voice\": your character performs /huh, and Remember will play that sound during /think.\nStand still, away from other players.", "Klicke auf „Stimme verwenden“: Dein Charakter führt /huh aus, und Remember spielt diesen Ton bei /think ab.\nBleib stehen, abseits anderer Spieler.", "Cliquez sur « Utiliser la voix » : votre personnage fait /huh, et Remember jouera ce son pendant /think.\nRestez immobile, loin des autres joueurs." },
        ["useVoice"] = new[] { "Usar voz", "声を使う", "Use voice", "Stimme verwenden", "Utiliser la voix" },
        ["listening"] = new[] { "Ouvindo...", "確認中…", "Listening...", "Ich höre zu...", "Écoute en cours..." },
        ["voiceReady"] = new[] { "Voz pronta.", "声の設定が完了しています。", "Voice ready.", "Stimme ist bereit.", "La voix est prête." },
        ["voiceMissing"] = new[] { "Voz ainda não configurada.", "声はまだ設定されていません。", "No voice set yet.", "Noch keine Stimme eingerichtet.", "Aucune voix configurée pour l'instant." },
        ["learnFailed"] = new[] { "Não consegui. Fique parado, em pé e sem montaria, e tente de novo.", "うまくいきませんでした。マウントから降りて立ち止まり、もう一度お試しください。", "That did not work. Stand still, unmounted, and try again.", "Das hat nicht geklappt. Bleib ohne Reittier stehen und versuche es erneut.", "Cela n'a pas marché. Restez immobile, sans monture, et réessayez." },
        ["advanced"] = new[] { "Se não funcionar", "うまくいかないとき", "If it does not work", "Falls es nicht klappt", "Si cela ne marche pas" },
        ["advancedHelp"] = new[] { "Clique em Capturar, faça o /huh você mesmo e escolha o som na lista.", "「キャプチャ」を押してから自分で /huh をし、一覧から音を選んでください。", "Click Capture, do /huh yourself and pick the sound from the list.", "Klicke auf Aufnehmen, führe selbst /huh aus und wähle den Ton aus der Liste.", "Cliquez sur Capturer, faites /huh vous-même et choisissez le son dans la liste." },
        ["capture"] = new[] { "Capturar (60 s)", "キャプチャ（60秒）", "Capture (60 s)", "Aufnehmen (60 s)", "Capturer (60 s)" },
        ["command"] = new[] { "Abre o Remember.", "Rememberを開く。", "Opens Remember.", "Öffnet Remember.", "Ouvre Remember." },
        ["commandTest"] = new[] { "Mostra um lembrete falso para testar.", "テスト用のリマインダーを表示する。", "Shows a fake reminder for testing.", "Zeigt eine Testerinnerung.", "Affiche un faux rappel pour tester." },
        ["tabAlerts"] = new[] { "Avisos", "お知らせ", "Alerts", "Hinweise", "Alertes" },
        ["tabVoice"] = new[] { "Voz", "ボイス", "Voice", "Stimme", "Voix" },
        ["tabSettings"] = new[] { "Configurações", "設定", "Settings", "Einstellungen", "Réglages" },
        ["language"] = new[] { "Idioma", "言語", "Language", "Sprache", "Langue" },
        ["enabled"] = new[] { "Mod ativado", "有効", "Enabled", "Aktiviert", "Activé" },
        ["aGear"] = new[] { "Equipamento danificado", "装備の損傷", "Damaged gear", "Beschädigte Ausrüstung", "Équipement abîmé" },
        ["damage"] = new[] { "Avisar quando o dano chegar a", "損傷がこの値で通知", "Warn when damage reaches", "Warnen ab Schaden von", "Avertir à partir de" },
        ["aSquadMission"] = new[] { "Missão do esquadrão", "小隊任務", "Squadron mission", "Truppeinsatz", "Mission d'escouade" },
        ["aSquadTraining"] = new[] { "Treinamento do esquadrão", "小隊訓練", "Squadron training", "Trupptraining", "Entraînement d'escouade" },
        ["aRetainer"] = new[] { "Tarefas dos ajudantes (abra o sino 1x)", "リテイナーベンチャー（呼び鈴を一度開く）", "Retainer ventures (open the bell once)", "Gehilfenaufträge (Glocke einmal öffnen)", "Tâches des servants (ouvrir la sonnette une fois)" },
        ["aVoyage"] = new[] { "Submarinos e aeronaves (visite a oficina 1x)", "潜水艦・飛空艇（地下工房に一度入る）", "Submarines and airships (visit the workshop once)", "U-Boote und Luftschiffe (Werkstatt einmal besuchen)", "Sous-marins et aéronefs (visiter l'atelier une fois)" },
        ["aSpiritbond"] = new[] { "Vínculo espiritual 100%", "錬精度100%", "Spiritbond 100%", "Bindung 100%", "Symbiose 100%" },
        ["aInventory"] = new[] { "Inventário quase cheio", "所持品の空き不足", "Inventory almost full", "Inventar fast voll", "Inventaire presque plein" },
        ["aLeves"] = new[] { "Permissões de leve quase no limite", "リーヴ受注権の上限", "Leve allowances near the cap", "Freibriefbögen fast am Limit", "Autorisations de mandats au maximum" },
        ["aMap"] = new[] { "Mapa do tesouro disponível", "宝の地図の採集", "Treasure map available", "Schatzkarte verfügbar", "Carte au trésor disponible" },
        ["aBingo"] = new[] { "Wondrous Tails completo", "クロの空想帳", "Wondrous Tails complete", "Kloe-Buch voll", "Carnet de Khloé complet" },
        ["duration"] = new[] { "Duração do balão (segundos)", "表示時間（秒）", "Bubble duration (seconds)", "Anzeigedauer (Sekunden)", "Durée de la bulle (secondes)" },
        ["size"] = new[] { "Tamanho do balão", "吹き出しの大きさ", "Bubble size", "Blasengröße", "Taille de la bulle" },
        ["offsetX"] = new[] { "Ajuste horizontal", "横位置の調整", "Horizontal offset", "Horizontaler Versatz", "Décalage horizontal" },
        ["offsetY"] = new[] { "Ajuste vertical", "縦位置の調整", "Vertical offset", "Vertikaler Versatz", "Décalage vertical" },
        ["emote"] = new[] { "Fazer o emote /think (outros jogadores veem)", "/think エモートを実行（他の人にも見える）", "Perform the /think emote (others can see it)", "/think ausführen (für andere sichtbar)", "Faire l'émote /think (visible par les autres)" },
        ["test"] = new[] { "Testar lembrete", "テスト", "Test reminder", "Testen", "Tester" },
        ["date"] = new[] { "Data", "日付", "Date", "Datum", "Date" },
        ["time"] = new[] { "Hora (HH:MM)", "時刻（HH:MM）", "Time (HH:MM)", "Uhrzeit (HH:MM)", "Heure (HH:MM)" },
        ["text"] = new[] { "Lembrete", "内容", "Reminder", "Erinnerung", "Rappel" },
        ["add"] = new[] { "Adicionar", "追加", "Add", "Hinzufügen", "Ajouter" },
        ["remove"] = new[] { "Excluir", "削除", "Delete", "Löschen", "Supprimer" },
        ["done"] = new[] { "já avisado", "通知済み", "shown", "angezeigt", "affiché" },
        ["invalid"] = new[] { "Preencha o texto e um horário válido no futuro.", "内容と未来の時刻を入力してください。", "Enter a text and a valid future time.", "Text und gültige Zeit in der Zukunft eingeben.", "Saisissez un texte et une heure future valide." },
        ["weekdays"] = new[] { "Dom,Seg,Ter,Qua,Qui,Sex,Sáb", "日,月,火,水,木,金,土", "Sun,Mon,Tue,Wed,Thu,Fri,Sat", "So,Mo,Di,Mi,Do,Fr,Sa", "Dim,Lun,Mar,Mer,Jeu,Ven,Sam" },
        ["times"] = new[] { "Horários (ex.: 09:00, 18:30)", "時刻（例 09:00, 18:30）", "Times (e.g. 09:00, 18:30)", "Zeiten (z. B. 09:00, 18:30)", "Heures (ex. 09:00, 18:30)" },
        ["invalidWeekly"] = new[] { "Preencha o texto, marque ao menos um dia e use horários HH:MM.", "内容、曜日、時刻（HH:MM）を入力してください。", "Enter a text, pick a day and use HH:MM times.", "Text, Wochentag und Zeiten (HH:MM) angeben.", "Saisissez un texte, un jour et des heures HH:MM." },
        ["capturing"] = new[] { "Capturando... {0} s", "キャプチャ中… {0}秒", "Capturing... {0} s", "Nehme auf... {0} s", "Capture... {0} s" },
        ["play"] = new[] { "Ouvir", "再生", "Play", "Abspielen", "Écouter" },
        ["use"] = new[] { "Usar este", "これを使う", "Use this", "Verwenden", "Utiliser" },
        ["volume"] = new[] { "Volume", "音量", "Volume", "Lautstärke", "Volume" },
        ["noCharacter"] = new[] { "Entre com um personagem para configurar a voz.", "キャラクターでログインしてください。", "Log in with a character to set up the voice.", "Mit einem Charakter einloggen.", "Connectez-vous avec un personnage." },
    };

    public static readonly string[] ThoughtKeys =
        { "gear", "squadMission", "squadTraining", "retainer", "voyage", "spiritbond", "inventory", "leves", "map", "bingo", "water" };

    /// <summary>The player's own text for an alert, or the default one.</summary>
    public static string Thought(string key, IReadOnlyDictionary<string, string> custom, string names = "")
    {
        var text = custom.TryGetValue(TextKey(key), out var own) && !string.IsNullOrWhiteSpace(own) ? own : T(key);
        // Replace, not Format: braces typed by the player must not break anything.
        return text.Replace("{0}", names);
    }

    public static string TextKey(string key) => $"{Current}:{key}";

    public static string T(string key) => Table.TryGetValue(key, out var v) ? v[(int)Current] : key;
}
