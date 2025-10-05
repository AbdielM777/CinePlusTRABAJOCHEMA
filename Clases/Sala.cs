using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinePlus.Clases
{
        public class Sala
        {
            public int NumeroSala { get; set; }
            public int Capacidad { get; set; }
            public List<Funcion> Funciones { get; set; } = new List<Funcion>();

            public Sala(int numero, int capacidad)
            {
                NumeroSala = numero;
                Capacidad = capacidad;
            }

            public void AgregarFuncion(Funcion f)
            {
                Funciones.Add(f);
            }
        }
    }
