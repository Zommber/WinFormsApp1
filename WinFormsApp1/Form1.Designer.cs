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
            txtMatricula.Location = new Point(160, 165);
            txtMatricula.Margin = new Padding(4, 5, 4, 5);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(305, 27);
            txtMatricula.TabIndex = 5;
            // 
            // txtCalificacion
            // 
            txtCalificacion.Location = new Point(160, 226);
            txtCalificacion.Margin = new Padding(4, 5, 4, 5);
            txtCalificacion.Name = "txtCalificacion";
            txtCalificacion.Size = new Size(305, 27);
            txtCalificacion.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.LightBlue;
            btnGuardar.Font = new Font("Microsoft Sans Serif", 10F);
            btnGuardar.Location = new Point(160, 292);
            btnGuardar.Margin = new Padding(4, 5, 4, 5);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(133, 46);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.LightYellow;
            btnLimpiar.Font = new Font("Microsoft Sans Serif", 10F);
            btnLimpiar.Location = new Point(333, 292);
            btnLimpiar.Margin = new Padding(4, 5, 4, 5);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(133, 46);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblNombreResultado
            // 
            lblNombreResultado.AutoSize = true;
            lblNombreResultado.Font = new Font("Microsoft Sans Serif", 10F);
            lblNombreResultado.Location = new Point(40, 385);
            lblNombreResultado.Margin = new Padding(4, 0, 4, 0);
            lblNombreResultado.Name = "lblNombreResultado";
            lblNombreResultado.Size = new Size(78, 20);
            lblNombreResultado.TabIndex = 9;
            lblNombreResultado.Text = "Nombre: ";
            // 
            // lblMatriculaResultado
            // 
            lblMatriculaResultado.AutoSize = true;
            lblMatriculaResultado.Font = new Font("Microsoft Sans Serif", 10F);
            lblMatriculaResultado.Location = new Point(40, 431);
            lblMatriculaResultado.Margin = new Padding(4, 0, 4, 0);
            lblMatriculaResultado.Name = "lblMatriculaResultado";
            lblMatriculaResultado.Size = new Size(88, 20);
            lblMatriculaResultado.TabIndex = 10;
            lblMatriculaResultado.Text = "Matricula: ";
            // 
            // lblCalificacionResultado
            // 
            lblCalificacionResultado.AutoSize = true;
            lblCalificacionResultado.Font = new Font("Microsoft Sans Serif", 10F);
            lblCalificacionResultado.Location = new Point(40, 477);
            lblCalificacionResultado.Margin = new Padding(4, 0, 4, 0);
            lblCalificacionResultado.Name = "lblCalificacionResultado";
            lblCalificacionResultado.Size = new Size(106, 20);
            lblCalificacionResultado.TabIndex = 11;
            lblCalificacionResultado.Text = "Calificacion: ";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblEstado.Location = new Point(40, 523);
            lblEstado.Margin = new Padding(4, 0, 4, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(92, 25);
            lblEstado.TabIndex = 12;
            lblEstado.Text = "Estado: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(533, 615);
            Controls.Add(lblEstado);
            Controls.Add(lblCalificacionResultado);
            Controls.Add(lblMatriculaResultado);
            Controls.Add(lblNombreResultado);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(txtCalificacion);
            Controls.Add(txtMatricula);
            Controls.Add(txtNombre);
            Controls.Add(lblCalificacion);
            Controls.Add(lblMatricula);
            Controls.Add(lblNombre);
            Controls.Add(lblTitulo);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Registro de Estudiantes";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
