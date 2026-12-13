using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FlightLib;
using FlightLib.Base_de_Datos;

namespace GUI_VOLAR.Clases
{
    public class Simulacion
    {
        readonly Timer reloj;
        readonly FlightPlanHistory planHistory = new FlightPlanHistory();
        FlightPlanList planList;                         // la lista que le pasa el dashboard

        public List<FlightPlan> Vuelos { get; } = new List<FlightPlan>();
        public double TCiclo { get; set; }

        // El dashboard se suscribe para refrescar el radar y el grid
        public event EventHandler CicloAvanzado;

        public Simulacion()
        {
            reloj = new Timer { Interval = 33 };
            reloj.Tick += Reloj_Tick;
        }

        // Antes GuardarPosiciones: carga los vuelos y deja la simulación en el estado inicial
        public void Cargar(FlightPlanList lista)
        {
            Parar();
            planList = lista;
            Vuelos.Clear();                              // evita duplicados al cargar dos veces

            for (int i = 0; i < planList.GetNPlanes(); i++)
            {
                FlightPlan p = planList.GetFlightPlan(i);
                p.Restart();
                Vuelos.Add(p);
            }

            planHistory.Iniciar(planList);               // el estado inicial es el primero de la pila
            Avisar();
        }

        public void Iniciar() { reloj.Start(); }
        public void Parar() { reloj.Stop(); }

        public void AvanzarCiclo()
        {
            bool pendiente = false;                      // local: se reinicia en cada ciclo
            foreach (FlightPlan p in Vuelos)
                if (!p.HasArrived()) { pendiente = true; break; }

            if (!pendiente) { Parar(); return; }         // todos han llegado: el reloj ya no hace falta

            foreach (FlightPlan p in Vuelos)
                p.Mover(TCiclo);

            planHistory.RegistrarPas(planList);          // se guarda el estado DESPUÉS de mover
            Avisar();
        }

        public void DeshacerPaso()
        {
            FlightPlanList anterior = planHistory.DesferPas();   // null si ya está en el estado inicial
            if (anterior == null) return;

            Parar();
            for (int i = 0; i < Vuelos.Count && i < anterior.GetNPlanes(); i++)
            {
                FlightPlan real = Vuelos[i];                      // el avión que ve el radar
                FlightPlan copia = anterior.GetFlightPlan(i);     // solo se usa para leer datos

                Position pos = copia.GetcurrentPosition();
                Position fin = real.GetfinalPosition();

                // HasArrived() compara referencias: si estaba en el destino, hay que reutilizar la misma Position
                bool enDestino = pos.GetX() == fin.GetX() && pos.GetY() == fin.GetY();
                real.SetcurrentPosition(enDestino ? fin : new Position(pos.GetX(), pos.GetY()));
                real.SetVelocidad(copia.GetVelocidad());
            }
            Avisar();
        }

        public void ReiniciarSimulacion()
        {
            Parar();
            foreach (FlightPlan p in Vuelos)
            {
                p.Restart();
                p.SetVelocidad(p.GetVelocidadInicial());
            }
            if (planList != null) planHistory.Iniciar(planList);   // la pila vuelve a empezar
            Avisar();
        }

        private void Reloj_Tick(object sender, EventArgs e)
        {
            AvanzarCiclo();
        }

        void Avisar()
        {
            CicloAvanzado?.Invoke(this, EventArgs.Empty);
        }
    }
}
