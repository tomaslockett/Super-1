namespace View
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
            this.dataGridViewCliente = new System.Windows.Forms.DataGridView();
            this.dataGridViewProducto = new System.Windows.Forms.DataGridView();
            this.buttonAltaCliente = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonModificar = new System.Windows.Forms.Button();
            this.buttonBaja = new System.Windows.Forms.Button();
            this.buttonAltaProducto = new System.Windows.Forms.Button();
            this.textBoxNombre = new System.Windows.Forms.TextBox();
            this.userControl1Cantidad = new View.UserControl1();
            this.dataGridViewCompras = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCliente)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProducto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCompras)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewCliente
            // 
            this.dataGridViewCliente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCliente.Location = new System.Drawing.Point(12, 23);
            this.dataGridViewCliente.Name = "dataGridViewCliente";
            this.dataGridViewCliente.Size = new System.Drawing.Size(400, 289);
            this.dataGridViewCliente.TabIndex = 0;
            this.dataGridViewCliente.SelectionChanged += new System.EventHandler(this.dataGridViewCliente_SelectionChanged);
            // 
            // dataGridViewProducto
            // 
            this.dataGridViewProducto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewProducto.Location = new System.Drawing.Point(433, 44);
            this.dataGridViewProducto.Name = "dataGridViewProducto";
            this.dataGridViewProducto.Size = new System.Drawing.Size(355, 268);
            this.dataGridViewProducto.TabIndex = 1;
            // 
            // buttonAltaCliente
            // 
            this.buttonAltaCliente.Location = new System.Drawing.Point(16, 349);
            this.buttonAltaCliente.Name = "buttonAltaCliente";
            this.buttonAltaCliente.Size = new System.Drawing.Size(75, 23);
            this.buttonAltaCliente.TabIndex = 2;
            this.buttonAltaCliente.Text = "Alta";
            this.buttonAltaCliente.UseVisualStyleBackColor = true;
            this.buttonAltaCliente.Click += new System.EventHandler(this.buttonAltaCliente_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 319);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Cliente";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(433, 318);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Producto";
            // 
            // buttonModificar
            // 
            this.buttonModificar.Location = new System.Drawing.Point(97, 349);
            this.buttonModificar.Name = "buttonModificar";
            this.buttonModificar.Size = new System.Drawing.Size(75, 23);
            this.buttonModificar.TabIndex = 5;
            this.buttonModificar.Text = "Modificar";
            this.buttonModificar.UseVisualStyleBackColor = true;
            this.buttonModificar.Click += new System.EventHandler(this.buttonModificar_Click);
            // 
            // buttonBaja
            // 
            this.buttonBaja.Location = new System.Drawing.Point(178, 349);
            this.buttonBaja.Name = "buttonBaja";
            this.buttonBaja.Size = new System.Drawing.Size(75, 23);
            this.buttonBaja.TabIndex = 6;
            this.buttonBaja.Text = "Baja";
            this.buttonBaja.UseVisualStyleBackColor = true;
            this.buttonBaja.Click += new System.EventHandler(this.buttonBaja_Click);
            // 
            // buttonAltaProducto
            // 
            this.buttonAltaProducto.Location = new System.Drawing.Point(436, 349);
            this.buttonAltaProducto.Name = "buttonAltaProducto";
            this.buttonAltaProducto.Size = new System.Drawing.Size(75, 23);
            this.buttonAltaProducto.TabIndex = 7;
            this.buttonAltaProducto.Text = "Alta";
            this.buttonAltaProducto.UseVisualStyleBackColor = true;
            this.buttonAltaProducto.Click += new System.EventHandler(this.buttonAltaProducto_Click);
            // 
            // textBoxNombre
            // 
            this.textBoxNombre.Location = new System.Drawing.Point(16, 390);
            this.textBoxNombre.Name = "textBoxNombre";
            this.textBoxNombre.Size = new System.Drawing.Size(100, 20);
            this.textBoxNombre.TabIndex = 8;
            // 
            // userControl1Cantidad
            // 
            this.userControl1Cantidad.Location = new System.Drawing.Point(433, 380);
            this.userControl1Cantidad.Name = "userControl1Cantidad";
            this.userControl1Cantidad.Size = new System.Drawing.Size(111, 30);
            this.userControl1Cantidad.TabIndex = 9;
            this.userControl1Cantidad.Texto = "";
            // 
            // dataGridViewCompras
            // 
            this.dataGridViewCompras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCompras.Location = new System.Drawing.Point(794, 44);
            this.dataGridViewCompras.Name = "dataGridViewCompras";
            this.dataGridViewCompras.Size = new System.Drawing.Size(355, 268);
            this.dataGridViewCompras.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(791, 319);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Compras";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1190, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dataGridViewCompras);
            this.Controls.Add(this.userControl1Cantidad);
            this.Controls.Add(this.textBoxNombre);
            this.Controls.Add(this.buttonAltaProducto);
            this.Controls.Add(this.buttonBaja);
            this.Controls.Add(this.buttonModificar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonAltaCliente);
            this.Controls.Add(this.dataGridViewProducto);
            this.Controls.Add(this.dataGridViewCliente);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCliente)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProducto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCompras)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewCliente;
        private System.Windows.Forms.DataGridView dataGridViewProducto;
        private System.Windows.Forms.Button buttonAltaCliente;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonModificar;
        private System.Windows.Forms.Button buttonBaja;
        private System.Windows.Forms.Button buttonAltaProducto;
        private System.Windows.Forms.TextBox textBoxNombre;
        private UserControl1 userControl1Cantidad;
        private System.Windows.Forms.DataGridView dataGridViewCompras;
        private System.Windows.Forms.Label label3;
    }
}

