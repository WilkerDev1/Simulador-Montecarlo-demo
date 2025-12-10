using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonteCarloSim
{
    // Clase para empaquetar todos los datos que vienen del Formulario
    public class SimulationParameters
    {
        public double CapitalInicial { get; set; }
        public int DiasTotales { get; set; }
        public double VolatilidadDiaria { get; set; }
        public double DerivaDiaria { get; set; }
        public int NumeroSimulaciones { get; set; }
        public double TasaLibreDiaria { get; set; }
        public double TasaInflacionDiaria { get; set; }
        public double InflacionInputTotal { get; set; } // Para mostrar en texto
        public int Hilos { get; set; }
    }

    // Clase para empaquetar los resultados que devuelve el Motor
    public class SimulationResults
    {
        public double[][] Trayectorias { get; set; } // Datos crudos
        public long TiempoEjecucionMs { get; set; }
        public int HilosUsados { get; set; }
        public double[] PreciosFinales { get; set; } // Solo el último día (optimización)
    }
}