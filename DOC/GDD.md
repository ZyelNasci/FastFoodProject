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
- Cada janela mostra só o próprio faturamento, que é o total que ela já ganhou. O total do jogador aparece no menu principal.
- Serve para desbloquear comidas, upgrades e janelas adicionais.
- Cada item paga quando some atrás do balcão, com o valor subindo dali.

## Janelas
- Cada janela é uma loja e funciona de forma independente.
- A parte de cima serve para arrastar a janela e tem:
  - botão que diminui a janela;
  - botão que aumenta a janela;
  - botão de configuração.
- São 3 tamanhos de janela: 1x, 2x e 3x. A loja começa no menor. O menu principal tem tamanho próprio e começa em 2x.
- As janelas ficam dentro de uma tela transparente única.

## Menu da janela
O botão de configuração abre um dropdown com duas opções:
- **Shop:** compra comidas, upgrades, skins e outros itens só daquela janela.
  - Tem uma aba por categoria, para caber muitas comidas.
  - Abre do lado da loja e do mesmo tamanho dela.
- **Menu principal:** abre outra janela flutuante com o menu do jogo, onde ficam fechar o jogo, settings e o resto.

- **PENDENTE:** preços finais de upgrades e skins.
- Barraca nova se compra no menu principal. Preço provisório: a segunda custa 500, e cada próxima custa 3 vezes mais. O limite é 5.
- Settings tem "sempre no topo" e apagar o progresso, com confirmação. O volume entra quando houver som.
- O Esc abre e fecha o menu principal.

## Upgrades e skins
Comprados no Shop, valem só para a barraca que comprou. Preços provisórios.

| Item | O que faz | Preço |
|---|---|---|
| Mais clientes | O próximo cliente chega 10% mais rápido por nível, até o nível 5 | 100, dobra a cada nível |
| Preço melhor | Cada venda rende 20% a mais por nível, até o nível 10 | 150, dobra a cada nível |
| Atendente | Entrega os pedidos sozinho, mais devagar que o jogador, só com o jogo aberto | 1.000 |
| Skins | 3 cores para a janela da barraca, só visual | 200 cada |

- O Atendente leva um produto a cada 2,5 segundos. O tempo é provisório.
- O preço de venda com bônus é arredondado para um número inteiro.
- As skins são azul, verde e rosa. A vermelha original já vem.

## Progressão
- Infinita: ganhar mais dinheiro e melhorar as lojas.
- O progresso é salvo sozinho a cada pagamento, ao mover ou mudar o tamanho de uma janela e ao fechar: dinheiro total, barracas, faturamento, comidas, upgrades e skins de cada uma, e lugar e tamanho das janelas.
- A parte idle é o Atendente, que entrega os pedidos sozinho.
