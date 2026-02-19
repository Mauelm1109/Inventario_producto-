namespace Inventario_Producto.presentación
{
    partial class form_agregar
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
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_box_IDproducto = new System.Windows.Forms.TextBox();
            this.txtbox_Stock = new System.Windows.Forms.TextBox();
            this.txtbox_precio = new System.Windows.Forms.TextBox();
            this.txtbox_NombreProducto = new System.Windows.Forms.TextBox();
            this.btn_guardar_form_nuevo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "id_producto";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(47, 182);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Stock";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(47, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "precio";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(47, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "nombre de producto";
            // 
            // txt_box_IDproducto
            // 
            this.txt_box_IDproducto.Location = new System.Drawing.Point(192, 29);
            this.txt_box_IDproducto.Name = "txt_box_IDproducto";
            this.txt_box_IDproducto.Size = new System.Drawing.Size(215, 22);
            this.txt_box_IDproducto.TabIndex = 5;
            // 
            // txtbox_Stock
            // 
            this.txtbox_Stock.Location = new System.Drawing.Point(192, 176);
            this.txtbox_Stock.Name = "txtbox_Stock";
            this.txtbox_Stock.Size = new System.Drawing.Size(215, 22);
            this.txtbox_Stock.TabIndex = 6;
            // 
            // txtbox_precio
            // 
            this.txtbox_precio.Location = new System.Drawing.Point(192, 120);
            this.txtbox_precio.Name = "txtbox_precio";
            this.txtbox_precio.Size = new System.Drawing.Size(215, 22);
            this.txtbox_precio.TabIndex = 7;
            // 
            // txtbox_NombreProducto
            // 
            this.txtbox_NombreProducto.Location = new System.Drawing.Point(192, 77);
            this.txtbox_NombreProducto.Name = "txtbox_NombreProducto";
            this.txtbox_NombreProducto.Size = new System.Drawing.Size(215, 22);
            this.txtbox_NombreProducto.TabIndex = 8;
            // 
            // btn_guardar_form_nuevo
            // 
            this.btn_guardar_form_nuevo.Location = new System.Drawing.Point(245, 363);
            this.btn_guardar_form_nuevo.Name = "btn_guardar_form_nuevo";
            this.btn_guardar_form_nuevo.Size = new System.Drawing.Size(244, 63);
            this.btn_guardar_form_nuevo.TabIndex = 9;
            this.btn_guardar_form_nuevo.Text = "Guardar";
            this.btn_guardar_form_nuevo.UseVisualStyleBackColor = true;
            this.btn_guardar_form_nuevo.Click += new System.EventHandler(this.button1_Click);
            // 
            // form_agregar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_guardar_form_nuevo);
            this.Controls.Add(this.txtbox_NombreProducto);
            this.Controls.Add(this.txtbox_precio);
            this.Controls.Add(this.txtbox_Stock);
            this.Controls.Add(this.txt_box_IDproducto);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Name = "form_agregar";
            this.Text = "Form_nuevo";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_box_IDproducto;
        private System.Windows.Forms.TextBox txtbox_Stock;
        private System.Windows.Forms.TextBox txtbox_precio;
        private System.Windows.Forms.TextBox txtbox_NombreProducto;
        private System.Windows.Forms.Button btn_guardar_form_nuevo;
    }
}