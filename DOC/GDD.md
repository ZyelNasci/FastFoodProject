# GDD — FastFood

Só entra aqui o que o Zyel definiu. O que falta decidir está marcado como **PENDENTE**.

## Visão geral
Jogo idle infinito de administração de fast food, com janelas flutuantes na área de trabalho. O jogador atende clientes, ganha dinheiro e melhora suas lojas.

## Ciclo do jogo
1. Um cliente aparece depois de um tempo sorteado entre um mínimo e um máximo.
2. Ele faz um pedido, mostrado num balão de fala estilo HQ com os ícones dos produtos.
3. O jogador arrasta cada produto do balcão até a cabeça do cliente.
4. Com o pedido completo, o cliente espera o último produto sumir atrás do balcão e vai embora.
5. O dinheiro compra comidas, upgrades e janelas novas.

## Cliente e pedido
- O pedido tem de 1 a 3 produtos diferentes, entre os que a barraca vende, no máximo 1 de cada categoria.
- O cliente não vai embora até ser atendido.
- Cada loja atende até 3 clientes ao mesmo tempo. O primeiro fica no meio, na frente dos outros.
- O próximo cliente chega de 3 a 10 segundos depois, com a loja vazia. Com 1 cliente nela, a espera dobra, e com 2, fica 4 vezes maior. **PENDENTE:** valores finais.
- Na primeira vez que o jogador abre o jogo, os 3 primeiros clientes chegam mais rápido, de 2 a 5 segundos cada.
- Num pedido de 3 produtos, os ícones ficam apertados no balão, com o do meio na frente. O balão nunca sai da janela.
- Ao receber tudo, o cliente tem 2% de chance de dar uma gorjeta do mesmo valor do pedido, que sobe em dourado. Upgrades aumentam a chance e o valor.
- A aparência é sorteada: tom de pele, cabelo, barba, óculos, roupa e estampa.
- Um produto que ele não pediu não é aceito e cai.

## Produtos
- São 3 categorias: prato principal, acompanhamento e bebida. Cada sabor de refrigerante e de suco é uma bebida própria.
- A barraca vende no máximo 3 produtos, um de cada categoria. Uma comida só substitui outra da mesma categoria.
- Ficam em cima do balcão.
- Cada produto tem um preço próprio.
- O produto certo cai por trás do balcão e some. O balcão repõe cada produto logo depois da entrega, porque outro cliente pode querer o mesmo.
- Solto fora da cabeça do cliente, o produto cai até o balcão ou até o fim da tela.
- Cada barraca começa só com o hambúrguer. As outras comidas são compradas no Shop e valem só para aquela barraca.

| Comida | Categoria | Rende por venda | Custa no Shop |
|---|---|---|---|
| Hambúrguer | Prato principal | 10 | 0 |
| Hot dog | Prato principal | 15 | 300 |
| Esfiha | Prato principal | 20 | 700 |
| Tacos | Prato principal | 26 | 1.500 |
| Burrito | Prato principal | 34 | 3.200 |
| Pizza | Prato principal | 44 | 6.500 |
| Balde de frango | Prato principal | 57 | 13.000 |
| Sushi | Prato principal | 74 | 26.000 |
| Feijoada | Prato principal | 95 | 52.000 |
| Costela com barbecue | Prato principal | 125 | 100.000 |
| Batata | Acompanhamento | 6 | 150 |
| Arroz | Acompanhamento | 8 | 400 |
| Breadsticks | Acompanhamento | 11 | 900 |
| Salada | Acompanhamento | 14 | 1.800 |
| Purê de batata | Acompanhamento | 18 | 3.600 |
| Nachos | Acompanhamento | 24 | 7.500 |
| Onion rings | Acompanhamento | 31 | 15.000 |
| Refrigerante de cola | Bebida | 4 | 50 |
| Garrafa d'água | Bebida | 5 | 120 |
| Refrigerante de laranja | Bebida | 6 | 250 |
| Refrigerante de limão | Bebida | 7 | 450 |
| Refrigerante de uva | Bebida | 8 | 700 |
| Leite | Bebida | 9 | 1.000 |
| Café | Bebida | 11 | 1.600 |
| Suco de laranja | Bebida | 13 | 2.500 |
| Suco de abacaxi | Bebida | 15 | 3.800 |
| Suco de morango | Bebida | 17 | 5.500 |
| Chocolate quente | Bebida | 20 | 8.500 |
| Milkshake | Bebida | 25 | 14.000 |

Depois de comprada, a comida sobe de nível:
- Cada nível soma 5% do valor dela, até o nível 100, em que ela vale 6 vezes mais.
- O primeiro nível custa 10 vezes o valor da comida, e cada um dos seguintes sobe 8%.
- O nível é de cada comida em cada loja. Trocar de comida não perde os níveis da outra.
- **PENDENTE:** preços finais das comidas e dos níveis.
- A arte das comidas é provisória.

## Dinheiro
- **Dinheiro da loja (verde):** cada loja tem o seu, que vem só das vendas e gorjetas dela. Paga as comidas, os upgrades e as skins daquela loja.
- **Segunda moeda (azul):** aparece no menu principal, com um diamante no lugar do cifrão. Todo dinheiro que entra em qualquer loja soma o mesmo valor nela. Gastar numa loja não diminui a segunda moeda. Compra lojas novas.
- **PENDENTE:** outros usos da segunda moeda, como o prestígio, que vai zerar tudo.
- Cada item paga quando some atrás do balcão, com o valor subindo dali.

## Janelas
- Cada janela é uma loja e funciona de forma independente.
- A parte de cima serve para arrastar a janela e tem:
  - botão que diminui a janela;
  - botão que aumenta a janela;
  - botão de lista, que abre o dropdown da loja;
  - botão de casinha, que abre o menu principal.
- No canto direito do visor de dinheiro ficam os botões de Upgrades (seta) e de Foods (hambúrguer), para não cobrir o enfeite da moldura.
- São 3 tamanhos de janela: 1x, 2x e 3x. Toda loja começa em 2x, a primeira e as compradas. O menu principal tem tamanho próprio, só em 2x e 3x, e começa em 3x. Nele, esses botões mudam as letras, e a janela muda junto.
- O menu principal também estica pelas beiradas e pelos cantos, como uma janela do Windows, e o lado oposto fica parado. As letras continuam do mesmo tamanho, e as listas mostram mais itens. O mínimo é o tamanho inicial, e o máximo é a tela. A beirada encaixa nas janelas vizinhas e, dentro de um grupo, para ao encostar em outra. O tamanho fica salvo.
- Os tamanhos se completam: uma loja 2x tem o tamanho exato de 2 lojas 1x mais o espaço entre elas, e uma 3x o de 3 lojas mais os 2 espaços. Vale na largura e na altura.
- As janelas ficam dentro de uma tela transparente única.
- Com "Always on top" ligado, o jogo continua na tela com o Windows + D e não pode ser minimizado. Desligado, ele minimiza como qualquer programa.
- Ao arrastar uma loja para perto de outra, ela encaixa: encosta pelas laterais, por cima ou por baixo, e alinha as pontas. O espaço entre elas é igual em todos os lados. Puxar mais solta.
- A loja nova aparece encaixada num espaço livre ao lado das outras.
- Duas lojas soltas que se encaixam formam um grupo, com uma moldura em volta, de fundo bem transparente, e uma barra "Group" em cima. Arrastar a barra move todas juntas, e arrastar uma loja separa só ela. As outras continuam no mesmo grupo, a não ser que sobre só uma.
- Um grupo encaixa em outro pela moldura, e os dois continuam separados, cada um com a sua barra. Uma loja solta também encaixa por fora de um grupo sem entrar nele. Para entrar, ela precisa ser puxada para dentro da área do grupo, e ao soltar vai para o lugar livre mais perto. A moldura se ajusta durante o arrasto, quando uma loja entra, sai ou anda dentro dele. O grupo para inteiro na borda da tela.
- A barra do grupo tem botões de diminuir e aumentar, que mudam todas as lojas dele um tamanho de cada vez e já arrumam os lugares. O desenho do grupo se mantém, e se não couber na tela as lojas se arrumam em fileiras. As que já estão no limite ficam como estão, e o menu principal não muda de tamanho. O botão apaga quando não há para onde ir.
- O menu principal encaixa e entra nos grupos como uma loja. Ao fechar, sai do grupo, e a moldura se ajusta às lojas que sobraram. Ao abrir, volta para o mesmo lugar no grupo, mesmo que ele tenha andado, ou para o espaço livre mais perto.
- A loja tem uma moldura e um fundo atrás do cliente, que mudam com as skins.

## Menus da loja e menu principal
A loja tem quatro botões de menu. Os três primeiros abrem um menu dentro dela, só com o que é daquela loja:
- **Upgrades** e **Foods:** abrem com um clique e fecham com outro. Foods tem uma aba por categoria, para caber muitas comidas. Uma comida comprada tem dois botões: um para usar, e um verde para subir de nível, com o ganho e o preço, como "+5%  $ 252".
  - Uma bolinha amarela aparece no botão quando o dinheiro dá para uma compra que o jogador ainda não viu naquela loja. Ela some ao abrir a janela e só volta com uma compra nova. O próximo nível de um upgrade, ou da comida em uso, conta como compra nova.
- **Lista:** abre um dropdown com Skins e Statistics.
  - Skins vende as skins e escolhe quais a loja usa.
  - Statistics mostra o total que a loja já faturou, a média por segundo do último minuto, quantas comidas vendeu e quantos clientes atendeu.
- **Casinha:** abre o menu principal, com a segunda moeda, a compra de lojas, Upgrades, Foods, Statistics, Settings, Events e fechar o jogo. Embaixo do dinheiro, mostra quanto todas as lojas juntas fazem por segundo, na média do último minuto. Tudo entre Upgrades e Events aparece no lugar dele, na mesma janela, com um botão de voltar em cima. Upgrades e Foods compram para todas as lojas de uma vez, cada uma com o dinheiro dela, e têm a mesma bolinha dos botões da loja.

No menu principal, o X e o Esc fecham tudo, e a casinha volta para a lista do menu. Todas as telas têm o mesmo tamanho do menu. Statistics mostra os mesmos números da loja, somando todas.

Menus das lojas:
- Caem da barra de cima da loja, como o dropdown, e preenchem toda a área de vendas e clientes, até o visor de dinheiro. O fundo é um pouco transparente, e a loja continua funcionando atrás.
- A barra da loja fica livre, com todos os botões dela. O de lista fecha o menu e abre o dropdown no lugar.
- Deixam livre o visor de dinheiro, com os botões de Upgrades e Foods.
- Cada loja tem o seu, e vários podem ficar abertos ao mesmo tempo. Na mesma loja, abrir um troca o outro.
- Andam e mudam de tamanho junto com a loja. Têm só o botão de fechar.
- Com um menu aberto, não dá para pegar as comidas que estão atrás dele.
- São iguais em todas as skins. O menu principal e as telas dele têm uma moldura própria, de letreiro de lanchonete.

Compras:
- O botão de compra é verde. Sem dinheiro, fica apagado. A partir de 1 milhão, o preço fica curto, como "$ 2,55M", arredondado para cima.
- Com o mouse em cima do nome ou da foto, um balão ao lado da janela explica o item. Têm balão os upgrades, as comidas, as skins à venda, "New store" e, em Settings, "Always on top" e "Store groups".
- Nos upgrades da loja, o balão mostra o efeito de agora e o do próximo nível. Nos do menu principal, tem só a explicação.
- Com o mouse em qualquer parte de um upgrade do menu principal, cada loja mostra o nível dela numa etiqueta amarela no topo. Numa comida, a etiqueta mostra o nível em quem já tem ela, e fica apagada com um ✖ em quem não tem.
- Com o mouse no botão de compra do menu principal, a etiqueta fica verde nas lojas que vão receber, e apagada nas outras. Num upgrade, a verde mostra o nível de agora e o próximo, como "8 > 9". Numa comida, mostra também os níveis, ou um "+" em quem vai comprar ela. Sem dinheiro para nenhuma loja, a etiqueta não muda.

- **PENDENTE:** preços finais de upgrades e skins.
- Barraca nova se compra no menu principal, com a segunda moeda. Começa zerada: sem dinheiro, sem upgrades e só com o hambúrguer. Preço provisório: a segunda custa 500, e cada próxima custa o dobro. O limite é 10.
- Settings tem idioma (português do Brasil, espanhol, inglês e japonês), volume, "sempre no topo", ligar ou desligar os grupos de lojas (ligados por padrão) e apagar o progresso, com confirmação.
- O Esc abre e fecha o menu principal.

## Upgrades
Comprados no Shop, valem só para a barraca que comprou. Preços provisórios.

A janela Upgrades do menu principal tem os mesmos upgrades, mas compra para várias lojas de uma vez:
- Cada clique compra um nível em cada loja, e cada loja paga o dela. O botão mostra a soma.
- Só entram as lojas que têm dinheiro para o próprio nível. A linha mostra quantas são, como "For 3 stores" e "3/7".
- Lojas no nível máximo ficam de fora da conta. Se nenhuma tem dinheiro, o botão fica apagado, com o preço da que está mais perto de conseguir.

A janela Foods do menu principal segue as mesmas regras:
- Um botão só: as lojas que não têm a comida compram e já começam a vender ela, e as que têm sobem um nível.
- A troca de comida continua sendo feita em cada loja.
- "Earns" é quanto a comida rende sem os níveis e os upgrades, que mudam de loja para loja.

| Item | O que faz | Preço |
|---|---|---|
| Mais clientes | 20% mais clientes por nível | 100, sobe 12% a cada nível |
| Preço melhor | Cada venda rende 20% a mais por nível | 150, sobe 12% a cada nível |
| Gorjetas melhores | A chance de gorjeta sobe 0,5 ponto por nível | 200, sobe 8% a cada nível |
| Fome grande | A chance de um pedido completo, com uma comida de cada categoria à venda, sobe 1 ponto por nível | 250, sobe 8% a cada nível |
| Gorjeta gorda | A gorjeta cresce 5% do valor do pedido por nível | 300, sobe 8% a cada nível |
| Mão de ouro | O que o jogador entrega na mão rende 10% a mais por nível | 400, sobe 8% a cada nível |
| Praça de alimentação | A loja rende 0,5% a mais por nível para cada outra loja do mesmo grupo | 500, sobe 8% a cada nível |
| Sequência | Cada entrega seguida na mão rende 0,5% a mais por nível que a anterior, até 10 entregas | 600, sobe 8% a cada nível |
| Cliente VIP | A chance de vir um cliente dourado, que paga 5 vezes mais, sobe 0,2 ponto por nível | 800, sobe 8% a cada nível |
| Atendente | Entrega os pedidos sozinho, só com o jogo aberto. Depois do primeiro nível, cada um soma 5% de velocidade | 1.000 o primeiro, 100 o segundo, e sobe 4% a cada nível |

- Todos os upgrades vão até o nível 100.
- O Atendente leva um produto a cada 2,5 segundos no primeiro nível. O tempo é provisório.
- Ele aparece como uma mão de luva branca e manga vermelha, que descansa no balcão. Quando uma comida cai fora da janela, o braço se estica até ela e traz de volta, no dobro do tempo.
- A sequência é de cada loja e acaba depois de 8 segundos com cliente esperando sem entrega na mão. Sem cliente esperando, o tempo não passa. O valor que sobe mostra quantas entregas ela tem, como "x3".
- Mão de ouro e Sequência se somam, e não valem para o Atendente. O menu principal não conta como loja na Praça de alimentação.
- A gorjeta do cliente VIP também é maior, porque segue o valor que ele pagou.
- As vendas contam até os centavos, para todo nível fazer diferença, mas a tela mostra números inteiros. Os centavos aparecem só no balão da comida e no ganho por segundo.

## Eventos
A cada 10 a 20 minutos, com o jogo aberto, um dos dois eventos acontece em todas as lojas. O nome dele aparece no alto da tela.
- **Rush hour (45 segundos):** as lojas ficam sempre com 3 clientes. Quando um sai, o próximo já vem. Lâmpadas coloridas correm em volta das janelas, com brilho, faíscas e confete.
- **Earthquake (6 segundos):** as lojas tremem, e as comidas do balcão voam para fora e caem no fim da tela, nunca no balcão de outra loja. O Atendente busca as dele, e nas lojas sem ele quem recolhe é o jogador.
- A janela Events, no menu principal, mostra o tempo até o próximo e começa qualquer um na hora. É só para testes e precisa sair antes do lançamento.
- **PENDENTE:** tempos finais.

## Skins
Só visuais. Cada loja compra as suas em Skins, no dropdown, com o dinheiro dela, e já começa a usar. A skin comprada só vale para aquela loja, e trocar entre as já compradas é de graça.

São 2 categorias, e a loja usa uma de cada. Preços provisórios.

| Moldura | Background | Preço |
|---|---|---|
| Wood | Diner | Já vêm |
| Forest | Cafe | 300 cada |
| Ocean | Retro | 600 cada |
| Sakura | Pizzeria | 1.000 cada |
| Midnight | Sushi | 2.000 cada |
| Royal | City | 5.000 cada |

## Efeitos e som
Só mudam o que se vê e se ouve, nunca as regras.
- **Comida:** cresce com o mouse em cima, inclina e faz sombra na mão, estica na queda, e amassa com poeira e migalhas ao pousar.
- **Cliente:** toca o sino ao chegar, fala com um tom de voz sorteado, se anima quando o jogador pega algo do pedido, balança a cabeça para o que não pediu e sai com corações.
- **Entrega:** cada produto do mesmo pedido soa mais agudo que o anterior.
- **Dinheiro:** moedas voam do balcão até o visor, e o número corre até o valor novo. Gastar pisca em vermelho.
- **Janelas:** abrem e fecham com animação, inclinam ao arrastar e dão um tranco ao encaixar.
- **Botões e compras:** botões reagem ao mouse e ao clique, e os desligados tremem. Compras soltam brilhos, e uma loja nova ganha confete.
- Lojas com Atendente fazem sons mais baixos.
- **PENDENTE:** sons finais. Os atuais são provisórios.

## Progressão
- Infinita: ganhar mais dinheiro e melhorar as lojas.
- O progresso é salvo sozinho a cada pagamento, ao mover ou mudar o tamanho de uma janela e ao fechar: segunda moeda, barracas, grupos, e de cada loja o dinheiro, as estatísticas, as comidas, os upgrades e as skins, e lugar e tamanho das janelas.
- A parte idle é o Atendente, que entrega os pedidos sozinho.
