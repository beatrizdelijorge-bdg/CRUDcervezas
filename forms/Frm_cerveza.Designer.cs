namespace CRUDcervezas.forms
{
    partial class Frm_cerveza
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_Nombre = new Label();
            lbl_Alcohol = new Label();
            lbl_Estilo = new Label();
            lbl_Precio = new Label();
            txt_Nombre = new TextBox();
            txt_Estilo = new TextBox();
            txt_Alcohol = new TextBox();
            txt_Precio = new TextBox();
            btn_Cancelar = new Button();
            btn_Aceptar = new Button();
            SuspendLayout();
            // 
            // lbl_Nombre
            // 
            lbl_Nombre.AutoSize = true;
            lbl_Nombre.Font = new Font("Segoe UI", 12F);
            lbl_Nombre.ForeColor = SystemColors.HotTrack;
            lbl_Nombre.Location = new Point(12, 26);
            lbl_Nombre.Name = "lbl_Nombre";
            lbl_Nombre.Size = new Size(93, 28);
            lbl_Nombre.TabIndex = 0;
            lbl_Nombre.Text = "NOMBRE";
            // 
            // lbl_Alcohol
            // 
            lbl_Alcohol.AutoSize = true;
            lbl_Alcohol.Font = new Font("Segoe UI", 12F);
            lbl_Alcohol.ForeColor = SystemColors.HotTrack;
            lbl_Alcohol.Location = new Point(12, 148);
            lbl_Alcohol.Name = "lbl_Alcohol";
            lbl_Alcohol.Size = new Size(97, 28);
            lbl_Alcohol.TabIndex = 1;
            lbl_Alcohol.Text = "ALCOHOL";
            lbl_Alcohol.Click += label2_Click;
            // 
            // lbl_Estilo
            // 
            lbl_Estilo.AutoSize = true;
            lbl_Estilo.Font = new Font("Segoe UI", 12F);
            lbl_Estilo.ForeColor = SystemColors.HotTrack;
            lbl_Estilo.Location = new Point(16, 96);
            lbl_Estilo.Name = "lbl_Estilo";
            lbl_Estilo.Size = new Size(71, 28);
            lbl_Estilo.TabIndex = 1;
            lbl_Estilo.Text = "ESTILO";
            // 
            // lbl_Precio
            // 
            lbl_Precio.AutoSize = true;
            lbl_Precio.Font = new Font("Segoe UI", 12F);
            lbl_Precio.ForeColor = SystemColors.HotTrack;
            lbl_Precio.Location = new Point(12, 220);
            lbl_Precio.Name = "lbl_Precio";
            lbl_Precio.Size = new Size(77, 28);
            lbl_Precio.TabIndex = 1;
            lbl_Precio.Text = "PRECIO";
            // 
            // txt_Nombre
            // 
            txt_Nombre.Font = new Font("Segoe UI", 12F);
            txt_Nombre.Location = new Point(115, 26);
            txt_Nombre.Name = "txt_Nombre";
            txt_Nombre.Size = new Size(297, 34);
            txt_Nombre.TabIndex = 2;
            // 
            // txt_Estilo
            // 
            txt_Estilo.Font = new Font("Segoe UI", 12F);
            txt_Estilo.Location = new Point(115, 93);
            txt_Estilo.Name = "txt_Estilo";
            txt_Estilo.Size = new Size(297, 34);
            txt_Estilo.TabIndex = 2;
            // 
            // txt_Alcohol
            // 
            txt_Alcohol.Font = new Font("Segoe UI", 12F);
            txt_Alcohol.Location = new Point(115, 142);
            txt_Alcohol.Name = "txt_Alcohol";
            txt_Alcohol.Size = new Size(297, 34);
            txt_Alcohol.TabIndex = 2;
            // 
            // txt_Precio
            // 
            txt_Precio.Font = new Font("Segoe UI", 12F);
            txt_Precio.Location = new Point(115, 214);
            txt_Precio.Name = "txt_Precio";
            txt_Precio.Size = new Size(297, 34);
            txt_Precio.TabIndex = 2;
            // 
            // btn_Cancelar
            // 
            btn_Cancelar.Location = new Point(73, 332);
            btn_Cancelar.Name = "btn_Cancelar";
            btn_Cancelar.Size = new Size(94, 29);
            btn_Cancelar.TabIndex = 3;
            btn_Cancelar.Text = "CANCELAR";
            btn_Cancelar.UseVisualStyleBackColor = true;
            // 
            // btn_Aceptar
            // 
            btn_Aceptar.Location = new Point(307, 332);
            btn_Aceptar.Name = "btn_Aceptar";
            btn_Aceptar.Size = new Size(94, 29);
            btn_Aceptar.TabIndex = 3;
            btn_Aceptar.Text = "ACEPTAR";
            btn_Aceptar.UseVisualStyleBackColor = true;
            // 
            // Frm_cerveza
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 450);
            Controls.Add(btn_Aceptar);
            Controls.Add(btn_Cancelar);
            Controls.Add(txt_Precio);
            Controls.Add(txt_Alcohol);
            Controls.Add(txt_Estilo);
            Controls.Add(txt_Nombre);
            Controls.Add(lbl_Estilo);
            Controls.Add(lbl_Precio);
            Controls.Add(lbl_Alcohol);
            Controls.Add(lbl_Nombre);
            Name = "Frm_cerveza";
            Text = "NUEVA_CERVEZA";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Nombre;
        private Label lbl_Alcohol;
        private Label lbl_Estilo;
        private Label lbl_Precio;
        private TextBox txt_Nombre;
        private TextBox txt_Estilo;
        private TextBox txt_Alcohol;
        private TextBox txt_Precio;
        private Button btn_Cancelar;
        private Button btn_Aceptar;
    }
}