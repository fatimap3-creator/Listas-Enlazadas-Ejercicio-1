using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaEnlazadaEstudiantes.Clases
{
    public class ListaEnlazada
    {
        public Nodo primero;

        public ListaEnlazada()
        {
            primero = null;
        }

        public void InsertarInicio(string nombre, int edad, string carrera)
        {
            Nodo nuevo = new Nodo(nombre, edad, carrera);

            nuevo.Siguiente = primero;

            primero = nuevo;
        }

        //
        public void InsertarFinal(string nombre, int edad, string carrera)
        {
            Nodo nuevo = new Nodo(nombre, edad, carrera);

            if (primero ==null)
            {
                primero = nuevo;
                return;
            }
            Nodo actual = primero; 
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }

            actual.Siguiente = nuevo;
        }

        public void InsertarEnPosicion(string nombre, int edad, string carrera, int posicion)
        {
            Nodo nuevo = new Nodo(nombre, edad, carrera);

            if (posicion == 1)
            {
                nuevo.Siguiente = primero;
                primero = nuevo;
                return;
            }

            Nodo actual = primero;
            int contador = 1;

            while (actual != null && contador < posicion - 1)
            {
                actual = actual.Siguiente;
                contador++;
            }

            if (actual != null)
            {
                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
            }
        }

        public void Eliminar(string nombre)
        {
            if (primero == null)
                return;
            if (primero.Nombre == nombre)
            {
                primero = primero.Siguiente;
                return;
            }

            Nodo actual = primero;

            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Nombre == nombre)
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    return;
                }

                actual = actual.Siguiente;
            }
        }

        public Nodo Buscar(string nombre)
        {
            Nodo actual = primero;

            while (actual != null)
            {
                if (actual.Nombre == nombre)
                {
                    return actual;
                }

                actual = actual.Siguiente;
            }
            return null;
        }
    }
}
