using ListaEnlazadaEstudiantes.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListaEnlazadaEstudiantes
{
    public partial class Form1 : Form
    {
        //Se crea un objeto de la clase ListaEnlazada
        ListaEnlazada lista = new ListaEnlazada();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        //Metodo que recorre la lista Enlazada y muestra los estudiantes
        void MostrarLista()
        {
            //Limpia el ListBox antes de mostrar los datos 
            lstEstudiantes.Items.Clear();
            Nodo actual = lista.primero;

            while (actual != null)
            {
                lstEstudiantes.Items.Add(actual.Nombre + " - " + actual.Edad + " - " + actual.Carrera)
;                actual = actual.Siguiente;
            }
        }
        //Boton para insertar un estudiante al inicio de la lista
        private void btnInsertarInicio_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            int edad = int.Parse(txtEdad.Text);
            string carrera = txtCarrera.Text;

            lista.InsertarInicio(nombre, edad, carrera);

            //Actualiza la lista mostrada en pantalla
            MostrarLista();
        }

        //Boton para insertar un estudiante al final de la lista
        private void btnInsertarFinal_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            int edad = int.Parse(txtEdad.Text);
            string carrera = txtCarrera.Text;

            //Inserta el estudiante al final de la lisra enlazada
            lista.InsertarFinal(nombre, edad, carrera);

            MostrarLista();
        }

        //Boton para insertar un estudiante en una posicion especifica
        private void btnInsertarPosicion_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            int edad = int.Parse(txtEdad.Text);
            string carrera = txtCarrera.Text;
            int posicion = int.Parse(txtPosicion.Text);

            lista.InsertarEnPosicion(nombre, edad, carrera, posicion);

            MostrarLista();
        }

        //Boton para eliminar un estudiante de la lista
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //obtiene el nombre del estudiante a eliminar
            string nombre = txtNombre.Text;

            lista.Eliminar(nombre);

            MostrarLista();
        }

        //Boton para buscar un estudiante eb la lista
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;

            Nodo encontrado = lista.Buscar(nombre);

            if (encontrado != null)
            {
                MessageBox.Show("Encontrado: " + encontrado.Nombre +
                                " - " + encontrado.Edad +
                                " - " + encontrado.Carrera);
            }
            else
            {
                //Si no existe en la lista
                MessageBox.Show("Estudiante no encontrado");
            }
        }
    }
}
