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
- Com as vantagens do prestígio Double order e Triple order, cada produto do pedido tem 30% de chance de vir repetido: 2 vezes ou, com a segunda, 2 ou 3. O balão mostra um ícone só, com "2x" ou "3x", e cada entrega diminui a conta.
- Num pedido de 3 produtos, os ícones ficam apertados no balão, com o do meio na frente. O balão nunca sai da janela.
- Ao receber tudo, o cliente tem 2% de chance de dar uma gorjeta do mesmo valor do pedido, que sobe em dourado. Upgrades aumentam a chance e o valor.
- A aparência é sorteada: tom de pele, rosto, cabelo, barba, óculos, chapéu, roupa e estampa. As peças e as cores são as do universo em que o jogador está.
- Um produto que ele não pediu não é aceito e cai.

## Produtos
- São 3 categorias: prato principal, acompanhamento e bebida. Cada sabor de refrigerante e de suco é uma bebida própria.
- A barraca vende no máximo 3 produtos, um de cada categoria. Uma comida só substitui outra da mesma categoria.
- Ficam em cima do balcão.
- Cada produto tem um preço próprio.
- O produto certo cai por trás do balcão e some. O balcão repõe cada produto logo depois da entrega, porque outro cliente pode querer o mesmo.
- Solto fora da cabeça do cliente, o produto cai até o balcão ou até o fim da tela.
- Solto com a mão em movimento, ele sai com um pouco do embalo dela, de forma discreta: faz um arco curto, quica no chão, nos balcões e nas bordas da tela, e desliza até parar. Com a mão parada ou lenta, cai reto.
- Na mão do jogador, o produto de uma loja também serve para o cliente de outra. Quem recebe é a loja do cliente, pelo preço dela, e a outra só repõe o produto. O Atendente usa sempre a comida da loja que está atendendo.
- Cada barraca começa só com o hambúrguer. As outras comidas são compradas no Shop e valem só para aquela barraca.

| Comida | Categoria | Rende por venda | Custa no Shop |
|---|---|---|---|
| Hambúrguer | Prato principal | 10 | 0 |
| Hot dog | Prato principal | 14 | 80 |
| Esfiha | Prato principal | 20 | 300 |
| Tacos | Prato principal | 28 | 1.000 |
| Burrito | Prato principal | 40 | 3.000 |
| Pizza | Prato principal | 56 | 8.000 |
| Balde de frango | Prato principal | 80 | 16.000 |
| Sushi | Prato principal | 110 | 28.000 |
| Feijoada | Prato principal | 150 | 42.000 |
| Costela com barbecue | Prato principal | 200 | 60.000 |
| Picanha | Prato principal | 270 | 85.000 |
| Batata | Acompanhamento | 8 | 50 |
| Arroz | Acompanhamento | 12 | 250 |
| Breadsticks | Acompanhamento | 20 | 1.200 |
| Salada | Acompanhamento | 32 | 4.500 |
| Farofa | Acompanhamento | 42 | 8.000 |
| Purê de batata | Acompanhamento | 55 | 13.000 |
| Queijos | Acompanhamento | 75 | 19.000 |
| Nachos | Acompanhamento | 95 | 26.000 |
| Legumes gratinados | Acompanhamento | 125 | 36.000 |
| Onion rings | Acompanhamento | 160 | 48.000 |
| Refrigerante de cola | Bebida | 6 | 30 |
| Garrafa d'água | Bebida | 8 | 100 |
| Refrigerante de laranja | Bebida | 11 | 300 |
| Refrigerante de limão | Bebida | 15 | 800 |
| Refrigerante de uva | Bebida | 20 | 1.800 |
| Leite | Bebida | 26 | 3.500 |
| Café | Bebida | 34 | 6.500 |
| Suco de laranja | Bebida | 44 | 11.000 |
| Suco de abacaxi | Bebida | 57 | 16.000 |
| Suco de morango | Bebida | 74 | 22.000 |
| Chocolate quente | Bebida | 95 | 30.000 |
| Milkshake | Bebida | 120 | 40.000 |
| Margarita | Bebida | 150 | 52.000 |

Depois de comprada, a comida sobe de nível:
- Cada nível soma 5% do valor dela, até o nível 100, em que ela vale 6 vezes mais.
- O primeiro nível custa 10 vezes o valor da comida, e cada um dos seguintes sobe 18%.
- O nível é de cada comida em cada loja. Trocar de comida não perde os níveis da outra.
- **PENDENTE:** preços finais das comidas e dos níveis.
- A arte das comidas é provisória.

## Dinheiro
- **Dinheiro da loja (verde):** cada loja tem o seu, que vem só das vendas e gorjetas dela. Paga as comidas, os upgrades e as skins daquela loja.
- **Royalties (azul):** a moeda do menu principal, com um diamante no lugar do cifrão. O jogador recebe 50% de tudo que entra em qualquer loja, e mais 10 pontos a cada prestígio, e a loja continua com o valor inteiro. Gastar numa loja não diminui os Royalties. Compram lojas novas. Um balão no visor explica a regra. O nome é provisório.
- **Estrelas:** vêm do prestígio e compram as vantagens permanentes.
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
- As janelas ficam dentro de uma tela transparente única, que cobre todos os monitores, menos a barra de tarefas.
- As lojas, os grupos e os menus podem ir de um monitor para o outro. Soltos entre dois, vão inteiros para o que tem mais deles. Uma janela grande demais para o monitor diminui, e as de um monitor desligado voltam para o mais perto.
- Os avisos, o Botão de dinheiro e o portal aparecem no monitor principal, e o prestígio e os troféus, no monitor em que o menu principal estava.
- Com "Always on top" ligado, o jogo continua na tela com o Windows + D e não pode ser minimizado. Desligado, ele minimiza como qualquer programa.
- Ao arrastar uma loja para perto de outra, ela encaixa: encosta pelas laterais, por cima ou por baixo, e alinha as pontas. O espaço entre elas é igual em todos os lados. Puxar mais solta.
- Num jogo novo e depois de um prestígio, a primeira loja aparece no meio do monitor principal.
- A loja nova aparece encaixada num espaço livre ao lado das outras.
- Duas lojas soltas que se encaixam formam um grupo, com uma moldura em volta, de fundo bem transparente, e uma barra "Group" em cima. Arrastar a barra move todas juntas, e arrastar uma loja separa só ela. As outras continuam no mesmo grupo, a não ser que sobre só uma.
- Um grupo encaixa em outro pela moldura, e os dois continuam separados, cada um com a sua barra. Uma loja solta também encaixa por fora de um grupo sem entrar nele. Para entrar, ela precisa ser puxada para dentro da área do grupo, e ao soltar vai para o lugar livre mais perto. A moldura se ajusta durante o arrasto, quando uma loja entra, sai ou anda dentro dele. O grupo para inteiro na borda da tela.
- A barra do grupo tem botões de diminuir e aumentar, que mudam todas as lojas dele um tamanho de cada vez e já arrumam os lugares. O desenho do grupo se mantém, e se não couber na tela as lojas se arrumam em fileiras. As que já estão no limite ficam como estão, e o menu principal não muda de tamanho. O botão apaga quando não há para onde ir.
- O menu principal encaixa e entra nos grupos como uma loja. Ao fechar, sai do grupo, e a moldura se ajusta às lojas que sobraram. Ao abrir, volta para o mesmo lugar no grupo, mesmo que ele tenha andado, ou para o espaço livre mais perto.
- A loja tem uma moldura e um fundo atrás do cliente, que mudam com as skins.

## Menus da loja e menu principal
A loja tem quatro botões de menu. Os três primeiros abrem um menu dela, só com o que é daquela loja:
- **Upgrades** e **Foods:** abrem com um clique e fecham com outro. Foods tem uma aba por categoria, para caber muitas comidas. Uma comida comprada tem dois botões: um para usar, e um verde para subir de nível, com o ganho e o preço, como "+5%  $ 252".
  - Uma bolinha amarela aparece no botão quando o dinheiro dá para uma compra que o jogador ainda não viu naquela loja. Ela some ao abrir a janela e só volta com uma compra nova. O próximo nível de um upgrade, ou da comida em uso, conta como compra nova.
- **Lista:** abre um dropdown com Skins e Statistics.
  - Skins vende as skins e escolhe quais a loja usa.
  - Statistics mostra o total que a loja já faturou, a média por segundo do último minuto, quantas comidas vendeu e quantos clientes atendeu.
- **Casinha:** abre o menu principal, com os Royalties, a compra de lojas, Upgrades, Foods, Recipes, Prestige, Achievements, Statistics, Settings, Events e fechar o jogo, cada botão com o seu ícone. Embaixo do dinheiro, mostra quantos Royalties entram por segundo, somando todas as lojas, na média do último minuto. Tudo entre Upgrades e Events aparece no lugar dele, na mesma janela, com um botão de voltar em cima. Upgrades e Foods compram para todas as lojas de uma vez, cada uma com o dinheiro dela, e têm a mesma bolinha dos botões da loja.

No menu principal, o X e o Esc fecham tudo, e a casinha volta para a lista do menu. Todas as telas têm o mesmo tamanho do menu. Statistics mostra os mesmos números da loja, somando todas.

Menus das lojas:
- Abrem numa segunda janela, colada ao lado da loja: à direita ou, sem espaço, à esquerda. Ela nunca fica na frente de outra loja, do menu principal nem do menu de outra loja.
- Sem espaço livre dos dois lados, por causa de outras janelas ou do fim da tela, o menu abre por cima da própria loja. Ele cai da barra de cima, como o dropdown, e preenche a área de vendas e clientes, até o visor de dinheiro. O fundo é um pouco transparente, e a loja continua funcionando atrás.
- A troca é na hora, com o menu aberto: se outra loja chega onde ele está, ele muda de lado ou vai para cima da loja, e volta para o lado quando abre espaço.
- Por cima da loja, a barra dela e o visor de dinheiro ficam livres, e o botão de lista fecha o menu e abre o dropdown no lugar. Ao lado, o menu continua aberto com o dropdown.
- Cada loja tem o seu, e vários podem ficar abertos ao mesmo tempo. Na mesma loja, abrir um troca o outro.
- Andam e mudam de tamanho junto com a loja. Têm só o botão de fechar. Ao lado, arrastar a barra do menu também leva a loja.
- Com o menu por cima, não dá para pegar as comidas que estão atrás dele.
- Ao lado, o menu tem a moldura da skin da loja. Por cima, é igual em todas as skins. O menu principal e as telas dele têm uma moldura própria, de letreiro de lanchonete.

Compras:
- O botão de compra é verde. Sem dinheiro, fica apagado. A partir de 1 milhão, o preço fica curto, como "$ 2,55M" ou "$ 1,20B", arredondado para cima. Os totais dos visores ficam curtos a partir de 1 bilhão, arredondados para baixo.
- Com o mouse em cima do nome ou da foto, um balão ao lado da janela explica o item. Têm balão os upgrades, as comidas, as skins pagas, o visor dos Royalties, "New store", o botão e as vantagens do prestígio e, em Settings, "Always on top" e "Store groups".
- Nos upgrades da loja, o balão mostra o efeito de agora e o do próximo nível. Nos do menu principal, tem só a explicação.
- Com o mouse em qualquer parte de um upgrade do menu principal, cada loja mostra o nível dela numa etiqueta amarela no topo. Numa comida, a etiqueta mostra o nível em quem já tem ela, e fica apagada com um ✖ em quem não tem.
- Com o mouse no botão de compra do menu principal, a etiqueta fica verde nas lojas que vão receber, e apagada nas outras. Num upgrade, a verde mostra o nível de agora e o próximo, como "8 > 9". Numa comida, mostra também os níveis, ou um "+" em quem vai comprar ela. Sem dinheiro para nenhuma loja, a etiqueta não muda.

- **PENDENTE:** preços finais de upgrades e skins.
- Barraca nova se compra no menu principal, com Royalties. Começa zerada: sem dinheiro, sem upgrades e só com o hambúrguer. Preço provisório: a segunda custa 1.000, e cada próxima custa 7 vezes mais. O limite é 10.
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
| Mais clientes | 20% mais clientes por nível | 25, sobe 28% a cada nível |
| Preço melhor | Cada venda rende 20% a mais por nível | 40, sobe 28% a cada nível |
| Gorjetas melhores | A chance de gorjeta sobe 0,5 ponto por nível | 1.000, sobe 23% a cada nível |
| Gorjeta gorda | A gorjeta cresce 5% do valor do pedido por nível | 3.000, sobe 23% a cada nível |
| Mão de ouro | O que o jogador entrega na mão rende 10% a mais por nível | 2.000, sobe 23% a cada nível |
| Prato caprichado | Todos os pratos principais valem 3% a mais por nível | 500, sobe 28% a cada nível |
| Porção caprichada | Todos os acompanhamentos valem 3% a mais por nível | 600, sobe 28% a cada nível |
| Copo cheio | Todas as bebidas valem 3% a mais por nível | 700, sobe 28% a cada nível |
| Luva de gala | O que o Atendente entrega rende 1% a mais por nível | 4.000, sobe 28% a cada nível |
| Praça de alimentação | A loja rende 0,5% a mais por nível para cada outra loja conectada a ela | 5.000, sobe 23% a cada nível |
| Pedido completo | Quem pede prato principal, acompanhamento e bebida paga 1% a mais por nível | 6.000, sobe 28% a cada nível |
| Bandeja dupla | A chance de o Atendente levar 2 comidas na mesma viagem sobe 0,3 ponto por nível | 10.000, sobe 28% a cada nível |
| Chef de cozinha | O bônus da receita à venda sobe 0,5 ponto por nível: no nível 100, 25% viram 75% | 12.000, sobe 28% a cada nível |
| Sequência | Cada entrega seguida na mão rende 0,5% a mais por nível que a anterior, até 10 entregas | 8.000, sobe 23% a cada nível |
| Cliente VIP | A chance de vir um cliente dourado, que paga 5 vezes mais, sobe 0,2 ponto por nível | 15.000, sobe 23% a cada nível |
| Atendente | Entrega os pedidos sozinho, só com o jogo aberto. Depois do primeiro nível, cada um soma 5% de velocidade | 1.000 o primeiro, 150 o segundo, e sobe 23% a cada nível |

- Todos os upgrades vão até o nível 100.
- O Atendente é o primeiro da lista, e os outros seguem do mais barato para o mais caro.
- O Atendente leva um produto a cada 2,5 segundos no primeiro nível. O tempo é provisório.
- O jogador pode pegar o produto da mão do Atendente, com um clique. A mão dele solta e volta, e a venda passa a ser do jogador, se ele entregar.
- Ele aparece como uma mão de luva branca e manga vermelha, que descansa no balcão. Quando uma comida cai fora da janela, o braço se estica até ela e traz de volta, no dobro do tempo.
- A sequência é de cada loja e acaba depois de 8 segundos com cliente esperando sem entrega na mão. Sem cliente esperando, o tempo não passa. O valor que sobe mostra quantas entregas ela tem, como "x3".
- Mão de ouro e Sequência se somam, e não valem para o Atendente.
- **Praça de alimentação:** contam as lojas encostadas, direto ou através de outras, com os grupos ligados ou desligados. O menu principal não conta nem faz a ligação entre duas lojas.
- **Bandeja dupla:** a segunda comida pula para a bandeja no caminho. Ela é do mesmo cliente ou, se ele não quer mais nada do balcão, de outro da mesma loja. Não vale para a ajuda a outras lojas no Three arms.
- A gorjeta do cliente VIP também é maior, porque segue o valor que ele pagou.
- As vendas contam até os centavos, para todo nível fazer diferença, mas a tela mostra números inteiros. Os centavos aparecem só no balão da comida e no ganho por segundo.

## Eventos
A cada 10 a 20 minutos, com o jogo aberto, um dos quatro eventos acontece em todas as lojas. O nome dele aparece no alto da tela. Vários eventos podem acontecer ao mesmo tempo: um não para o outro. Se o mesmo evento começa de novo, o tempo dele aumenta.
- **Rush hour (45 segundos):** as lojas ficam sempre com 3 clientes. Quando um sai, o próximo já vem. Lâmpadas coloridas correm em volta das janelas, com brilho, faíscas e confete.
- **Earthquake (6 segundos):** as lojas tremem, e as comidas do balcão voam para fora num arco, quicam e param no fim da tela, nunca no balcão de outra loja. Elas se espalham pela tela toda, sem cair uma em cima da outra. O Atendente busca as dele, e nas lojas sem ele quem recolhe é o jogador.
- **Three arms (45 segundos):** toda loja fica com 3 braços, até as que não têm Atendente, ou 4 se o Atendente já tem 2 mãos. Cada braço dá preferência à própria loja. Ele só sai quando os outros braços dela já bastam para os pedidos, só ajuda quem tem mais pedidos que braços prontos, da mais perto para a mais longe, e volta no meio do caminho se fizer falta. Quem recebe é a loja do cliente.
- **Money button (20 segundos):** aparece um botão grande, no espaço livre mais perto do meio da tela. Cada aperto dá um quarto da venda média da loja. Quando o jogador aperta, todas as lojas ganham. As mãos dos Atendentes param de atender e apertam também, e aí só ganha a loja dona da mão. Os clientes continuam esperando.
- **Loja de eventos:** a janela Events, no menu principal, mostra o tempo até o próximo evento sorteado e vende os eventos por Royalties. O evento comprado começa na hora, não muda o próximo sorteio e só pode ser comprado de novo depois de uma espera, que é só dele e conta com o jogo aberto. A bolha Short wait diminui essa espera em 25%. Cada compra deixa o evento 1,5 vez mais caro. O prestígio zera os preços e as esperas.

| Evento | Primeiro preço | Espera |
|---|---|---|
| Earthquake | ◆ 10.000 | 5 minutos |
| Rush hour | ◆ 25.000 | 10 minutos |
| Three arms | ◆ 50.000 | 10 minutos |
| Money button | ◆ 100.000 | 15 minutos |

- O botão Test, em cada evento da loja, começa ele de graça. É só para testes e precisa sair antes do lançamento.
- **PENDENTE:** tempos finais.

## Prestígio
Leva as lojas para outro universo e recomeça tudo: lojas, dinheiro, Royalties, comidas, upgrades, skins e estatísticas. Só ficam as estrelas, as vantagens permanentes, as conquistas, as opções e o lugar do menu principal.
- **Universos:** humanos, no começo, e depois orcs, máquinas, bruxas, cyberpunk, inferno, fadas, pessoas de gelo, beholders, cidade amarela (uma sátira dos Simpsons) e pessoas animais. O que muda são os clientes e o clima dentro das lojas. São 10 prestígios, e nas pessoas animais não há próximo.
- **Clima:** cada universo tem uma luz própria, que sobe do balcão e some antes do alto da parede, para o fundo original continuar aparecendo, e partículas atrás dos clientes. Orcs: folhas. Máquinas: faíscas. Bruxas: estrelas roxas e verdes. Cyberpunk: estática de TV, com uma faixa que sobe e uma falha rápida a cada 7 segundos, no lugar das partículas. Inferno: brasas. Fadas: brilhos. Pessoas de gelo: neve. Beholders: olhos que abrem no escuro. Cidade amarela: nuvens. Pessoas animais: patas. Os humanos não têm efeito.
- **Portal:** ao confirmar o prestígio, os menus fecham, todos os eventos acabam e os clientes vão embora. Um portal abre no meio da tela e suga as lojas, uma por uma, da mais perto para a mais longe, cada uma com as comidas dela, até as caídas fora. Quando ele some, a primeira loja aparece no universo novo. Dura de 3 a 11 segundos, conforme o número de lojas, e nesse tempo o jogador não mexe em nada.
- **Meta:** ganhar 150 milhões de Royalties no universo, contando os que já foram gastos. As seguintes são 1,5, 8, 35, 100, 250 e 600 bilhões e 1,6, 3,5 e 6 trilhões. Numa simulação sem os eventos, um jogador comum, que compra a cada minuto e nem sempre o melhor, leva 2 horas e 15 no primeiro prestígio e umas 75 horas nos 10. Quem compra sempre o melhor, sem parar, leva 1 hora e meia e 44 horas. Uma bolinha acende no menu principal e na casinha de todas as lojas quando dá para ir.
- **Royalties:** a parte do jogador sobe 10 pontos a cada prestígio: 50% no começo, 60% nos orcs, até 150% nas pessoas animais.
- **Estrelas:** 3, 4, 6, 8, 9, 11, 12, 14, 16 e 17, do primeiro ao décimo prestígio. A soma é sempre o preço da árvore inteira, hoje 100, então o jogador só completa a árvore no último prestígio, em qualquer ordem de compra. Passar da meta não dá mais estrelas. Se uma vantagem entrar ou mudar de preço, o jogo divide tudo de novo sozinho.
- **Tela de prestígio:** uma janela grande no meio da tela, com um céu estrelado, que abre no lugar do menu principal. Começa sempre no tamanho 2, e dá para mudar nos botões dela. À esquerda fica a viagem: o planeta de agora, a meta e o próximo planeta, com o botão de prestígio embaixo dele. Os planetas giram. O caminho entre eles acende conforme a meta, e o próximo fica apagado até ela ser batida. Cada universo tem o seu planeta. À direita ficam as estrelas e a árvore.
- **Vantagens permanentes:** são uma árvore de 24 bolhas, compradas com estrelas. Ela é maior que a tela e se arrasta com o mouse, até pegando em cima de uma bolha, que só é comprada com um clique parado. Botões de seta nas beiradas aparecem para os lados em que há mais e movem a árvore. Segurar continua movendo. A roda do mouse, ou a lupa no canto, afasta um nível e mostra a árvore inteira. Ela abre sempre na estrela do meio. No começo só estão abertas as ligadas à estrela do meio. Comprar uma bolha acende as linhas e abre as ligadas a ela. O mouse em cima mostra o que ela faz. As 24 custam 100 estrelas, o mesmo que os 10 prestígios dão.

| Bolha | O que faz | Estrelas | Abre depois de |
|---|---|---|---|
| Sales I | +25% em todas as vendas e gorjetas | 1 | começo |
| Sales II | +25% em todas as vendas e gorjetas | 3 | Sales I |
| Sales III | +25% em todas as vendas e gorjetas | 5 | Sales II |
| Sales IV | +25% em todas as vendas e gorjetas | 7 | Sales II |
| Tips | +3 pontos na chance de gorjeta | 2 | Sales I |
| VIP | +2 pontos na chance de cliente VIP | 4 | Tips |
| Events I | Eventos 25% mais frequentes | 1 | começo |
| Events II | Eventos 25% mais frequentes | 2 | Events I |
| Discount | Eventos 25% mais baratos na loja de eventos | 2 | Events I |
| Branch I | Começa cada universo com mais uma loja, e dá uma na hora | 2 | começo |
| Branch II | Começa cada universo com mais uma loja, e dá uma na hora | 4 | Branch I |
| Staff | Toda loja já vem com o Atendente. As abertas também recebem | 2 | começo |
| Quick hands | Atendentes 25% mais rápidos | 3 | Staff |
| Two hands | Todo Atendente tem 2 mãos, cada uma com a sua entrega | 10 | Quick hands |
| Manager I | Um mini gerente, que dá 10% a mais em cada venda da loja em que está | 3 | Branch I |
| Manager II | Mais um mini gerente | 5 | Manager I |
| Manager III | Mais um mini gerente | 9 | Manager II |
| Leadership I | Cada mini gerente passa a dar 20% | 4 | Manager I |
| Leadership II | Cada mini gerente passa a dar 30% | 7 | Leadership I |
| Leadership III | Cada mini gerente passa a dar 40% | 10 | Leadership II |
| Short wait | A espera para comprar de novo um evento é 25% menor | 3 | Discount |
| Fame | Clientes chegam 25% mais rápido | 2 | começo |
| Double order | Cada comida do pedido tem 30% de chance de vir 2 vezes | 3 | Fame |
| Triple order | A comida repetida pode vir até 3 vezes | 6 | Double order |

- **Mini gerentes:** andam em cima do balcão, na frente das comidas, sem atrapalhar o mouse. De 25 a 50 segundos depois, pulam num arco para outra loja, e um "+10%", ou mais com as vantagens Leadership, aparece na chegada. No ar, nenhuma loja ganha com eles. No Earthquake, eles caem no fim da tela, ficam deitados até acabar e pulam de volta para a mesma loja, que só então volta a ganhar. Cada um procura uma loja sem gerente e, se todas já têm, troca de lugar com o de lá. Com uma loja só, ficam nela, e os bônus se somam.
- **PENDENTE:** valores finais e o que acontece depois do último universo.

## Conquistas
Ficam em Achievements, no menu principal: uma estante de troféus grande, no meio da tela, com um nicho para cada conquista. As 50 aparecem de uma vez, 10 por prateleira, separadas por assunto. Em cima ficam quantas já foram desbloqueadas e uma barra. Trancada, o nicho fica escuro e só dá para ver o formato. Desbloqueada, ele acende e brilha. Com o mouse em cima, a imagem cresce e um balão mostra o que é preciso fazer, quanto falta e o prêmio, se houver. Ao desbloquear, um aviso aparece no alto da tela. Se forem várias de uma vez, o aviso diz quantas são, com os nomes embaixo, um pouco menores.

| Conquista | O que é preciso fazer |
|---|---|
| Service I a IV | Atender 1.000, 10.000, 100.000 e 500.000 clientes |
| Kitchen I a IV | Vender 10.000, 100.000, 200.000 e 1 milhão de comidas |
| Earnings I a IV | Faturar 100 mil, 1 milhão, 10 milhões e 1 bilhão com uma só loja |
| Prestige I a X | Uma para cada prestígio |
| Stores I e II | Comprar 1 e 5 lojas |
| Stores III | Ter o máximo de lojas, que é o limite do `ExpansionSettings` (hoje 10) |
| Main dishes I e II | Desbloquear 5 e 10 pratos principais |
| Sides I e II | Desbloquear 5 e 10 acompanhamentos |
| Drinks I e II | Desbloquear 5 e 10 bebidas |
| Frames I e II | Comprar 5 e 10 molduras diferentes. Hoje só existem 5 pagas |
| Backgrounds I e II | Comprar 5 e 10 fundos diferentes. Hoje só existem 5 pagos |
| Top upgrade | Chegar ao nível 100 em qualquer upgrade |
| Top recipe | Chegar ao nível 100 com qualquer comida |
| Perks I, II e III | Comprar 5, 10 e 15 vantagens permanentes |
| Events I, II e III | Ver 10, 50 e 200 eventos, sorteados ou comprados |
| VIPs I, II e III | Atender 10, 100 e 1.000 clientes VIP |
| Combos I e II | Descobrir 3 e 7 receitas |
| Food square (Quadradão) | Encaixar 4 lojas num quadrado de 2 por 2, sem nenhuma outra encaixada |
| Make the L (Faz o L) | Encaixar as lojas em forma de L. Dá 50% de desconto para comprar a Picanha, para sempre |

- São 50 conquistas. Clientes, VIPs, comidas vendidas, eventos, combos e lojas compradas somam todos os universos. O faturamento é o de uma loja num universo.
- A loja do começo e as que o prestígio dá não contam como compradas, mas contam para ter o máximo de lojas. Comidas e skins contam uma vez cada, mesmo em várias lojas, e continuam contando depois do prestígio. A comida que vem de graça conta, e as skins grátis não.
- **Faz o L:** uma coluna de 3 lojas ou mais e, saindo da base dela para a direita, uma fileira de mais 2 ou mais, como 3 de altura e 3 de largura. Nenhuma outra loja pode estar encaixada nelas. O menu principal não conta.
- Só apagar o progresso, em Settings, tranca as conquistas de novo.

## Combos e receitas
Uma loja que vende as 3 comidas de um combo ao mesmo tempo ganha 25% a mais em todas as vendas. Os combos são secretos: o jogador descobre um ao colocar as 3 comidas à venda na mesma loja. Um aviso no alto da tela mostra o nome, as comidas e o bônus, e a receita entra na tela de Receitas.

- A tela fica em Recipes, no menu principal: um cardápio de restaurante aberto, no meio da tela, com um item para cada receita, das mais baratas para as mais caras, e quantas já foram descobertas.
- Linhas douradas separam as receitas. A rolagem é livre, como nas outras telas.
- No lugar de cada uma que falta há uma cloche fechada, a tampa de prato de restaurante, sem nenhuma pista das comidas. As descobertas mostram o nome, as 3 comidas, uma frase e o bônus.
- O balão de uma comida mostra as receitas dela que já foram descobertas e quantas faltam.
- As receitas continuam depois de um prestígio. Só apagar o progresso esconde de novo.

| Receita | Prato principal | Acompanhamento | Bebida |
|---|---|---|---|
| Clássico | Hambúrguer | Batata | Refrigerante de cola |
| Lanchonete | Hambúrguer | Onion rings | Milkshake |
| Dia de jogo | Hot dog | Nachos | Refrigerante de cola |
| Dogão paulista | Hot dog | Purê de batata | Refrigerante de uva |
| Padaria | Esfiha | Queijos | Café |
| Mesa árabe | Esfiha | Salada | Suco de morango |
| Noite mexicana | Tacos | Nachos | Margarita |
| Almoço mexicano | Burrito | Arroz | Refrigerante de limão |
| Cantina | Pizza | Breadsticks | Refrigerante de uva |
| Noite da pizza | Pizza | Queijos | Refrigerante de cola |
| Jantar em família | Balde de frango | Purê de batata | Refrigerante de laranja |
| Almoço caseiro | Balde de frango | Legumes gratinados | Suco de morango |
| Dia de praia | Balde de frango | Farofa | Suco de abacaxi |
| Almoço leve | Sushi | Salada | Garrafa d'água |
| Almoço de domingo | Feijoada | Arroz | Suco de laranja |
| Feijoada completa | Feijoada | Farofa | Suco de laranja |
| Churrasco | Picanha | Farofa | Margarita |
| Rodízio | Picanha | Queijos | Suco de abacaxi |
| Barbecue | Costela com barbecue | Onion rings | Milkshake |
| Casa de carnes | Costela com barbecue | Legumes gratinados | Refrigerante de limão |

- **PENDENTE:** bônus finais.

## Skins
Cada loja compra as suas em Skins, no dropdown, com o dinheiro dela, e já começa a usar. A skin comprada só vale para aquela loja, e trocar entre as já compradas é de graça.

São 2 categorias, e a loja usa uma de cada. Preços provisórios.

| Moldura | Background | Preço |
|---|---|---|
| Wood | Diner | Já vêm |
| Forest | Cafe | 300 cada |
| Ocean | Retro | 600 cada |
| Sakura | Pizzeria | 1.000 cada |
| Midnight | Sushi | 2.000 cada |
| Royal | City | 5.000 cada |

**Sinergia:** lojas do mesmo grupo com a mesma skin vendem mais. A moldura e o fundo contam separados: cada um dá 5% para cada outra loja do grupo que também usa ele. As skins que já vêm com o jogo não contam. O balão da skin mostra quanto a loja ganha agora.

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
- As compras são rápidas no começo e ficam cada vez mais espaçadas. Numa simulação, sem os eventos, cada loja compra algo a cada 15 a 20 segundos nos primeiros 5 minutos do jogo, e a cada 3 minutos no fim do décimo prestígio. Nenhum upgrade chega ao nível 100 antes disso, se o jogador divide o dinheiro bem.
- O acompanhamento e a bebida rendem perto do prato principal da mesma fase, para compensar vender os três quando o atendimento é rápido.
- O progresso é salvo sozinho a cada pagamento, ao mover ou mudar o tamanho de uma janela e ao fechar: Royalties, barracas, grupos, e de cada loja o dinheiro, as estatísticas, as comidas, os upgrades e as skins, e lugar e tamanho das janelas.
- A parte idle é o Atendente, que entrega os pedidos sozinho.

## Peso do jogo
- Medido em 2026-12-31 num i7-13650HX com RTX 4060, com 10 lojas: cerca de 35% de um núcleo do processador a 60 FPS, e 70% a 143 FPS na Rush hour. Usa uns 300 MB de memória, e a build ocupa 190 MB.
- **PENDENTE:** requisitos mínimos, a testar num notebook simples, sem placa de vídeo dedicada.
