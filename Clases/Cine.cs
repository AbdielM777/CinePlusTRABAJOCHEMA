using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinePlus.Clases
{
        public class Cine
        {
            public List<Sala> Salas { get; set; } = new List<Sala>();

            public Cine()
            {
                var sala1 = new Sala(1, 10);
                sala1.AgregarFuncion(new Funcion("Avengers", "4:00 PM", sala1.Capacidad, 75));
                sala1.AgregarFuncion(new Funcion("Titanic", "6:30 PM", sala1.Capacidad, 80));

                var sala2 = new Sala(2, 8);
                sala2.AgregarFuncion(new Funcion("Spider-Man", "5:00 PM", sala2.Capacidad, 70));

                Salas.Add(sala1);
                Salas.Add(sala2);
            }

            public List<string> ObtenerFunciones()
            {
                return Salas.SelectMany(s => s.Funciones.Select(f =>
                    $"Sala {s.NumeroSala} - {f.Pelicula} ({f.Horario})"
                )).ToList();
            }

            public Funcion BuscarFuncion(string descripcion)
            {
                return (from sala in Salas
                        from f in sala.Funciones
                        let texto = $"Sala {sala.NumeroSala} - {f.Pelicula} ({f.Horario})"
                        where texto == descripcion
                        select f).FirstOrDefault();
            }

            public bool ComprarBoleto(Funcion funcion, int asiento)
            {
                return funcion.ComprarBoleto(asiento);
            }

            public (int ocupados, int libres) ObtenerEstado(Funcion funcion)
            {
                return (funcion.AsientosOcupados(), funcion.AsientosLibres());
            }

            public List<Boleto> ObtenerBoletos(Funcion funcion)
            {
                return funcion.ObtenerBoletos();
            }
        }
    }
