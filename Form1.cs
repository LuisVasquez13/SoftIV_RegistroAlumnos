using Microsoft.VisualBasic;
using System;
using System.Windows.Forms;

namespace SoftIV_RegistroAlumnos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true; // Atajos de teclado
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string codigo = Interaction.InputBox("Ingrese el código de administrador", "Acceso", "");

            if (codigo != "admin123")
            {
                MessageBox.Show("Código incorrecto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
        }

        // VALIDACIONES DE TEXTO

        private void txtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo números
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo letras y espacio
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            GenerarUsuario();
        }

        private void txtCedula_TextChanged(object sender, EventArgs e)
        {
            GenerarUsuario();
        }

        // GENERAR USUARIO AUTOMÁTICAMENTE

        private void GenerarUsuario()
        {
            if (txtNombre.Text.Length > 0 && txtCedula.Text.Length > 0)
            {
                string primeraLetra = txtNombre.Text.Substring(0, 1).ToLower();
                txtUsuario.Text = primeraLetra + txtCedula.Text;
            }
            else
            {
                txtUsuario.Text = "";
            }
        }

        // BOTÓN GUARDAR

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            listAlumnos.Items.Add($"{txtNombre.Text} - {txtUsuario.Text}");

            MessageBox.Show("Alumno registrado correctamente", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Limpiar();
        }

        private bool ValidarCampos()
        {
            // Datos obligatorios
            if (txtNombre.Text == "" ||
                txtCedula.Text == "" ||
                txtUsuario.Text == "" ||
                txtPass.Text == "" ||
                txtConfirm.Text == "")
            {
                MessageBox.Show("Complete todos los campos.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Selección de jornada
            if (!rbMatutina.Checked && !rbVespertina.Checked)
            {
                MessageBox.Show("Debe seleccionar la jornada.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Selección de carrera
            if (cmbCarrera.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione la carrera.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Selección de semestre
            if (cmbSemestre.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el semestre.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Aceptar términos
            if (!chkTerminos.Checked)
            {
                MessageBox.Show("Debe aceptar los términos.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Confirmación de contraseña
            if (txtPass.Text != txtConfirm.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        // Validar que el nombre no esté vacío al perder el foco
        private void txtNombre_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                e.Cancel = true;
                MessageBox.Show("El nombre es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        // LIMPIAR

        // Botón para limpiar todos los campos
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        // Metodo para limpiar todos los campos
        private void Limpiar()
        {
            txtNombre.Clear();
            txtCedula.Clear();
            txtUsuario.Clear();
            txtPass.Clear();
            txtConfirm.Clear();

            chkTerminos.Checked = false;
            chkNotificaciones.Checked = false;

            rbMatutina.Checked = false;
            rbVespertina.Checked = false;

            cmbCarrera.SelectedIndex = -1;
            cmbSemestre.SelectedIndex = -1;
        }

        // ATAJOS DE TECLADO

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl + S para guardar
            if (e.Control && e.KeyCode == Keys.S)
                btnGuardar.PerformClick();

            // ESC para limpiar
            if (e.KeyCode == Keys.Escape)
                Limpiar();
        }

        // MENÚS

        // Aquí confirma si desea salir de la aplicación
        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir?", "Confirmación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // Aqui muestra la información del autor y la versión
        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Autor: Luis Vasquez\nVersión: 1.0",
                "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
