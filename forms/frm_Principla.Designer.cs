namespace CRUDcervezas
{
    partial class frm_Principla
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgv_cervezas = new DataGridView();
            gb_acciones = new GroupBox();
            btn_Eliminar = new Button();
            btn_Modificar = new Button();
            btn_Agregar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_cervezas).BeginInit();
            gb_acciones.SuspendLayout();
            SuspendLayout();
            // 
            // dgv_cervezas
            // 
            dgv_cervezas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_cervezas.Location = new Point(2, 12);
            dgv_cervezas.Name = "dgv_cervezas";
            dgv_cervezas.RowHeadersWidth = 51;
            dgv_cervezas.Size = new Size(547, 324);
            dgv_cervezas.TabIndex = 0;
            // 
            // gb_acciones
            // 
            gb_acciones.Controls.Add(btn_Eliminar);
            gb_acciones.Controls.Add(btn_Modificar);
            gb_acciones.Controls.Add(btn_Agregar);
            gb_acciones.Location = new Point(555, 12);
            gb_acciones.Name = "gb_acciones";
            gb_acciones.Size = new Size(233, 324);
            gb_acciones.TabIndex = 1;
            gb_acciones.TabStop = false;
            gb_acciones.Text = "Acciones";
            // 
            // btn_Eliminar
            // 
            btn_Eliminar.Location = new Point(67, 224);
            btn_Eliminar.Name = "btn_Eliminar";
            btn_Eliminar.Size = new Size(111, 49);
            btn_Eliminar.TabIndex = 0;
            btn_Eliminar.Text = "Eliminar";
            btn_Eliminar.UseVisualStyleBackColor = true;
            // 
            // btn_Modificar
            // 
            btn_Modificar.Location = new Point(67, 116);
            btn_Modificar.Name = "btn_Modificar";
            btn_Modificar.Size = new Size(111, 49);
            btn_Modificar.TabIndex = 0;
            btn_Modificar.Text = "Modificar";
            btn_Modificar.UseVisualStyleBackColor = true;
            // 
            // btn_Agregar
            // 
            btn_Agregar.Location = new Point(67, 26);
            btn_Agregar.Name = "btn_Agregar";
            btn_Agregar.Size = new Size(111, 49);
            btn_Agregar.TabIndex = 0;
            btn_Agregar.Text = "Agregar";
            btn_Agregar.UseVisualStyleBackColor = true;
            // 
            // frm_Principla
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 357);
            Controls.Add(gb_acciones);
            Controls.Add(dgv_cervezas);
            Name = "frm_Principla";
            Text = "CRUDcervezas";
            Load += frm_Principla_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_cervezas).EndInit();
            gb_acciones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgv_cervezas;
        private GroupBox gb_acciones;
        private Button btn_Eliminar;
        private Button btn_Modificar;
        private Button btn_Agregar;
    }
}
