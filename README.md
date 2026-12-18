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

Alguns erros de digitação da listagem foram corrigidos: `Y+7/4` → `Y+Z/4`, `—15` → `-15`, `M<O` → `M<0` e `UX1DOD` → `U*100/P`. No fim da partida dá para jogar de novo (no MSX o programa parava).

A estratégia para ficar mais tempo no poder está em [Docs/Estrategia.md](https://github.com/bsdrago/PresidenteDaRepublica/blob/master/Docs/Estrategia.md), no repositório do remake.

![Presidente da republica](https://github.com/bsdrago/PresidenteDaRepublica-MSX/blob/main/pics/screenshot.png?raw=true)
