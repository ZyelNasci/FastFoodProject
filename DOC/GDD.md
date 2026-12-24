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
- Um cliente por vez em cada janela.
- O tempo do próximo cliente começa a contar quando o atual vai embora.
- Tempo provisório: de 2 a 6 segundos. **PENDENTE:** valores finais.
- A aparência é sorteada: tom de pele, cabelo, barba, óculos, roupa e estampa.
- Um produto que ele não pediu não é aceito e cai.

## Produtos
- São 3 categorias: prato principal (hambúrguer, hot dog), acompanhamento (batata) e bebida (refrigerante, drinks).
- A barraca vende no máximo 3 produtos, um de cada categoria. Uma comida só substitui outra da mesma categoria.
- Ficam em cima do balcão.
- Cada produto tem um preço próprio.
- O produto certo cai por trás do balcão e some. O balcão só é reposto depois que o pedido todo é entregue.
- Solto fora da cabeça do cliente, o produto cai até o balcão ou até o fim da tela.
- Cada barraca começa só com o hambúrguer. As outras comidas são compradas no Shop e valem só para aquela barraca.

| Comida | Categoria | Rende por venda | Custa no Shop |
|---|---|---|---|
| Hambúrguer | Prato principal | 10 | 0 |
| Hot dog | Prato principal | 15 | 300 |
| Batata | Acompanhamento | 6 | 150 |
| Refrigerante | Bebida | 4 | 50 |

- **PENDENTE:** preços finais e lista completa de comidas.
- A arte do refrigerante e do hot dog é provisória.

## Dinheiro
- É um só, somado de todas as janelas.
- Todas as barracas e o menu principal mostram o mesmo valor: o dinheiro total.
- Serve para desbloquear comidas, upgrades e janelas adicionais.
- Cada item paga quando some atrás do balcão, com o valor subindo dali.

## Janelas
- Cada janela é uma loja e funciona de forma independente.
- A parte de cima serve para arrastar a janela e tem:
  - botão que diminui a janela;
  - botão que aumenta a janela;
  - botão de lista, que abre o dropdown da loja;
  - botão de casinha, que abre o menu principal.
- São 3 tamanhos de janela: 1x, 2x e 3x. A loja começa no menor. O menu principal tem tamanho próprio, só em 2x e 3x, e começa em 2x.
- Os tamanhos se completam: uma loja 2x tem o tamanho exato de 2 lojas 1x mais o espaço entre elas, e uma 3x o de 3 lojas mais os 2 espaços. Vale na largura e na altura.
- As janelas ficam dentro de uma tela transparente única.
- Ao arrastar uma loja para perto de outra, ela encaixa: encosta pelas laterais, por cima ou por baixo, e alinha as pontas. O espaço entre elas é igual em todos os lados. Puxar mais solta.
- A loja nova aparece encaixada num espaço livre ao lado das outras.
- Duas lojas soltas que se encaixam formam um grupo, com uma moldura em volta, de fundo bem transparente, e uma barra "Group" em cima. Arrastar a barra move todas juntas, e arrastar uma loja separa só ela. As outras continuam no mesmo grupo, a não ser que sobre só uma.
- Um grupo encaixa em outro pela moldura, e os dois continuam separados, cada um com a sua barra. Uma loja solta também encaixa por fora de um grupo sem entrar nele. Para entrar, ela precisa ser puxada para dentro da área do grupo, e ao soltar vai para o lugar livre mais perto. A moldura se ajusta durante o arrasto, quando uma loja entra, sai ou anda dentro dele. O grupo para inteiro na borda da tela.
- A loja tem uma moldura e um fundo atrás do cliente, que mudam com as skins.

## Menus da loja e menu principal
A barra da loja tem dois botões de menu:
- **Lista:** abre um dropdown com Foods, Upgrades, Skins e Statistics. Cada opção abre uma janela colada na loja, com as compras só daquela loja.
  - Foods tem uma aba por categoria, para caber muitas comidas.
  - Skins só escolhe quais a loja usa, entre as já compradas.
  - Statistics mostra o total que a loja já faturou, a média por segundo do último minuto, quantas comidas vendeu e quantos clientes atendeu.
  - Só uma loja fica com essa janela aberta por vez.
- **Casinha:** abre o menu principal, com a compra de lojas, Skins, Settings e fechar o jogo. Skins e Settings abrem janelas coladas nele.

Janelas coladas:
- Andam e mudam de tamanho junto com a janela principal, arrastando qualquer uma das duas.
- Ficam à direita, ou à esquerda se não couber ou se só a direita tiver outra janela. Trocam de lado sozinhas na borda e nunca saem da tela.
- Têm só o botão de fechar. Fechar o menu principal fecha a janela colada nele.
- As da loja usam as cores da moldura que a loja está usando. O menu principal, Skins e Settings têm uma moldura própria, de letreiro de lanchonete.

- **PENDENTE:** preços finais de upgrades e skins.
- Barraca nova se compra no menu principal. Preço provisório: a segunda custa 500, e cada próxima custa o dobro. O limite é 10.
- Settings tem volume, "sempre no topo", ligar ou desligar os grupos de lojas (ligados por padrão) e apagar o progresso, com confirmação.
- O Esc abre e fecha o menu principal.

## Upgrades
Comprados no Shop, valem só para a barraca que comprou. Preços provisórios.

| Item | O que faz | Preço |
|---|---|---|
| Mais clientes | O próximo cliente chega 10% mais rápido por nível, até o nível 5 | 100, dobra a cada nível |
| Preço melhor | Cada venda rende 20% a mais por nível, até o nível 10 | 150, dobra a cada nível |
| Atendente | Entrega os pedidos sozinho, mais devagar que o jogador, só com o jogo aberto | 1.000 |

- O Atendente leva um produto a cada 2,5 segundos. O tempo é provisório.
- O preço de venda com bônus é arredondado para um número inteiro.

## Skins
Só visuais. Compradas no menu principal, valem para o jogo todo: a skin comprada pode ser usada em qualquer loja, e em várias ao mesmo tempo. Cada loja escolhe as suas no Shop, de graça.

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
- O progresso é salvo sozinho a cada pagamento, ao mover ou mudar o tamanho de uma janela e ao fechar: dinheiro total, estatísticas de cada loja, skins compradas, barracas, grupos, comidas, upgrades e skins em uso de cada uma, e lugar e tamanho das janelas.
- A parte idle é o Atendente, que entrega os pedidos sozinho.
