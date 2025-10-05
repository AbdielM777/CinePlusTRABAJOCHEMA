using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinePlus.Clases
{
    public class Boleto
        {
            public int NumeroAsiento { get; set; }
            public double Precio { get; set; }
            public string Estado { get; set; } 

            public Boleto(int asiento, double precio)
            {
                NumeroAsiento = asiento;
                Precio = precio;
                Estado = "Libre";
            }

            public bool Vender()
            {
                if (Estado == "Vendido")
                    return false;

                Estado = "Vendido";
                return true;
            }
        }
    }
