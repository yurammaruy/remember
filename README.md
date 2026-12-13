![Remember](images/social-preview.jpg)

# Remember

Mod (plugin do Dalamud) para FINAL FANTASY XIV: seu personagem "pensa" num balão sobre a cabeça e lembra você do que está esquecendo, com o som da voz dele no `/huh` e o emote `/think`.

## Instalar no jogo

1. Digite `/xlsettings` e abra a aba **Experimental**.
2. Em **Custom Plugin Repositories**, cole o link abaixo, clique no **+**, marque **Enabled** e salve:
   ```
   https://raw.githubusercontent.com/yurammaruy/Remember/main/repo.json
   ```
3. Digite `/xlplugins`, procure **Remember** e instale.

## Comandos

- `/remember` abre a janela.
- `/remembertest` mostra um lembrete falso e aleatório, só para testar.

## A voz do pensamento

1. Abra `/remember` e vá na aba **Voz**.
2. Fique parado, em pé, longe de outros jogadores, e clique em **Usar voz**.
3. Seu personagem faz o `/huh`. Pronto: nos lembretes ele faz o `/think` com esse som.

- Se você não clicar, o mod faz isso sozinho no primeiro lembrete.
- O som toca só no seu computador: os outros jogadores veem o emote, mas não ouvem esse som repetido.
- Depois de usar Fantasia (nova raça, gênero ou voz), ele aprende de novo.
- Se não funcionar, abra **Se não funcionar** na mesma aba.

## O que ele avisa

Cada aviso aparece **uma vez quando você entra no jogo** e só volta quando o evento acontecer de novo (por exemplo, depois de consertar e o equipamento estragar outra vez, ou quando uma nova missão do esquadrão terminar). Na aba **Avisos** você pode reescrever cada frase.

| Aviso | Observação |
|---|---|
| Equipamento danificado | A partir de 70% de dano (ajustável) |
| Missão e treinamento do Adventurer Squadron | |
| Tarefas dos ajudantes (retainers) | Abra o sino uma vez para o mod conhecer os horários |
| Submarinos e aeronaves | Entre na oficina da companhia uma vez |
| Vínculo espiritual 100% | |
| Inventário quase cheio | 5 espaços livres ou menos |
| Permissões de leve perto do limite | 97 ou mais |
| Mapa do tesouro disponível | Vem desativado |
| Wondrous Tails completo | |

Na aba **Agenda** ficam os seus lembretes: **Calendário** (data e hora) e **Diários** (dias da semana e horários). O idioma é trocado na aba **Idioma**.

- Os balões nunca aparecem em combate, cutscenes ou telas de carregamento; eles esperam.
- Lembretes só aparecem com o jogo aberto. Um lembrete do calendário perdido aparece no próximo login; um diário, só se você entrar em até 60 minutos.
- Calendário e diários valem para todos os personagens; o som escolhido é de cada um.
- Idiomas: português do Brasil (padrão), 日本語, English, Deutsch, Français.

## Atualizar o mod

Depois de mudar o código, aumente `<Version>` em `src/Remember/Remember.csproj`, faça **Commit** e **Push** no GitHub Desktop. O GitHub compila sozinho (aba **Actions**). Quando terminar, clique em **Pull origin** no GitHub Desktop.

## Aviso

Ferramentas de terceiros não são permitidas pelos termos de uso da Square Enix. Use por sua conta e risco. Os emotes `/think` e `/huh` são executados automaticamente e são visíveis para outros jogadores; dá para desligar nas configurações.
