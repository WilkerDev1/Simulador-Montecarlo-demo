using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MonteCarloSim
{
    public class ReportService
    {
        // He renombrado 'gReal' a 'gananciaReal' en los argumentos para evitar confusiones
        public void GenerarReporte(RichTextBox rtb, SimulationResults res, SimulationParameters param, long tiempoSecuencialMs)
        {
            rtb.Clear();

            // --- CÁLCULOS FINANCIEROS INTERNOS (Para reporte) ---
            double promedioFinal = res.PreciosFinales.Average();
            double gananciaNominal = promedioFinal - param.CapitalInicial;

            // Inflación
            double inflacionAcumulada = Math.Pow(1 + param.TasaInflacionDiaria, param.DiasTotales) - 1;
            double valorRealFinal = promedioFinal / (1 + inflacionAcumulada);
            double gananciaReal = valorRealFinal - param.CapitalInicial; // Esta es la variable correcta

            // VaR 95%
            int indice5Percentil = (int)(param.NumeroSimulaciones * 0.05);
            double valorEnRiesgo95 = res.PreciosFinales[indice5Percentil];
            double VaR = param.CapitalInicial - valorEnRiesgo95;
            if (VaR < 0) VaR = 0;

            // Tasa Segura
            double valorSeguroFinal = param.CapitalInicial * Math.Pow(1 + param.TasaLibreDiaria, param.DiasTotales);

            // --- HELPER PARA ESCRIBIR CON COLOR ---
            void Print(string text, Color c, bool bold = false)
            {
                rtb.SelectionColor = c;
                rtb.SelectionFont = new Font("Consolas", 9, bold ? FontStyle.Bold : FontStyle.Regular);
                rtb.AppendText(text);
            }
            void PrintLn(string text, Color c, bool bold = false) => Print(text + "\n", c, bold);

            // --- SECCIÓN 1: RENDIMIENTO (RESTORED) ---
            PrintLn("=== BENCHMARK DE PARALELISMO ===", Color.Black, true);
            Print("Tiempo Secuencial (1 CPU): ", Color.Black); PrintLn($"{tiempoSecuencialMs} ms", Color.DarkRed);
            Print("Tiempo Paralelo (" + res.HilosUsados + " CPUs): ", Color.Black); PrintLn($"{res.TiempoEjecucionMs} ms", Color.Blue, true);

            // Speedup
            double tParalelo = res.TiempoEjecucionMs > 0 ? res.TiempoEjecucionMs : 1; // Evitar división por 0
            double speedup = (double)tiempoSecuencialMs / tParalelo;
            double eficiencia = speedup / res.HilosUsados;

            Print("Speedup (Aceleración): ", Color.Black); PrintLn($"{speedup:F2}x", Color.DarkGreen, true);
            Print("Eficiencia: ", Color.Black); PrintLn($"{eficiencia:P1}", Color.Gray);

            // *** VELOCIDAD (RECUPERADA) ***
            double segundos = tParalelo / 1000.0;
            double simPorSegundo = param.NumeroSimulaciones / segundos;
            Print("Potencia de Cálculo: ", Color.Black); PrintLn($"{simPorSegundo:N0} sim/seg", Color.Purple, true);

            PrintLn("----------------------------", Color.Black);

            // --- SECCIÓN 2: FINANCIERA ---
            PrintLn("RESULTADOS FINANCIEROS:", Color.Black, true);
            Print("Capital Final (Nom): ", Color.Black); PrintLn($"${promedioFinal:N2}", Color.Blue, true);
            Print("Ganancia Nominal: ", Color.Black); PrintLn($"${gananciaNominal:N2}", gananciaNominal >= 0 ? Color.Green : Color.Red);

            double perdidaPoderCompra = gananciaNominal - gananciaReal;
            Print("Efecto Inflación: ", Color.Black);
            PrintLn($"Tu dinero vale -${perdidaPoderCompra:N2} menos hoy.", Color.DarkOrange);

            // CORRECCIÓN DEL ERROR DE VARIABLE AQUI:
            Print("GANANCIA REAL: ", Color.Black, true);
            PrintLn($"${gananciaReal:N2}", gananciaReal >= 0 ? Color.Green : Color.Red, true);

            PrintLn("----------------------------", Color.Black);

            // --- SECCIÓN 3: RIESGO ---
            PrintLn("ANÁLISIS DE DECISIÓN:", Color.Black, true);

            double diferencia = promedioFinal - valorSeguroFinal;
            double porcentajeVaR = (VaR / param.CapitalInicial) * 100;

            Print("vs. Banco (Seguro): ", Color.Black);
            if (diferencia > 0)
            {
                PrintLn($"Ganas +${diferencia:N2} extra", Color.Green, true);
                Print("Conclusión: ", Color.Black);
                if (porcentajeVaR > 40) PrintLn("⚠️ MUY ESPECULATIVO", Color.Red, true);
                else if (porcentajeVaR > 20) PrintLn("⚠️ ALTO RIESGO / ALTO RETORNO", Color.DarkOrange, true);
                else PrintLn("✅ EXCELENTE INVERSIÓN", Color.DarkGreen, true);
            }
            else
            {
                PrintLn($"Pierdes -${Math.Abs(diferencia):N2}", Color.Red, true);
                Print("Conclusión: ", Color.Black);
                PrintLn("❌ NO VALE LA PENA (Mejor Banco)", Color.Red, true);
            }

            PrintLn("", Color.Black);
            Print("Riesgo Extremo (VaR 95%): ", Color.DarkRed, true);
            PrintLn($"${VaR:N2} ({porcentajeVaR:F1}%)", Color.Red);
        }
    }
}