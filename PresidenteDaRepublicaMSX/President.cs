using System.Globalization;

namespace SimulacaoPresidencial;

// Presidente da República (MSX) no terminal, seguindo a listagem President.bas.
// A simulação fica em Economia.cs, o mesmo arquivo do remake em Unity
// (github.com/bsdrago/PresidenteDaRepublica): mantenha os dois iguais.
static class President
{
    static readonly Economia Eco = new();
    static string AS = ""; // Nome do presidente

    static void Main()
    {
        Console.Title = "Presidente da Republica";
        Console.CancelKeyPress += (_, _) => RestaurarTerminal();
        CoresMsx();

        do
        {
            Inicializacao();          // 1070
            while (!Eco.Acabou)       // 1110-1230 LOOP PRINCIPAL
            {
                Eco.CrescerPopulacao();
                Impressao();
                Eco.Calcular();       // calculos + verificacoes de fim
            }
            FinalizaSimulacao();      // 2070
        }
        while (JogarDeNovo());

        RestaurarTerminal();
    }

    // 2350 INICIALIZACAO
    static void Inicializacao()
    {
        Eco.Inicializar();
        Cls();
        Print("DIGITE O SEU NOME, PRESIDENTE");
        do AS = Input("").Trim();
        while (AS.Length == 0);
    }

    // 1270 IMPRESSAO (e as perguntas ao presidente)
    static void Impressao()
    {
        Cls();
        Print("Presidente: " + AS);
        Print("No poder ha' " + Num(Eco.AnosNoPoder, "0.##") + " anos.");
        Print("=====================================");
        Print("--------- SITUACAO DO PAIS ----------");
        Print("=====================================");
        Print("Populacao: " + Num(Eco.P));
        Print("Desempregados: " + Int(Eco.U) + "  " + Num(Eco.TaxaDesemprego) + "%");
        Print("Sal.minimo: $" + Int(Eco.WO) + "  Inflacao: " + Int(Eco.IP) + "%");
        Print();
        Print("Gastos no ultimo periodo: $M " + Int(Eco.GE));
        Print("Custo do desemprego: $M " + Dec(Eco.GU));
        Print();
        Print("Entradas por impostos: $M " + Dec(Eco.GI));
        Print("Caixa atual: $M " + Dec(Eco.BD));
        Print("Produto Nacional Bruto: $M " + Dec(Eco.GDP));
        // 1410 IF Y+7/4 > .5: no programa original é mesmo "7" (conferido nos bytes do disco),
        // então a condição é sempre verdadeira e a linha aparece desde o 1º trimestre.
        Print("MUDANCA NO NIVEL DE VIDA " + Num(Eco.MudancaNivelDeVida) + "%");
        Print("Invest. publicos: $M " + Dec(Eco.IV));
        Print("-----------------------------------");
        Print("Sr.Presidente " + AS + ":");

        Eco.GE = InputNumero("Informe os gastos do governo $M");          // 1450
        Eco.DefinirSalarios(InputNumero("e os gastos com salarios $M"));  // 1470

        Print("E' a favor dos imigrantes (S/N) ?");                        // 1500
        char x = Tecla("SN");
        Print(new string(' ', 20) + "Ok... " + x);
        Thread.Sleep(500);
        if (x != 'S')
            return;

        Eco.ReceberImigrantes(InputNumero("Permitira' a entrada de quantos imigrantes", minimo: 0)); // 1570
    }

    // 2070 FINALIZA A SIMULACAO
    static void FinalizaSimulacao()
    {
        Cls();
        Print("Presidente " + AS + ":");
        Print();
        Print("A linha economica de sua administracao");
        Print("levou o nosso pais a um inaceitavel");
        switch (Eco.Motivo)
        {
            case MotivoRenuncia.Deficit:     Print("deficit de balanca."); break;
            case MotivoRenuncia.NivelDeVida: Print("nivel de vida."); break;
            case MotivoRenuncia.Inflacao:    Print("indice inflacionario."); break;
            case MotivoRenuncia.Desemprego:  Print("numero de desempregados."); break;
        }
        Print();
        Print(" A falta de eficacia na sua administra-");
        Print("cao e tal que foi solicitada a sua re-");
        Print("nuncia...");
        Print();
        Thread.Sleep(1500);
        Print(" O vice-presidente passa a ocupar o seu");
        Print("cargo.");
        Print();
        Print(new string(' ', 15) + "TECLE ALGO.");
        Tecla();

        // 2260 RELATORIO DE RENUNCIA
        Cls();
        Print("RELATORIO DE RENUNCIA:");
        Print();
        Print(AS + " foi presidente por " + Num(Eco.AnosNoPoder, "0.##") + " anos.");
        Print();
        Print(" Durante o seu mandato a populacao");
        Print("cresceu " + Num(Eco.P - 3 * Economia.ML) + " pessoas.");
        Print();
        // 2300 INT(UX1DOD/P/10): para o MSX-BASIC "UX1DOD" é a variável UX, que nunca
        // recebe valor e vale 0. O original sempre mostra 0 %.
        Print("A taxa de desemprego passou a ser " + Num(0) + "%.");
        Print();
        Print(" A taxa de inflacao era de " + Dec(Eco.IP) + "%.");
        Print();
        Print("O balanco passou a ser $M " + Dec(Eco.BD) + ".");
        Print();
    }

    // No MSX o programa parava aqui (STOP)
    static bool JogarDeNovo()
    {
        Print("Jogar de novo (S/N) ?");
        return Tecla("SN") == 'S';
    }

    // ------------------------------------------------------------------
    // Terminal estilo MSX
    // ------------------------------------------------------------------

    static void Print(string texto = "") => Console.WriteLine(texto);

    // CLS: com a saída redirecionada não há tela para limpar
    static void Cls()
    {
        if (!Console.IsOutputRedirected)
            Console.Clear();
    }

    // SCREEN 0 do MSX: texto branco no fundo azul
    static void CoresMsx()
    {
        Console.BackgroundColor = ConsoleColor.Blue;
        Console.ForegroundColor = ConsoleColor.White;
        Cls();
    }

    static void RestaurarTerminal()
    {
        Console.ResetColor();
        Cls();
    }

    // INPUT "texto"; X  ->  texto? _
    static string Input(string prompt)
    {
        Console.Write(prompt + "? ");
        string? linha = Console.ReadLine();
        if (linha == null) // fim da entrada (Ctrl+Z ou entrada redirecionada acabou)
        {
            RestaurarTerminal();
            Environment.Exit(0);
        }
        return linha;
    }

    // INPUT numérico: como no MSX-BASIC, resposta inválida dá "?Redo from start"
    static double InputNumero(string prompt, double minimo = double.NegativeInfinity)
    {
        while (true)
        {
            string s = Input(prompt).Trim().Replace(',', '.');
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= minimo)
                return v;
            Print("?Redo from start");
        }
    }

    // INKEY$: espera uma tecla (entre as aceitas, se houver) sem precisar de ENTER
    static char Tecla(string aceitas = "")
    {
        while (true)
        {
            char c = char.ToUpperInvariant(LerTecla());
            if (aceitas.Length == 0 || aceitas.Contains(c))
                return c;
        }
    }

    static char LerTecla()
    {
        if (!Console.IsInputRedirected)
            return Console.ReadKey(intercept: true).KeyChar;

        // Entrada redirecionada (testes): uma tecla por linha
        while (true)
        {
            string? linha = Console.ReadLine();
            if (linha == null)
            {
                RestaurarTerminal();
                Environment.Exit(0);
            }
            if (linha.Trim().Length > 0)
                return linha.Trim()[0];
        }
    }

    // ------------------------------------------------------------------
    // Formatação (ponto decimal, como no MSX)
    // ------------------------------------------------------------------

    static string Num(double v, string formato = "0") => v.ToString(formato, CultureInfo.InvariantCulture);

    // INT(x)
    static string Int(double v) => Num(Math.Floor(v));

    // INT(x*10)/10
    static string Dec(double v) => Num(Math.Floor(v * 10) / 10, "0.#");
}
