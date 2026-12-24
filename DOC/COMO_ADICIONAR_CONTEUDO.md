# Como adicionar conteúdo — FastFood

Nada disto precisa de código. Os caminhos são a partir da pasta `fastfood`.

## Comida nova
1. Ponha a imagem em `_Sprites`.
2. Em `_Data/Foods`, clique com o botão direito → **Create New → Resource** e escolha `FoodData`.
3. No Inspector, preencha `DisplayName`, `Category`, `Texture`, `Price` (quanto rende) e `UnlockPrice` (quanto custa no Shop). A área de clique e de colisão usa o tamanho da imagem, então corte as bordas vazias.
4. Pronto: ela aparece no Shop sozinha. Com `UnlockPrice` 0, toda barraca já começa com ela.
5. Não renomeie o arquivo depois de lançar o jogo: o save usa o nome dele.

## Upgrade novo
1. Em `_Data/Upgrades`, crie um Resource do tipo `UpgradeData`. Ele aparece sozinho no Shop.
2. `BonusPerLevel` é quanto cada nível soma: 0,1 é 10%. O preço começa em `BasePrice` e multiplica por `PriceMultiplier` a cada nível.
3. Um efeito que ainda não existe precisa de código: adicione em `_Scripts/Data/UpgradeType.cs` e use com `Upgrades.GetBonus`.
- O tempo entre as entregas do Atendente fica no nó `Attendant` da `_Prefabs/StoreFood.tscn`.

## Skin nova
1. Copie `_Sprites/Skins/Classic.png` e mude as cores, sem mudar o tamanho nem as áreas transparentes.
2. Em `_Data/Skins`, crie um Resource do tipo `SkinData` com nome, imagem e preço. Ela aparece sozinha no Shop.

## Aparência dos clientes
Os clientes são sorteados. As peças e cores ficam em `_Data/Customers/CustomerAppearance.tres`.
- **Cor nova:** adicione em `SkinTones`, `HairColors` ou `ClothesColors`.
- **Peça nova** (cabelo, barba, óculos, roupa ou estampa):
  1. Faça um PNG de 240 x 94: 4 quadros de 60 x 94 lado a lado, alinhados com `_Sprites/Customers/Body.png`.
  2. Cabelo, barba, roupa e estampa vão em tons de cinza, porque o jogo aplica a cor. Óculos vão na cor final.
  3. Ponha na pasta certa em `_Sprites/Customers` e adicione na lista do `CustomerAppearance.tres`.
- As chances de ter cabelo, barba, óculos e estampa ficam no mesmo arquivo.

## Ajustes da barraca
Tempo entre clientes, tamanho máximo do pedido e tempo de reposição ficam em `_Data/Settings/StoreSettings.tres`.

## Barracas
O preço e o limite de barracas ficam em `_Data/Settings/ExpansionSettings.tres`. A posição das novas fica no nó `StoreManager` da `_Scenes/Main_Scene.tscn`.

## Tamanhos da janela
Ficam em `_Data/Settings/WindowSettings.tres`, do menor para o maior.

## Categoria de comida nova (precisa de código)
1. Adicione o nome no fim de `_Scripts/Data/FoodCategory.cs`.
2. Em `_Prefabs/StoreFood.tscn`, crie em `FoodSlots` um `Marker2D` com o mesmo nome.
3. Em `_Prefabs/ShopWindow.tscn`, duplique uma aba de comida em `Tabs` e troque `Category`, `Title` e o ícone.

## Textos e fontes
- `Pixel.fnt` (tamanho 10) é a dos textos, `PixelOutline.fnt` (10) tem contorno, e `PixelDigital.fnt` (15) é a dos valores no visor.
- Use sempre esses tamanhos, senão o texto embaça.
- Elas não têm acentos. Para traduzir o jogo, é preciso desenhar as letras que faltam.

## Objeto novo que dá para arrastar (precisa de código)
- Crie uma classe que herda de `Draggable`, com os filhos `Sprite2D` e `CollisionShape2D`, na camada `Draggable`.
- Para ele cair, adicione um nó filho com o script `FallBehaviour`.

## Janela nova (precisa de código)
- Herde de `PopupWindow` se ela abre e fecha, ou de `FloatingWindow` se fica sempre aberta, e ponha a barra `WindowTopBar`. Use `_Prefabs/MainMenuWindow.tscn` como modelo.
- Preencha o `SaveId` com um nome que nenhuma outra janela usa.
- Para salvar algo a mais, sobrescreva o `WriteSave` e chame `SaveManager.RequestSave()` quando o valor mudar.

## Camadas de física
- `Draggable`: o que o mouse pega.
- `Ground`: onde a comida pousa.
- `MouseBlocker`: não é arrastado, mas segura o clique para ele não atravessar a janela.
- `Customer`: a cabeça do cliente, onde a comida é entregue.
