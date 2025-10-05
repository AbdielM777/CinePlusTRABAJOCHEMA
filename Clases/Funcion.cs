using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinePlus.Clases
{
        public class Funcion
        {
            public string Pelicula { get; set; }
            public string Horario { get; set; }
            public List<Boleto> Boletos { get; set; } = new List<Boleto>();

            public Funcion(string pelicula, string horario, int capacidad, double precioBase)
            {
                Pelicula = pelicula;
                Horario = horario;

                for (int i = 1; i <= capacidad; i++)
                    Boletos.Add(new Boleto(i, precioBase));
            }

            public bool ComprarBoleto(int asiento)
            {
                var boleto = Boletos.FirstOrDefault(b => b.NumeroAsiento == asiento);
                return boleto != null && boleto.Vender();
            }

            public int AsientosOcupados() => Boletos.Count(b => b.Estado == "Vendido");
            public int AsientosLibres() => Boletos.Count(b => b.Estado == "Libre");

            public List<Boleto> ObtenerBoletos() => Boletos;
        }
    }
