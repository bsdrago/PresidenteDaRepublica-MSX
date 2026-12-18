using System;

public enum MotivoRenuncia
{
    Nenhum,
    Deficit,     // FLAG = 1
    NivelDeVida, // FLAG = 2
    Inflacao,    // FLAG = 3
    Desemprego   // FLAG = 4
}

// Simulação econômica do "Presidente da República" (MSX), sem nada de Unity.
// Os nomes das variáveis seguem a listagem BASIC em Assets/MsxOriginal/presidente.bas.
// No BASIC tudo é ponto flutuante, por isso double; INT() do BASIC é Math.Floor.
public class Economia
{
    public const double ML = 1_000_000; // 2380

    public double P;    // POPULACAO
    public double U;    // DESEMPREGADOS
    public double IV;   // INVESTIMENTOS PUBLICOS (INVERSAO)
    public double GE;   // GASTO DO GOVERNO
    public double GU;   // CUSTO DO DESEMPREGO
    public double GI;   // $ POR IMPOSTOS
    public double WN;   // NOVOS SALARIOS
    public double WO;   // ANTIGOS SALARIOS
    public double IP;   // % DE INFLACAO
    public double GDP;  // PROD. NAC. BRUTO
    public double AGDP; // BASE DO PROD. NAC. BRUTO
    public double RGDP; // PNB REAL
    public double CN;   // CONSTANTE ECONOMICA
    public double BD;   // CAIXA (DEFICIT)
    public int    Z;    // TRIMESTRE (1..4)
    public int    Y;    // ANOS NA PRESIDENCIA

    public MotivoRenuncia Motivo { get; private set; }
    public bool           Acabou => Motivo != MotivoRenuncia.Nenhum;

    public Economia() => Inicializar();

    // 2350 INICIALIZACAO
    public void Inicializar()
    {
        P      = 3 * ML;
        U      = P / 10;
        IV     = 236;
        GE     = 118;
        GU     = 0;
        GI     = 0;
        WN     = 100;
        WO     = 100;
        IP     = 5;
        GDP    = 440;
        AGDP   = 440;
        RGDP   = 440;
        CN     = 354;
        BD     = 0;
        Z      = 1;
        Y      = 0;
        Motivo = MotivoRenuncia.Nenhum;
    }

    // 1290 / 2270
    public double AnosNoPoder => Y + Z / 4.0;

    // 1410 / 1890
    public double MudancaNivelDeVida => Math.Floor((2 * (RGDP / AGDP * 100) - 100) / 3);

    // 1340 / 2030
    public double TaxaDesemprego => Math.Floor(U * 100 / P);

    // 1110
    public void CrescerPopulacao() => P = Math.Floor(P + P * 273 / ML);

    // 1470-1480
    public void DefinirSalarios(double wn) => WN = wn + 1E-03;

    // 1600
    public void ReceberImigrantes(double m) => P += m;

    // 1650 CALCULOS, seguido das verificações de fim (1150-1220)
    public void Calcular()
    {
        CN   = CN + CN * IP / 100;
        U    = P * (GE + IV) / (CN * 10) + P * (IP / 1000);
        GU   = U * WN / ML;
        GI   = (P - U) * WN * .4 / ML;
        BD   = BD + GI - GU - GE;
        AGDP = AGDP * (1 + IP / 100);
        GDP  = GE + IV + (P - U) * WN / ML;
        RGDP = GDP * 440 / AGDP;
        IP   = ((GE + IV) / CN * .1 + WN / WO / 100) * 100;
        IV   = CN * 67 / (IP * IP);
        WO   = WN;
        Z++;
        if (Z > 4)
        {
            Z = 1;
            Y++;
        }

        VerificarFim();
    }

    // Mesma ordem do loop principal: o primeiro motivo encontrado encerra
    private void VerificarFim()
    {
        if (Y >= .75 && MudancaNivelDeVida <= -15) Motivo = MotivoRenuncia.NivelDeVida; // 1860
        else if (IP >= 15)                         Motivo = MotivoRenuncia.Inflacao;    // 1940
        else if (TaxaDesemprego >= 15)             Motivo = MotivoRenuncia.Desemprego;  // 2010
        else if (BD <= -1000)                      Motivo = MotivoRenuncia.Deficit;     // 1790
    }
}
