using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_Inscripcione
{
    internal class Alumno
    {

            private int carnet;
            private string nombres;
            private string apellidos;
            private string direccion;


            public int Carnet { get => carnet; set => carnet = value; }
            public string Nombres { get => nombres; set => nombres = value; }
            public string Apellidos { get => apellidos; set => apellidos = value; }
            public string Direccion { get => direccion; set => direccion = value; }
        
    }
}
