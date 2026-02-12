using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // Objeto de la clase Estudiante
        private Estudiante estudiante;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener datos del formulario
                string nombre = txtNombre.Text;
                string matricula = txtMatricula.Text;
                double calificacion = Convert.ToDouble(txtCalificacion.Text);

                // Validaciones
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MessageBox.Show("Ingrese un nombre");
                    return;
                }

                if (string.IsNullOrWhiteSpace(matricula))
                {
                    MessageBox.Show("Ingrese una matricula");
                    return;
                }

                if (calificacion < 0 || calificacion > 100)
                {
                    MessageBox.Show("La calificacion debe estar entre 0 y 100");
                    return;
                }

                // Crear objeto estudiante
                estudiante = new Estudiante(nombre, matricula, calificacion);

                // Crear calculadora
                CalculadoraCalificacion calculadora = new CalculadoraCalificacion();

                // Obtener estado
                string estado = calculadora.ObtenerEstado(estudiante);

                // Mostrar resultados
                lblNombreResultado.Text = "Nombre: " + estudiante.GetNombre();
                lblMatriculaResultado.Text = "Matricula: " + estudiante.GetMatricula();
                lblCalificacionResultado.Text = "Calificacion: " + estudiante.GetCalificacion().ToString("F2");
                lblEstado.Text = "Estado: " + estado;

                // Cambiar color según estado
                if (estado == "APROBADO")
                {
                    lblEstado.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblEstado.ForeColor = System.Drawing.Color.Red;
                }

                MessageBox.Show("Estudiante guardado correctamente");
            }
            catch (FormatException)
            {
                MessageBox.Show("La calificacion debe ser un numero");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtMatricula.Clear();
            txtCalificacion.Clear();
            lblNombreResultado.Text = "Nombre: ";
            lblMatriculaResultado.Text = "Matricula: ";
            lblCalificacionResultado.Text = "Calificacion: ";
            lblEstado.Text = "Estado: ";
            lblEstado.ForeColor = System.Drawing.Color.Black;
            txtNombre.Focus();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }

    // Clase que representa un estudiante
    public class Estudiante
    {
        // Atributos privados (encapsulamiento)
        private string nombre;
        private string matricula;
        private double calificacion;

        // Constructor
        public Estudiante(string nombre, string matricula, double calificacion)
        {
            this.nombre = nombre;
            this.matricula = matricula;
            this.calificacion = calificacion;
        }

        // Métodos getter
        public string GetNombre()
        {
            return nombre;
        }

        public string GetMatricula()
        {
            return matricula;
        }

        public double GetCalificacion()
        {
            return calificacion;
        }

        // Métodos setter
        public void SetNombre(string nuevoNombre)
        {
            nombre = nuevoNombre;
        }

        public void SetCalificacion(double nuevaCalificacion)
        {
            if (nuevaCalificacion >= 0 && nuevaCalificacion <= 100)
            {
                calificacion = nuevaCalificacion;
            }
        }
    }

    // Clase que calcula y determina el estado del estudiante
    public class CalculadoraCalificacion
    {
        private double calificacionMinima = 70;

        // Método para verificar si aprobó
        public bool Aprobo(Estudiante estudiante)
        {
            return estudiante.GetCalificacion() >= calificacionMinima;
        }

        // Método para obtener el estado
        public string ObtenerEstado(Estudiante estudiante)
        {
            if (Aprobo(estudiante))
            {
                return "APROBADO";
            }
            else
            {
                return "REPROBADO";
            }
        }

        // Método para obtener letra de calificación
        public string ObtenerLetra(Estudiante estudiante)
        {
            double calif = estudiante.GetCalificacion();

            if (calif >= 90)
            {
                return "A";
            }
            else if (calif >= 80)
            {
                return "B";
            }
            else if (calif >= 70)
            {
                return "C";
            }
            else if (calif >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }

        // Método para cambiar la calificación mínima
        public void SetCalificacionMinima(double nuevaMinima)
        {
            if (nuevaMinima >= 0 && nuevaMinima <= 100)
            {
                calificacionMinima = nuevaMinima;
            }
        }
    }
}
