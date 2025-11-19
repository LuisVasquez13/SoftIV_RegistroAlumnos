// Form1.Designer.cs corregido y completo
// Cumple con todos los requerimientos de la tarea

namespace SoftIV_RegistroAlumnos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.archivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nuevoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.guardarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ayudaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.acercaDeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupDatos = new System.Windows.Forms.GroupBox();
            this.lblJornada = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblCedula = new System.Windows.Forms.Label();
            this.txtCedula = new System.Windows.Forms.TextBox();
            this.lblCarrera = new System.Windows.Forms.Label();
            this.cmbCarrera = new System.Windows.Forms.ComboBox();
            this.lblSemestre = new System.Windows.Forms.Label();
            this.cmbSemestre = new System.Windows.Forms.ComboBox();
            this.rbMatutina = new System.Windows.Forms.RadioButton();
            this.rbVespertina = new System.Windows.Forms.RadioButton();
            this.groupCredenciales = new System.Windows.Forms.GroupBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.chkTerminos = new System.Windows.Forms.CheckBox();
            this.chkNotificaciones = new System.Windows.Forms.CheckBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.listAlumnos = new System.Windows.Forms.ListBox();
            this.menuStrip1.SuspendLayout();
            this.groupDatos.SuspendLayout();
            this.groupCredenciales.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.archivoToolStripMenuItem,
            this.ayudaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(700, 24);
            this.menuStrip1.TabIndex = 0;
            // 
            // archivoToolStripMenuItem
            // 
            this.archivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nuevoToolStripMenuItem,
            this.guardarToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            this.archivoToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.archivoToolStripMenuItem.Text = "Archivo";
            // 
            // nuevoToolStripMenuItem
            // 
            this.nuevoToolStripMenuItem.Name = "nuevoToolStripMenuItem";
            this.nuevoToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.nuevoToolStripMenuItem.Text = "Nuevo";
            this.nuevoToolStripMenuItem.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // guardarToolStripMenuItem
            // 
            this.guardarToolStripMenuItem.Name = "guardarToolStripMenuItem";
            this.guardarToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.guardarToolStripMenuItem.Text = "Guardar";
            this.guardarToolStripMenuItem.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // ayudaToolStripMenuItem
            // 
            this.ayudaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.acercaDeToolStripMenuItem});
            this.ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            this.ayudaToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.ayudaToolStripMenuItem.Text = "Ayuda";
            // 
            // acercaDeToolStripMenuItem
            // 
            this.acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
            this.acercaDeToolStripMenuItem.Size = new System.Drawing.Size(126, 22);
            this.acercaDeToolStripMenuItem.Text = "Acerca de";
            this.acercaDeToolStripMenuItem.Click += new System.EventHandler(this.acercaDeToolStripMenuItem_Click);
            // 
            // groupDatos
            // 
            this.groupDatos.Controls.Add(this.lblJornada);
            this.groupDatos.Controls.Add(this.lblNombre);
            this.groupDatos.Controls.Add(this.txtNombre);
            this.groupDatos.Controls.Add(this.lblCedula);
            this.groupDatos.Controls.Add(this.txtCedula);
            this.groupDatos.Controls.Add(this.lblCarrera);
            this.groupDatos.Controls.Add(this.cmbCarrera);
            this.groupDatos.Controls.Add(this.lblSemestre);
            this.groupDatos.Controls.Add(this.cmbSemestre);
            this.groupDatos.Controls.Add(this.rbMatutina);
            this.groupDatos.Controls.Add(this.rbVespertina);
            this.groupDatos.Location = new System.Drawing.Point(20, 40);
            this.groupDatos.Name = "groupDatos";
            this.groupDatos.Size = new System.Drawing.Size(300, 269);
            this.groupDatos.TabIndex = 1;
            this.groupDatos.TabStop = false;
            this.groupDatos.Text = "Datos del Alumno";
            // 
            // lblJornada
            // 
            this.lblJornada.Location = new System.Drawing.Point(20, 225);
            this.lblJornada.Name = "lblJornada";
            this.lblJornada.Size = new System.Drawing.Size(100, 20);
            this.lblJornada.TabIndex = 0;
            this.lblJornada.Text = "Jornada:";
            // 
            // lblNombre
            // 
            this.lblNombre.Location = new System.Drawing.Point(20, 21);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(100, 23);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(20, 47);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(250, 20);
            this.txtNombre.TabIndex = 2;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            this.txtNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNombre_KeyPress);
            this.txtNombre.Validating += new System.ComponentModel.CancelEventHandler(this.txtNombre_Validating);

            // 
            // lblCedula
            // 
            this.lblCedula.Location = new System.Drawing.Point(20, 75);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(100, 23);
            this.lblCedula.TabIndex = 3;
            this.lblCedula.Text = "Cédula:";
            // 
            // txtCedula
            // 
            this.txtCedula.Location = new System.Drawing.Point(20, 99);
            this.txtCedula.Name = "txtCedula";
            this.txtCedula.Size = new System.Drawing.Size(250, 20);
            this.txtCedula.TabIndex = 4;
            this.txtCedula.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCedula_KeyPress);
            this.txtCedula.TextChanged += new System.EventHandler(this.txtCedula_TextChanged);

            // 
            // lblCarrera
            // 
            this.lblCarrera.Location = new System.Drawing.Point(20, 125);
            this.lblCarrera.Name = "lblCarrera";
            this.lblCarrera.Size = new System.Drawing.Size(100, 23);
            this.lblCarrera.TabIndex = 5;
            this.lblCarrera.Text = "Carrera:";
            // 
            // cmbCarrera
            // 
            this.cmbCarrera.Items.AddRange(new object[] {
            "Ingeniería",
            "Medicina",
            "Derecho",
            "Arquitectura"});
            this.cmbCarrera.Location = new System.Drawing.Point(20, 148);
            this.cmbCarrera.Name = "cmbCarrera";
            this.cmbCarrera.Size = new System.Drawing.Size(250, 21);
            this.cmbCarrera.TabIndex = 6;
            // 
            // lblSemestre
            // 
            this.lblSemestre.Location = new System.Drawing.Point(20, 176);
            this.lblSemestre.Name = "lblSemestre";
            this.lblSemestre.Size = new System.Drawing.Size(100, 23);
            this.lblSemestre.TabIndex = 7;
            this.lblSemestre.Text = "Semestre:";
            // 
            // cmbSemestre
            // 
            this.cmbSemestre.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.cmbSemestre.Location = new System.Drawing.Point(20, 201);
            this.cmbSemestre.Name = "cmbSemestre";
            this.cmbSemestre.Size = new System.Drawing.Size(250, 21);
            this.cmbSemestre.TabIndex = 8;
            // 
            // rbMatutina
            // 
            this.rbMatutina.Location = new System.Drawing.Point(160, 223);
            this.rbMatutina.Name = "rbMatutina";
            this.rbMatutina.Size = new System.Drawing.Size(90, 20);
            this.rbMatutina.TabIndex = 9;
            this.rbMatutina.Text = "Matutina";
            // 
            // rbVespertina
            // 
            this.rbVespertina.Location = new System.Drawing.Point(160, 249);
            this.rbVespertina.Name = "rbVespertina";
            this.rbVespertina.Size = new System.Drawing.Size(90, 20);
            this.rbVespertina.TabIndex = 10;
            this.rbVespertina.Text = "Vespertina";
            // 
            // groupCredenciales
            // 
            this.groupCredenciales.Controls.Add(this.lblUsuario);
            this.groupCredenciales.Controls.Add(this.txtUsuario);
            this.groupCredenciales.Controls.Add(this.lblPass);
            this.groupCredenciales.Controls.Add(this.txtPass);
            this.groupCredenciales.Controls.Add(this.lblConfirm);
            this.groupCredenciales.Controls.Add(this.txtConfirm);
            this.groupCredenciales.Controls.Add(this.chkTerminos);
            this.groupCredenciales.Controls.Add(this.chkNotificaciones);
            this.groupCredenciales.Location = new System.Drawing.Point(350, 40);
            this.groupCredenciales.Name = "groupCredenciales";
            this.groupCredenciales.Size = new System.Drawing.Size(300, 260);
            this.groupCredenciales.TabIndex = 2;
            this.groupCredenciales.TabStop = false;
            this.groupCredenciales.Text = "Credenciales";
            // 
            // lblUsuario
            // 
            this.lblUsuario.Location = new System.Drawing.Point(20, 25);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(120, 20);
            this.lblUsuario.TabIndex = 0;
            this.lblUsuario.Text = "Usuario generado:";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(20, 45);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.ReadOnly = true;
            this.txtUsuario.Size = new System.Drawing.Size(250, 20);
            this.txtUsuario.TabIndex = 1;
            // 
            // lblPass
            // 
            this.lblPass.Location = new System.Drawing.Point(20, 75);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(100, 20);
            this.lblPass.TabIndex = 2;
            this.lblPass.Text = "Contraseña:";
            // 
            // txtPass
            // 
            this.txtPass.Location = new System.Drawing.Point(20, 95);
            this.txtPass.MaxLength = 12;
            this.txtPass.Name = "txtPass";
            this.txtPass.PasswordChar = '*';
            this.txtPass.Size = new System.Drawing.Size(250, 20);
            this.txtPass.TabIndex = 3;
            // 
            // lblConfirm
            // 
            this.lblConfirm.Location = new System.Drawing.Point(20, 125);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(100, 20);
            this.lblConfirm.TabIndex = 4;
            this.lblConfirm.Text = "Confirmar:";
            // 
            // txtConfirm
            // 
            this.txtConfirm.Location = new System.Drawing.Point(20, 145);
            this.txtConfirm.MaxLength = 12;
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.PasswordChar = '*';
            this.txtConfirm.Size = new System.Drawing.Size(250, 20);
            this.txtConfirm.TabIndex = 5;
            // 
            // chkTerminos
            // 
            this.chkTerminos.Location = new System.Drawing.Point(20, 175);
            this.chkTerminos.Name = "chkTerminos";
            this.chkTerminos.Size = new System.Drawing.Size(150, 24);
            this.chkTerminos.TabIndex = 6;
            this.chkTerminos.Text = "Aceptar términos";
            // 
            // chkNotificaciones
            // 
            this.chkNotificaciones.Location = new System.Drawing.Point(20, 205);
            this.chkNotificaciones.Name = "chkNotificaciones";
            this.chkNotificaciones.Size = new System.Drawing.Size(180, 24);
            this.chkNotificaciones.TabIndex = 7;
            this.chkNotificaciones.Text = "Recibir notificaciones";
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(350, 315);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(120, 30);
            this.btnGuardar.TabIndex = 3;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(520, 315);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(120, 30);
            this.btnNuevo.TabIndex = 4;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // listAlumnos
            // 
            this.listAlumnos.Location = new System.Drawing.Point(20, 315);
            this.listAlumnos.Name = "listAlumnos";
            this.listAlumnos.Size = new System.Drawing.Size(300, 121);
            this.listAlumnos.TabIndex = 5;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.groupDatos);
            this.Controls.Add(this.groupCredenciales);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.listAlumnos);
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Registro de Alumnos";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupDatos.ResumeLayout(false);
            this.groupDatos.PerformLayout();
            this.groupCredenciales.ResumeLayout(false);
            this.groupCredenciales.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem archivoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nuevoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem guardarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ayudaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem acercaDeToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupDatos;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.ComboBox cmbCarrera;
        private System.Windows.Forms.ComboBox cmbSemestre;
        private System.Windows.Forms.RadioButton rbMatutina;
        private System.Windows.Forms.RadioButton rbVespertina;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblCarrera;
        private System.Windows.Forms.Label lblSemestre;
        private System.Windows.Forms.Label lblJornada;
        private System.Windows.Forms.GroupBox groupCredenciales;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.CheckBox chkTerminos;
        private System.Windows.Forms.CheckBox chkNotificaciones;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.ListBox listAlumnos;
    }
}
