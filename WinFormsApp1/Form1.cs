using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // Objeto para almacenar los datos del estudiante
        private Estudiante estudiante;

        public Form1()
        {
            InitializeComponent();
        }

        // Evento del botón Guardar
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Leer datos del formulario
            string nombre = txtNombre.Text.Trim();
            string matricula = txtMatricula.Text.Trim();
            string textoNota = txtCalificacion.Text.Trim();

            // Validaciones simples
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingrese un nombre");
                return;
            }

            if (string.IsNullOrWhiteSpace(matricula))
            {
                MessageBox.Show("Ingrese una matrícula");
                return;
            }

            // Intentar convertir la nota sin lanzar excepción (más claro para principiantes)
            if (!double.TryParse(textoNota, out double calificacion))
            {
                MessageBox.Show("La calificación debe ser un número (usar punto o coma según tu configuración).");
                return;
            }

            if (calificacion < 0 || calificacion > 100)
            {
                MessageBox.Show("La calificación debe estar entre 0 y 100");
                return;
            }

            // Crear el estudiante usando propiedades sencillas
            estudiante = new Estudiante(nombre, matricula, calificacion);

            // Usar la calculadora para obtener el estado
            CalculadoraCalificacion calculadora = new CalculadoraCalificacion();
            string estado = calculadora.ObtenerEstado(estudiante);

            // Mostrar resultados en las etiquetas (usar propiedades del objeto)
            lblNombreResultado.Text = "Nombre: " + estudiante.Nombre;
            lblMatriculaResultado.Text = "Matricula: " + estudiante.Matricula;
            lblCalificacionResultado.Text = "Calificacion: " + estudiante.Calificacion.ToString("F2");
            lblEstado.Text = "Estado: " + estado;

            // Cambiar color según resultado
            lblEstado.ForeColor = estado == "APROBADO"
                ? System.Drawing.Color.Green
                : System.Drawing.Color.Red;

            MessageBox.Show("Estudiante guardado correctamente");
        }

        // Evento del botón Limpiar: dejar el formulario listo para otro registro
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

        // Mantengo el evento vacío si el diseñador lo creó; puedes borrarlo si no se usa.
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
        }
    }

    // Clase Estudiante simplificada: propiedades públicas (fáciles de usar en prácticas)
    public class Estudiante
    {
        // Propiedades automáticas (más cortas y claras para aprender)
        public string Nombre { get; set; }
        public string Matricula { get; set; }
        public double Calificacion { get; set; }

        public Estudiante(string nombre, string matricula, double calificacion)
        {
            Nombre = nombre;
            Matricula = matricula;
            Calificacion = calificacion;
        }
    }

    // Calculadora de calificaciones con lógica clara y comentarios
    public class CalculadoraCalificacion
    {
        // Calificación mínima para aprobar (propiedad pública para que el estudiante la entienda)
        public double CalificacionMinima { get; set; } = 70;

        // Devuelve true si el estudiante aprobó
        public bool Aprobo(Estudiante estudiante)
        {
            return estudiante.Calificacion >= CalificacionMinima;
        }

        // Devuelve el estado como texto
        public string ObtenerEstado(Estudiante estudiante)
        {
            return Aprobo(estudiante) ? "APROBADO" : "REPROBADO";
        }

        // Obtiene la letra de la calificación (A, B, C, D, F)
        public string ObtenerLetra(Estudiante estudiante)
        {
            double calif = estudiante.Calificacion;

            if (calif >= 90) return "A";
            if (calif >= 80) return "B";
            if (calif >= 70) return "C";
            if (calif >= 60) return "D";
            return "F";
        }
    }
}
