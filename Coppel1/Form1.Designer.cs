namespace Coppel1
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageEmpleado = new System.Windows.Forms.TabPage();
            this.dgvEmpleado = new System.Windows.Forms.DataGridView();

            // CAMBIO 1: CentroTrabajo -> Centro
            this.tabPageCentro = new System.Windows.Forms.TabPage();
            this.dgvCentro = new System.Windows.Forms.DataGridView();

            // CAMBIO 2: Puestos -> Puesto
            this.tabPagePuesto = new System.Windows.Forms.TabPage();
            this.dgvPuesto = new System.Windows.Forms.DataGridView();

            // CAMBIO 3: Directivos -> Directivo
            this.tabPageDirectivo = new System.Windows.Forms.TabPage();
            this.dgvDirectivo = new System.Windows.Forms.DataGridView();

            this.tabControl1.SuspendLayout();
            this.tabPageEmpleado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleado)).BeginInit();

            this.tabPageCentro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCentro)).BeginInit();

            this.tabPagePuesto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPuesto)).BeginInit();

            this.tabPageDirectivo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDirectivo)).BeginInit();

            this.SuspendLayout();

            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageEmpleado);
            this.tabControl1.Controls.Add(this.tabPageCentro);   
            this.tabControl1.Controls.Add(this.tabPagePuesto);  
            this.tabControl1.Controls.Add(this.tabPageDirectivo);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1024, 600);
            this.tabControl1.TabIndex = 0;

            // 
            // tabPageEmpleado
            // 
            this.tabPageEmpleado.Controls.Add(this.dgvEmpleado);
            this.tabPageEmpleado.Location = new System.Drawing.Point(4, 25);
            this.tabPageEmpleado.Name = "tabPageEmpleado";
            this.tabPageEmpleado.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageEmpleado.Size = new System.Drawing.Size(1016, 571);
            this.tabPageEmpleado.TabIndex = 0;
            this.tabPageEmpleado.Text = "Empleados";
            this.tabPageEmpleado.UseVisualStyleBackColor = true;

            // 
            // dgvEmpleado
            // 
            this.dgvEmpleado.AllowUserToAddRows = false;
            this.dgvEmpleado.AllowUserToDeleteRows = false;
            this.dgvEmpleado.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmpleado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmpleado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEmpleado.Location = new System.Drawing.Point(3, 3);
            this.dgvEmpleado.Name = "dgvEmpleado";
            this.dgvEmpleado.ReadOnly = true;
            this.dgvEmpleado.RowHeadersWidth = 51;
            this.dgvEmpleado.RowTemplate.Height = 24;
            this.dgvEmpleado.Size = new System.Drawing.Size(1010, 565);
            this.dgvEmpleado.TabIndex = 0;

            // 
            // tabPageCentro 
            // 
            this.tabPageCentro.Controls.Add(this.dgvCentro); 
            this.tabPageCentro.Location = new System.Drawing.Point(4, 25);
            this.tabPageCentro.Name = "tabPageCentro";
            this.tabPageCentro.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCentro.Size = new System.Drawing.Size(1016, 571);
            this.tabPageCentro.TabIndex = 1;
            this.tabPageCentro.Text = "Centros de Trabajo";
            this.tabPageCentro.UseVisualStyleBackColor = true;

            // 
            // dgvCentro 
            // 
            this.dgvCentro.AllowUserToAddRows = false;
            this.dgvCentro.AllowUserToDeleteRows = false;
            this.dgvCentro.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCentro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCentro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCentro.Location = new System.Drawing.Point(3, 3);
            this.dgvCentro.Name = "dgvCentro";
            this.dgvCentro.ReadOnly = true;
            this.dgvCentro.RowHeadersWidth = 51;
            this.dgvCentro.RowTemplate.Height = 24;
            this.dgvCentro.Size = new System.Drawing.Size(1010, 565);
            this.dgvCentro.TabIndex = 0;

            // 
            // tabPagePuesto 
            // 
            this.tabPagePuesto.Controls.Add(this.dgvPuesto);
            this.tabPagePuesto.Location = new System.Drawing.Point(4, 25);
            this.tabPagePuesto.Name = "tabPagePuesto";
            this.tabPagePuesto.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePuesto.Size = new System.Drawing.Size(1016, 571);
            this.tabPagePuesto.TabIndex = 2;
            this.tabPagePuesto.Text = "Puestos";
            this.tabPagePuesto.UseVisualStyleBackColor = true;

            // 
            // dgvPuesto 
            // 
            this.dgvPuesto.AllowUserToAddRows = false;
            this.dgvPuesto.AllowUserToDeleteRows = false;
            this.dgvPuesto.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPuesto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPuesto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPuesto.Location = new System.Drawing.Point(3, 3);
            this.dgvPuesto.Name = "dgvPuesto";
            this.dgvPuesto.ReadOnly = true;
            this.dgvPuesto.RowHeadersWidth = 51;
            this.dgvPuesto.RowTemplate.Height = 24;
            this.dgvPuesto.Size = new System.Drawing.Size(1010, 565);
            this.dgvPuesto.TabIndex = 0;

            // 
            // tabPageDirectivo
            // 
            this.tabPageDirectivo.Controls.Add(this.dgvDirectivo);
            this.tabPageDirectivo.Location = new System.Drawing.Point(4, 25);
            this.tabPageDirectivo.Name = "tabPageDirectivo";
            this.tabPageDirectivo.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDirectivo.Size = new System.Drawing.Size(1016, 571);
            this.tabPageDirectivo.TabIndex = 3;
            this.tabPageDirectivo.Text = "Directivos";
            this.tabPageDirectivo.UseVisualStyleBackColor = true;

            // 
            // dgvDirectivo 
            // 
            this.dgvDirectivo.AllowUserToAddRows = false;
            this.dgvDirectivo.AllowUserToDeleteRows = false;
            this.dgvDirectivo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDirectivo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDirectivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDirectivo.Location = new System.Drawing.Point(3, 3);
            this.dgvDirectivo.Name = "dgvDirectivo";
            this.dgvDirectivo.ReadOnly = true;
            this.dgvDirectivo.RowHeadersWidth = 51;
            this.dgvDirectivo.RowTemplate.Height = 24;
            this.dgvDirectivo.Size = new System.Drawing.Size(1010, 565);
            this.dgvDirectivo.TabIndex = 0;

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 600);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Control de Empleados Coppel";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);

            this.tabPageEmpleado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleado)).EndInit();

            this.tabPageCentro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCentro)).EndInit();

            this.tabPagePuesto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPuesto)).EndInit();

            this.tabPageDirectivo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDirectivo)).EndInit();

            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;

        private System.Windows.Forms.TabPage tabPageEmpleado;
        private System.Windows.Forms.DataGridView dgvEmpleado;

        private System.Windows.Forms.TabPage tabPageCentro; 
        private System.Windows.Forms.DataGridView dgvCentro; 

        private System.Windows.Forms.TabPage tabPagePuesto; 
        private System.Windows.Forms.DataGridView dgvPuesto; 

        private System.Windows.Forms.TabPage tabPageDirectivo; 
        private System.Windows.Forms.DataGridView dgvDirectivo; 
    }
}