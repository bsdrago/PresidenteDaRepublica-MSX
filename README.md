# PresidenteDaRepublica-MSX

Tradução para C# (terminal) do "simulador" Presidente da República, desenvolvido em MSX-BASIC no livro:

> Oscar Julio Burd. *Simulações no MSX*. 1ª edição. São Paulo: McGraw-Hill, 1987.

Existe também um remake em Unity, com o visual do MSX: [PresidenteDaRepublica](https://github.com/bsdrago/PresidenteDaRepublica).

## Código MSX

O arquivo `PresidenteDaRepublicaMSX/President.bas` é a listagem original do livro.

## Versão C#

Projeto .NET 10 para o terminal. Para jogar:

```
dotnet run --project PresidenteDaRepublicaMSX
```

- `Economia.cs`: a simulação econômica, com os mesmos nomes de variáveis do BASIC. É o mesmo arquivo do remake em Unity, então as duas versões calculam exatamente igual.
- `President.cs`: o fluxo do jogo e o terminal estilo MSX (texto branco em fundo azul, `INPUT` com `?`, `?Redo from start` em resposta inválida, S/N com uma tecla só, como o `INKEY$`).

O comportamento segue o programa original do disco, inclusive o que parece erro de digitação: a "MUDANCA NO NIVEL DE VIDA" aparece desde o 1º trimestre (`Y+7/4`) e o relatório sempre mostra 0 % de desemprego (`UX1DOD` vale 0). No fim da partida dá para jogar de novo (no MSX o programa parava).

A estratégia para ficar mais tempo no poder está em [Docs/Estrategia.md](Docs/Estrategia.md) (também em [.txt](Docs/Estrategia.txt) e [.pdf](Docs/Estrategia.pdf)).

![Presidente da republica](pics/screenshot.png)
