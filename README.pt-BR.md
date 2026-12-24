![Remember](images/social-preview.jpg)

# Remember

[English](README.md) · **Português (Brasil)**

**Seu equipamento está estragando. Seus ajudantes já voltaram. Seu esquadrão está esperando. Você percebeu?**

Remember é um plugin do Dalamud para FINAL FANTASY XIV. Seu personagem pensa alto: um balão de pensamento aparece sobre a cabeça, ele faz o `/think` e você ouve a própria voz dele no `/huh`.

## Por que usar

- **Percebe o que o jogo não avisa direito:** equipamento danificado, tarefas concluídas, vínculo completo e mais.
- **Tem a voz do seu personagem.**
- **Não fica repetindo.** Cada aviso aparece uma vez quando você entra no jogo e depois só quando o evento acontecer de novo.
- **Não atrapalha a luta.** Nada aparece em combate, cutscenes ou telas de carregamento.

## Instalar

1. No jogo, digite `/xlsettings` e abra a aba **Experimental**.
2. Em **Custom Plugin Repositories**, cole o link abaixo, clique no **+**, marque **Enabled** e salve:
   ```
   https://raw.githubusercontent.com/yurammaruy/Remember/main/repo.json
   ```
3. Digite `/xlplugins`, procure **Remember** e instale.

## Comandos

| Comando | O que faz |
|---|---|
| `/remember` | Abre a janela |
| `/remembertest` | Mostra um lembrete falso e aleatório, para testar se tudo funciona |

## Configurar a voz

1. Abra `/remember` e vá na aba **Voz**.
2. Fique parado, em pé, longe de outros jogadores, e clique em **Usar voz**.
3. Seu personagem faz o `/huh`. Daí em diante, os lembretes fazem o `/think` com esse som.

- Se você não clicar, o mod faz isso sozinho no primeiro lembrete.
- O som toca só no seu computador. Os outros jogadores veem o emote, mas não ouvem o som que o Remember toca.
- Depois de usar Fantasia (nova raça, gênero ou voz), ele aprende de novo.

## Avisos

| Aviso | Detalhes |
|---|---|
| Equipamento danificado | A partir de 70% de dano (ajustável) |
| Missão do Adventurer Squadron | Quando a missão termina |
| Treinamento do Adventurer Squadron | Quando o treinamento termina |
| Tarefas dos ajudantes (retainers) | Abra o sino uma vez para o mod conhecer os horários |
| Submarinos e aeronaves | Entre na oficina da companhia uma vez |
| Vínculo espiritual 100% | Equipamento vestido |
| Inventário quase cheio | 5 espaços livres ou menos |
| Permissões de leve | 97 ou mais |
| Mapa do tesouro disponível | Vem desativado |
| Wondrous Tails completo | 9 adesivos |
| Beber água | A cada 90 minutos de jogo por padrão; você escolhe o intervalo (de 5 a 600 minutos) |

Na aba **Avisos** você liga ou desliga cada um e **reescreve a frase** do seu jeito. O lembrete de água aparece pela primeira vez um intervalo depois de você entrar no jogo e então se repete nesse intervalo. `{0}` é trocado pelos nomes dos ajudantes ou embarcações. **Restaurar** volta ao texto original.

## Agenda: seus próprios lembretes

- **Calendário:** escolha o dia e a hora e escreva o lembrete. Aparece uma vez.
- **Diários:** escolha os dias da semana e um ou mais horários, como `09:00, 18:30`.

Os lembretes só aparecem com o jogo aberto. Um lembrete do calendário perdido aparece no próximo login. Um diário perdido só aparece se você entrar em até 60 minutos.

## Configurações

Ligar ou desligar o mod, desativar o emote `/think` e ajustar duração, tamanho e posição do balão.

## Idiomas

O padrão é Português (Brasil). Também há 日本語, English, Deutsch e Français, na aba **Idioma**. Cada idioma guarda as suas frases reescritas.

## Bom saber

- Os lembretes da agenda valem para todos os personagens. A voz é salva por personagem.
- Os emotes não são feitos enquanto você está montado, voando, nadando, fabricando, coletando ou ocupado.

## Problemas comuns

| Problema | O que fazer |
|---|---|
| Sem som | Aba **Voz** → **Usar voz**. Confira o volume ali e no jogo. |
| A voz não é detectada | Abra **Se não funcionar**, clique em **Capturar**, faça o `/huh` e escolha o som. |
| Balão no lugar errado | **Configurações** → ajuste horizontal e vertical |
| Aviso de ajudante ou submarino não aparece | Abra o sino ou visite a oficina uma vez |
| Outro problema | Digite `/xllog` e [abra uma issue](https://github.com/yurammaruy/Remember/issues) com o erro |

## Organização do projeto

| Caminho | Conteúdo |
|---|---|
| `src/Remember/Plugin.cs` | Fila, tempos e comandos |
| `src/Remember/Core.cs` | Regras de calendário, diários e repetição |
| `src/Remember/Game/` | Detecção do jogo, voz e emotes |
| `src/Remember/UI/` | Balão e janela |
| `src/Remember/Loc.cs` | Todos os textos nos cinco idiomas |
| `dist/latest.zip`, `repo.json` | O que o Dalamud instala |

## Aviso legal

Ferramentas de terceiros não são permitidas pelos termos de uso da Square Enix. Use por sua conta e risco. Os emotes `/think` e `/huh` são executados automaticamente e são visíveis para outros jogadores.

Projeto de fã, não oficial, sem vínculo nem endosso da Square Enix. FINAL FANTASY é marca registrada da Square Enix Holdings Co., Ltd.
