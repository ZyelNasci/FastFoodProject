# Como adicionar conteúdo — FastFood

Nada disto precisa de código. Os caminhos são a partir da pasta `fastfood`.

## Comida nova
1. Ponha a imagem em `_Sprites/Placeholder/Foods`, com até 26 x 21 pixels. O contorno segue a regra de arte do `DIRETRIZES.md`.
2. Em `_Data/Foods`, clique com o botão direito → **Create New → Resource** e escolha `FoodData`.
3. No Inspector, preencha `DisplayName`, `Category`, `Texture`, `Price` (quanto rende) e `UnlockPrice` (quanto custa no Shop). A área de clique e de colisão usa o tamanho da imagem, então corte as bordas vazias.
4. Pronto: ela aparece no Shop e na janela Foods do menu principal sozinha. Com `UnlockPrice` 0, toda barraca já começa com ela.
5. Não renomeie o arquivo depois de lançar o jogo: o save usa o nome dele.
6. Os níveis funcionam sozinhos em qualquer comida. O bônus, o máximo e os preços deles ficam em `_Data/Settings/StoreSettings.tres`, nos campos que começam com `FoodLevel` e em `MaxFoodLevel`.

## Upgrade novo
1. Em `_Data/Upgrades`, crie um Resource do tipo `UpgradeData`. Ele aparece sozinho no Shop e na janela Upgrades do menu principal.
2. `BonusPerLevel` é quanto cada nível soma: 0,1 é 10%. O preço começa em `BasePrice` e multiplica por `PriceMultiplier` a cada nível.
   - A lista vai do mais barato para o mais caro. Para mudar o lugar de um, use o `Order`: os menores aparecem primeiro.
   - Se o primeiro nível for diferente dos outros, como no Atendente, use `SecondLevelPrice` para o preço a partir do segundo e `LevelDescription` para o texto.
3. Em `Details`, escreva a explicação completa, em inglês. Ela aparece no balão com o mouse em cima e também precisa de tradução.
4. Um efeito que ainda não existe precisa de código: adicione em `_Scripts/Data/UpgradeType.cs` e use com `Upgrades.GetBonus`.
- O tempo entre as entregas do Atendente fica no nó `Attendant` da `_Prefabs/StoreFood.tscn`, e o da segunda mão, no `SecondAttendant`.

## Skin nova
1. Faça um PNG de 148 x 211, do tamanho da janela:
   - **Moldura:** copie `_Sprites/Skins/Frames/Wood.png` e mude o desenho, sem mudar as áreas transparentes.
   - A moldura também usa uma imagem para o menu ao lado da loja, no `MenuTexture`: copie `_Sprites/Skins/Menus/Wood.png`. Vazio, o menu fica com a de madeira.

   - **Background:** copie `_Sprites/Skins/Backgrounds/Diner.png`. Deixe o centro calmo, porque o cliente fica ali.
2. Em `_Data/Skins`, crie um Resource do tipo `SkinData` com nome, `Category`, imagem e preço. Ela aparece sozinha em Skins, no dropdown de cada loja.
3. Com `UnlockPrice` 0, ela já vem com o jogo. Não renomeie o arquivo depois de lançar: o save usa o nome dele.

## Aparência dos clientes
Os clientes são sorteados. As peças e cores de cada universo ficam em um arquivo de `_Data/Customers`. O dos humanos é o `CustomerAppearance.tres`.
- **Cor nova:** adicione em `SkinTones`, `HairColors`, `ClothesColors` ou `HatColors`.
- **Peça nova** (corpo, rosto, cabelo, barba, óculos, chapéu, roupa ou estampa):
  1. Faça um PNG de 240 x 94: 4 quadros de 60 x 94 lado a lado, alinhados com `_Sprites/Customers/Body.png`.
  2. Corpo, cabelo, barba, chapéu, roupa e estampa vão em tons de cinza, porque o jogo aplica a cor. Rosto e óculos vão na cor final.
  3. Ponha na pasta certa em `_Sprites/Customers` e adicione na lista do arquivo do universo.
- **Mais de um corpo:** ponha vários em `Bodies`, e o jogo sorteia um. É assim que as pessoas animais têm gato, cachorro, coelho, urso e porco. Um bicho novo é só mais um corpo, com orelhas e focinho.
- As chances de ter cabelo, barba, óculos, chapéu e estampa ficam no mesmo arquivo.

## Universos e prestígio
- **Mudar a ordem:** em `_Data/Settings/PrestigeSettings.tres`, arraste os itens da lista `Universes`. O primeiro é o do começo do jogo, e cada prestígio leva ao seguinte. O número de prestígios é o tamanho da lista menos 1.
- **Universo novo:**
  1. Em `_Data/Customers`, crie um Resource do tipo `CustomerAppearanceData` com as peças e as cores. Dá para usar peças de outros universos.
  2. Em `_Data/Universes`, crie um Resource do tipo `UniverseData` com o nome, essa aparência e o planeta. A imagem do planeta fica em `_Sprites/Planets`: a volta inteira dele em 48 quadros de 60x60 pixels, em 8 colunas e 6 linhas.
  3. No mesmo arquivo, a parte `Mood` é o clima dentro das lojas: a luz que sobe do balcão (`LightColor`, e a transparência é a força), a estática de TV (`StaticStrength`, e 0 é sem) e as partículas (`Mote...`: quantas, desenho, cores, direção). Sem mexer nela, o universo fica sem efeito. Até onde a luz sobe, em todos, é o `LightHeight`, no nó `UniverseMood` da `_Prefabs/StoreFood.tscn`. Um desenho novo de partícula entra em `_Scripts/Effects/PixelShape.cs` e `PixelShapes.cs`.
  4. Ponha ele na lista `Universes` e traduza o nome.
- **Metas, Royalties e estrelas:** ficam no mesmo `PrestigeSettings.tres`. `Goals` tem uma meta para cada prestígio, na ordem. As estrelas são divididas sozinhas: a soma é sempre o preço de todas as vantagens, e `StarGrowth` só muda quanto cada prestígio dá a mais que o anterior.
- **Vantagem permanente nova:** em `_Data/Perks`, crie um Resource do tipo `PerkData`. Ela vira uma bolha sozinha na tela de prestígio. `Cost` é o preço, em estrelas, e `Bonus`, o quanto ela soma. `Position` é o lugar da bolha, contando da estrela do meio. Pode ser em qualquer lugar, porque a árvore se arrasta e a área dela cresce sozinha. Deixe pelo menos 95 pixels para os lados e 75 para cima e para baixo entre as bolhas. `Parents` são as bolhas ligadas a ela, e comprar qualquer uma delas a abre. Vazio, ela fica ligada à estrela do meio. O nome do arquivo vai para o save, então não mude depois de lançar. Traduza o nome e o `Details`. Um efeito que ainda não existe precisa de código: adicione em `_Scripts/Data/PerkType.cs` e use com `PrestigeManager.GetBonus`.
- **Mini gerente:** quanto ele rende, quanto tempo fica em cada loja e as velocidades ficam em `_Prefabs/MiniManager.tscn`. A imagem é `_Sprites/Placeholder/Attendant/MiniManager.png`, com 4 quadros: parado, dois passos e o pulo. Cada vantagem do tipo `Manager` cria mais um, e cada uma do tipo `ManagerIncome` aumenta o quanto todos rendem.

- **Pedidos repetidos:** a chance fica em `RepeatChance`, no `_Data/Settings/StoreSettings.tres`. Cada bolha do tipo `RepeatOrder` soma mais uma vez ao máximo. Os desenhos de "2x" e "3x" ficam lado a lado em `_Sprites/UI/OrderCounts.png`. Para um "4x", aumente a imagem e o `CountFrames`, no nó `SpeechBubble` da `_Prefabs/customer.tscn`.
- **Tamanho em que as telas de prestígio e de conquistas abrem:** `OpeningSize`, na `_Prefabs/PrestigeWindow.tscn` e na `_Prefabs/AchievementsWindow.tscn`. Conta do zero: 1 é o segundo tamanho.
- **Portal do prestígio:** o tempo de cada loja (`PullDuration`) e o máximo para todas (`MaxTotalTime`) ficam na `_Prefabs/PrestigePortal.tscn`. A imagem é a `_Sprites/UI/Portal.png`, com 12 quadros lado a lado, e os sons são `Portal`, `Suck` e `PortalClose`.

## Combo novo
Em `_Data/Combos`, crie um Resource do tipo `ComboData` com o nome, as comidas, uma de cada categoria, uma frase curta, que caiba em duas linhas do cardápio, e o bônus: 0,25 é 25%. Ele aparece sozinho na tela de Receitas, escondido até o jogador descobrir. Traduza o nome e a frase. Não mude o nome do arquivo depois, porque o save guarda as receitas descobertas por ele.

## Conquista nova
Em `_Data/Achievements`, crie um Resource do tipo `AchievementData`. Ela ganha um nicho sozinha na estante de conquistas. Com mais de 50, a estante ganha rolagem.
- `Type` é o que ela conta, e `Goal`, a meta. No `Details`, o `{0}` vira a meta, então as do mesmo tipo usam a mesma tradução.
- `Icon` tem 24x24 pixels e fica em `_Sprites/Achievements`. Para a mesma coisa com metas diferentes, só a cor muda: bronze, prata, ouro e azul-diamante.
- `DiscountFood` e `Discount` são o prêmio opcional: uma comida mais barata para comprar.
- O nome do arquivo vai para o save, então não mude depois de lançar. Traduza o nome e o `Details`.
- Exemplo: para "20 pratos principais", copie o `MainDishes2.tres` como `MainDishes3.tres` e mude o `Goal` para 20, o nome, o ícone (em ouro) e o `Order`.
- O `Order` é o lugar na estante, 10 por prateleira, uma prateleira por assunto. Vai de 10 em 10, para caber uma nova no meio.
- Um tipo que ainda não existe precisa de código: adicione em `_Scripts/Data/AchievementType.cs`, sempre no fim da lista, e conte no `AchievementManager`.

## Ajustes da barraca
Tempo entre clientes, quantos cabem na barraca, os primeiros clientes de um jogo novo, gorjeta, quanto o cliente VIP paga, tempo e limite da Sequência, tamanho máximo do pedido, tempo de reposição e o bônus da sinergia (`SkinSynergyBonus`) ficam em `_Data/Settings/StoreSettings.tres`.

## Mão do Atendente
As imagens ficam em `_Sprites/Placeholder/Attendant`, e as velocidades, no nó `AttendantArea/Hand` da `_Prefabs/StoreFood.tscn`. Os dois braços a mais do evento Três braços são `ExtraArea1/Hand` e `ExtraArea2/Hand`. As mãos do lado esquerdo usam as imagens que terminam em `Left`, com o dedão na direita, e o `IsLeftHand` ligado. As cores do braço esticado saem da imagem da manga.

## Eventos
- **Cada evento:** o nome, os textos, a imagem, a duração, o preço, o aumento do preço e a espera ficam em `_Data/Events`, um arquivo para cada. O nome do arquivo vai para o save, então não mude depois de lançar.
- **Valem para todos:** o intervalo do sorteio e quanto vale cada aperto do Botão de dinheiro (`ButtonPressRate`) ficam em `_Data/Settings/GameEventSettings.tres`.
- **Evento novo (precisa de código):** adicione o nome no fim da lista em `_Scripts/Events/GameEvent.cs`, trate o que ele faz no `GameEventManager.cs` e crie o arquivo dele em `_Data/Events`. Ele entra sozinho no sorteio e na loja.

## Barras de rolagem
As imagens são as `Scroll...` de `_Sprites/UI`: a alça, o trilho e os botões de seta, com uma versão para o mouse em cima e outra para o clique. Elas ficam no `_Themes/WindowTheme.tres`, e toda lista que usa esse tema já fica com elas.

## Física das comidas
No nó `FallBehaviour` da `_Prefabs/Food.tscn`: `ThrowGravity` é o peso no arremesso, `Bounciness` e `WallBounciness`, a força dos quiques, e `Grip` e `Friction`, o quanto ela perde de velocidade no chão. Vale para o mouse e para o terremoto. `Acceleration` é só a queda sem arremesso. A força do arremesso com o mouse fica no nó `Food`, da mesma cena: `ThrowStrength`, `MaxThrowSpeed` e `MinHandSpeed`.

## Barracas
A porcentagem dos Royalties (`RoyaltyRate`), o preço e o limite de barracas ficam em `_Data/Settings/ExpansionSettings.tres`. A posição da primeira fica no nó `StoreManager` da `_Scenes/Main_Scene.tscn`.

## Tamanhos da janela
Ficam em `_Data/Settings/WindowSettings.tres`, do menor para o maior. No mesmo arquivo, `SnapDistance` é a distância do encaixe entre lojas, e 0 desliga. `SnapGap` é o espaço que fica entre elas. O contorno dos tamanhos maiores se ajusta sozinho a ele. Para uma janela não ter os tamanhos menores, mude o `MinSizeIndex` dela.

## Categoria de comida nova (precisa de código)
1. Adicione o nome no fim de `_Scripts/Data/FoodCategory.cs`.
2. Em `_Prefabs/StoreFood.tscn`, crie em `FoodSlots` um `Marker2D` com o mesmo nome.
3. Em `_Prefabs/ShopWindow.tscn` e em `_Prefabs/BulkShopWindow.tscn`, duplique uma aba de comida em `Tabs` e troque `Category`, `Title` e o ícone.

## Textos e fontes
- `Pixel.fnt` (tamanho 10) é a dos textos, `PixelOutline.fnt` (10) tem contorno, e `PixelDigital.fnt` (15) é a dos valores no visor, só com números, sinais, `◆` e o "B" de bilhão.
- Use sempre esses tamanhos, senão o texto embaça.
- O símbolo dos Royalties é a letra `◆`, desenhada como um diamante em `Pixel` e `PixelDigital`. No código, use `MoneyManager.FormatRoyalties`.
- As letras com acento do português e do espanhol, o hiragana e o katakana já estão na fonte. Kanji e outros alfabetos precisam ser desenhados, nas duas: `Pixel` e `PixelOutline`.
- **Traduções:** ficam em `_Localization/`, um arquivo `.po` por idioma. O `msgid` é o texto em inglês, igual ao da cena, do `.tres` ou do código, e o `msgstr` é a tradução. Um texto sem tradução aparece em inglês.
- Todo texto novo do jogo, como o nome de uma comida, skin ou upgrade, precisa entrar nos três arquivos `.po`. Nas linhas de compra cabem cerca de 15 letras. Um nome maior pode ter `\n` na tradução, que quebra a linha.
- O texto fixo se traduz sozinho. No código, use `LanguageManager.Translate("New store {0}", valor)`, e `LanguageManager.FormatNumber` para números. Uma janela que monta textos precisa refazer eles em `NotificationTranslationChanged`.
- **Idioma novo:** crie o `.po`, adicione ele em Project Settings > Localization e na lista do `LanguageManager.cs`.

## Sons
- **Trocar um som:** substitua o `.wav` em `_Sounds`, com o mesmo nome.
- **Som novo (precisa de código):** ponha o `.wav` em `_Sounds`, adicione o nome em `_Scripts/Effects/Sfx.cs` e chame `SoundManager.Play(Sfx.Nome)`.

## Partículas
- **Ajustar:** quantidade, cores, velocidade, peso e duração ficam em `_Data/Effects`, um arquivo por tipo.
- **Tipo novo (precisa de código):** crie um Resource `BurstData` nessa pasta, adicione o nome em `_Scripts/Effects/BurstType.cs` e chame `PixelBurst.Play`.

## Animar qualquer coisa (precisa de código)
- `Juice.Of(nó)` dá os efeitos prontos: `Punch` (pulo), `Squash` (amassada), `Twist` (giro), `Shake` (tremida), `PopIn` (aparecer) e `Flash` (brilho).
- Eles mudam só o desenho. Não use em nó que um `Tween` já move, porque um apaga o outro.
- Botões com `PixelButton` ou `TextButton` já vêm animados e com som.

## Objeto novo que dá para arrastar (precisa de código)
- Crie uma classe que herda de `Draggable`, com os filhos `Sprite2D` e `CollisionShape2D`, na camada `Draggable`.
- Para ele cair, adicione um nó filho com o script `FallBehaviour`.

## Janela nova (precisa de código)
- Herde de `PopupWindow` se ela abre e fecha, de `AttachedWindow` se abre no lugar ou dentro de outra, ou de `FloatingWindow` se fica sempre aberta, e ponha a barra `WindowTopBar`. Use `_Prefabs/MainMenuWindow.tscn` como modelo.
- Para uma janela com abas e lista, herde de `OfferWindow` e use `_Prefabs/BulkShopWindow.tscn` como modelo.
- Para uma `AttachedWindow` aparecer no lugar da outra, como as telas do menu principal, ligue `ReplacesHost` e ponha a barra com `BackButton`. Use `_Prefabs/SettingsWindow.tscn` como modelo.
- **Balão de informação:** chame `InfoBalloon.Attach(controle, () => new InfoText(nome, explicação, valores))`, com os textos já traduzidos. Para ele abrir só em algumas partes do controle, passe elas no fim. Numa oferta do Shop, preencha o `Details` dela.
- Preencha o `SaveId` com um nome que nenhuma outra janela usa. As coladas não precisam.
- Uma `AttachedWindow` abre com `AttachTo`. Sem `ReplacesHost`, ela fica ao lado da outra, como os menus das lojas, ou vira um painel por cima dela quando não há espaço. A cena é montada para o lado, e os campos que começam com `Over` dizem como fica o painel. Use `_Prefabs/StatsWindow.tscn` como modelo.
- Um menu de loja existe uma vez para cada loja. Quem cria é o `StoreManager`, e a imagem do painel, com a transparência, é a `_Sprites/UI/StoreMenuPanel.png`.
- Para salvar algo a mais, sobrescreva o `WriteSave` e chame `SaveManager.RequestSave()` quando o valor mudar.

## Camadas de física
- `Draggable`: o que o mouse pega.
- `Ground`: onde a comida pousa.
- `MouseBlocker`: não é arrastado, mas segura o clique para ele não atravessar a janela.
- `Customer`: a cabeça do cliente, onde a comida é entregue.

## Parte nova no menu da loja (precisa de código)
1. Adicione o nome em `_Scripts/Windows/Shop/ShopSection.cs`.
2. Crie uma aba que herda de `StoreTab`, com esse valor em `Section`, e ponha em `Tabs` na `_Prefabs/ShopWindow.tscn`.
3. Em `_Prefabs/StoreTopBar.tscn`, duplique uma opção do `Menu` e ligue ela no `StoreTopBar.cs`. Para um botão próprio com bolinha, duplique o `FoodsButton`, troque o `Section` da `Badge` e ligue com `ConnectSection`.
