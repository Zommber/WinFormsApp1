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

        private void InitializeComponent()
        {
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
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(107, 31);
            lblTitulo.Margin = new Padding(4, 0, 4, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(375, 29);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "REGISTRO DE ESTUDIANTES";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(40, 108);
            lblNombre.Margin = new Padding(4, 0, 4, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(40, 169);
            lblMatricula.Margin = new Padding(4, 0, 4, 0);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(74, 20);
            lblMatricula.TabIndex = 2;
            lblMatricula.Text = "Matricula:";
            // 
            // lblCalificacion
            // 
            lblCalificacion.AutoSize = true;
            lblCalificacion.Location = new Point(40, 231);
            lblCalificacion.Margin = new Padding(4, 0, 4, 0);
            lblCalificacion.Name = "lblCalificacion";
            lblCalificacion.Size = new Size(89, 20);
            lblCalificacion.TabIndex = 3;
            lblCalificacion.Text = "Calificacion:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(160, 103);
            txtNombre.Margin = new Padding(4, 5, 4, 5);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(305, 27);
            txtNombre.TabIndex = 4;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // txtMatricula
            // 
