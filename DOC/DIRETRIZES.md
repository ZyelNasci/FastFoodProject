# Diretrizes do Projeto — FastFood

## Equipe
- **Zyel** — Programador/Dev.

## Regras de trabalho
1. **Planejar antes de executar.** Toda ação é discutida primeiro. Só executa depois da permissão do Zyel.
2. **Nada de mecânicas ou sistemas novos por conta própria.** Só entra o que o Zyel aprovar.
3. **Comunicação direta, rápida e fácil de entender.** Sempre em português.
4. **Pequenas decisões podem ser tomadas sem perguntar**, desde que sejam sempre avisadas ao Zyel e incluídas na próxima PR, num report curto em lista (o que foi decidido e por quê), sem seção própria. Mecânicas, sistemas novos e mudanças grandes continuam precisando de aprovação (regras 1 e 2).
5. **Commit e PR só quando o Zyel pedir.**

## Código
- **Sempre em C#.** Nada de GDScript.
- Nomes de variáveis, métodos e classes em inglês.
- Todo método tem um comentário em português (BR) dizendo o que faz.
- Toda variável que aparece no Inspector (`[Export]`) tem um comentário `/// <summary>` em português (BR).

## Arte
- **Nunca usar contorno preto**, a não ser que combine com o item. O contorno pode destacar, mas numa cor que combine, como um tom mais escuro da cor do próprio item.

## Ferramentas
- Godot 4.8 com C# (a versão ".NET"; a padrão não roda o projeto) e .NET SDK 10.

## Documentação
- Fica na pasta `DOC`, na raiz do repositório, ao lado da pasta do projeto Godot (`fastfood`), não dentro dela.
- `DIRETRIZES.md` — estas regras.
- `MEMORIAS.md` — decisões e combinados, com data.
- `COMO_ADICIONAR_CONTEUDO.md` — passo a passo para comida e cliente novos.
- `GDD.md` — documento de design do jogo.
- `IDEIAS.md` — ideias para o futuro, ainda não combinadas.
