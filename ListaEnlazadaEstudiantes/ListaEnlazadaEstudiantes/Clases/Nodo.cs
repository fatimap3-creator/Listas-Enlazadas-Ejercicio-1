using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaEnlazadaEstudiantes.Clases
{
    public class Nodo
    {
        //Este nodo guardara, el nombre, edad, carrera
        public string Nombre;
        public int Edad;
        public string Carrera;

        public Nodo Siguiente;

        public Nodo(string nombre, int edad, string carrera)
        {
            Nombre = nombre;
            Edad = edad;
            Carrera = carrera;
            Siguiente = null;
        }
    }
}
