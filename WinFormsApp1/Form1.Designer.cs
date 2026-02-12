using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    partial class Form1
    {
        private IContainer components = null;


        private Label lblTitulo;
        private Label lblNombre;
        private Label lblMatricula;
        private Label lblCalificacion;
        private TextBox txtNombre;
        private TextBox txtMatricula;
        private TextBox txtCalificacion;
        private Button btnGuardar;
        private Button btnLimpiar;
        private Label lblNombreResultado;
        private Label lblMatriculaResultado;
        private Label lblCalificacionResultado;
        private Label lblEstado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Inicializa componentes (mantén igual para que el diseñador funcione)
        private void InitializeComponent()
        {
            components = new Container();

            lblTitulo = new Label();
            lblNombre = new Label();
            lblMatricula = new Label();
            lblCalificacion = new Label();

            txtNombre = new TextBox();
            txtMatricula = new TextBox();
            txtCalificacion = new TextBox();

            btnGuardar = new Button();
            btnLimpiar = new Button();

            lblNombreResultado = new Label();
            lblMatriculaResultado = new Label();
            lblCalificacionResultado = new Label();
            lblEstado = new Label();

            SuspendLayout();
            ClientSize = new Size(420, 520);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de Estudiantes";

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Text = "Registro de Estudiantes";

            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 60);
            lblNombre.Text = "Nombre:";

            txtNombre.Location = new Point(20, 82);
            txtNombre.Size = new Size(360, 27);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;

            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(20, 120);
            lblMatricula.Text = "Matrícula:";

            txtMatricula.Location = new Point(20, 142);
            txtMatricula.Size = new Size(360, 27);
            txtMatricula.TabIndex = 1;

            lblCalificacion.AutoSize = true;
            lblCalificacion.Location = new Point(20, 180);
            lblCalificacion.Text = "Calificación (0-100):";

            txtCalificacion.Location = new Point(20, 202);
            txtCalificacion.Size = new Size(120, 27);
            txtCalificacion.TabIndex = 2;

            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(20, 245);
            btnGuardar.Size = new Size(120, 36);
            btnGuardar.TabIndex = 3;
            btnGuardar.Click += btnGuardar_Click;

            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(160, 245);
            btnLimpiar.Size = new Size(120, 36);
            btnLimpiar.TabIndex = 4;
            btnLimpiar.Click += btnLimpiar_Click;

            lblNombreResultado.AutoSize = true;
            lblNombreResultado.Location = new Point(20, 300);
            lblNombreResultado.Font = new Font("Segoe UI", 9F);
            lblNombreResultado.Text = "Nombre: ";

            lblMatriculaResultado.AutoSize = true;
            lblMatriculaResultado.Location = new Point(20, 330);
            lblMatriculaResultado.Font = new Font("Segoe UI", 9F);
            lblMatriculaResultado.Text = "Matrícula: ";

            lblCalificacionResultado.AutoSize = true;
            lblCalificacionResultado.Location = new Point(20, 360);
            lblCalificacionResultado.Font = new Font("Segoe UI", 9F);
            lblCalificacionResultado.Text = "Calificación: ";

            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(20, 400);
            lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEstado.Text = "Estado: ";

            Controls.Add(lblTitulo);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblMatricula);
            Controls.Add(txtMatricula);
            Controls.Add(lblCalificacion);
            Controls.Add(txtCalificacion);
            Controls.Add(btnGuardar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblNombreResultado);
            Controls.Add(lblMatriculaResultado);
            Controls.Add(lblCalificacionResultado);
            Controls.Add(lblEstado);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
