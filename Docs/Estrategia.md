# Presidente da República — Estratégia para ficar mais tempo no poder

Estratégia encontrada simulando a economia do jogo (`PresidenteDaRepublicaMSX/Economia.cs`, port fiel da listagem MSX).

**Resultado:** seguindo a estratégia, o presidente chega a **100 anos no poder** (o limite da simulação), mesmo errando os valores em até 20%. Com valores fixos, o melhor resultado foi cerca de 4 anos.

## Como o jogo funciona (o que importa)

- **Inflação** ≈ `10 × (gastos + investimentos) / CN + novo salário / salário antigo`. O CN é uma constante econômica escondida que cresce com a inflação.
- **Investimentos públicos** = `CN × 67 / inflação²`. Inflação baixa faz o investimento explodir no trimestre seguinte, e isso puxa a inflação para cima de novo. A economia oscila.
- **Nível de vida** compara o PIB real com uma base que cresce com a inflação, sempre composta. O PIB cresce principalmente com `salário × população`.
- **Derrota** quando: inflação ≥ 15%, desemprego ≥ 15%, caixa ≤ -1000 ou mudança no nível de vida ≤ -15% (a partir do 1º ano).

## A estratégia

### 1. Aumente o salário mínimo pelo menos 20% todo trimestre (30% é bom)

É a regra mais importante:

- O salário entra na inflação só como `novo ÷ antigo`. Um aumento de 30% soma ~1,3 ponto.
- Salário maior aumenta a arrecadação de impostos mais do que o custo do desemprego, então o caixa sobe.
- Só o salário faz o PIB crescer no mesmo ritmo que a base do nível de vida.
- Sem esse aumento você perde pelo nível de vida em uns 3 a 5 anos, qualquer que seja o resto.

### 2. Gastos do governo: na direção contrária do investimento público

A armadilha do jogo: inflação baixa faz o investimento público explodir no trimestre seguinte, e aí a inflação dispara. Os gastos servem para amortecer isso. Olhe a **Inflação** e o **Invest. publicos** na tela e use a tabela:

| Inflação na tela | Gastos do governo           |
|------------------|-----------------------------|
| até 8%           | **0**                       |
| 9%               | 15% do investimento         |
| 10%              | 40% do investimento         |
| 11%              | 70% do investimento         |
| 12%              | igual ao investimento       |
| 13%              | 1,4 × o investimento        |
| 14% ou mais      | 1,9 × o investimento        |

A ideia é manter a inflação perto de 9–10%. **Inflação baixa é tão perigosa quanto alta.**

### 3. Imigrantes não fazem diferença

Para durar mais, tanto faz responder S ou N.

## Exemplo: começo de uma partida

| Trimestre | Inflação | Invest. | Gastos informados | Salário informado |
|-----------|----------|---------|-------------------|-------------------|
| 1         | 5%       | 236     | 0                 | 130               |
| 2         | 7%       | 425,6   | 0                 | 169               |
| 3         | 11%      | 188,1   | 132               | 220               |
| 4         | 8%       | 420,3   | 0                 | 286               |
| 5         | 9%       | 328,4   | 49                | 372               |
| 6         | 8%       | 510,9   | 0                 | 484               |
| 7         | 10%      | 377,9   | 151               | 629               |
| 8         | 9%       | 463,6   | 70                | 818               |

## Resultados da simulação

300 partidas por estratégia, com ruído aleatório nos valores informados (simula um jogador que erra as contas):

| Estratégia                                 | Ruído | Duração mediana |
|--------------------------------------------|-------|-----------------|
| Valores padrão fixos (gastos 118, sal. 100) | —     | ~2 anos         |
| Melhor combinação de valores fixos         | —     | ~4 anos         |
| Tabela + salário sem aumento               | 5%    | 3,3 anos        |
| Tabela + salário +10% por trimestre        | 5%    | 4,8 anos        |
| Tabela + salário +20% a +50% por trimestre | 5%    | 100 anos        |
| Tabela + salário +30% por trimestre        | 20%   | 100 anos        |

## Observações de design

Do jeito que o original funciona, quem descobre essa regra não perde nunca. Possíveis ajustes para o remake:

- O jogo aceita **gastos negativos** (como o BASIC aceitava), provavelmente outra brecha. Recusar valores negativos.
- Colocar um mandato com fim (por exemplo, ganhar ao completar 4 ou 8 anos).
- Eventos aleatórios (crise, safra ruim) para que uma regra fixa não baste.
