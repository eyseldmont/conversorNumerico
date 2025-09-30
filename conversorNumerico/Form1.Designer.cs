namespace conversorNumerico
{
    partial class Form1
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
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            txtNumero1 = new TextBox();
            txtNumero2 = new TextBox();
            lblResultado = new Label();
            btnEjecutar = new Button();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            label4 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(114, 102);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 0;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(710, 102);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 1;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(409, 102);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(121, 23);
            comboBox3.TabIndex = 2;
            // 
            // txtNumero1
            // 
            txtNumero1.Location = new Point(211, 186);
            txtNumero1.Name = "txtNumero1";
            txtNumero1.Size = new Size(100, 23);
            txtNumero1.TabIndex = 3;
            // 
            // txtNumero2
            // 
            txtNumero2.Location = new Point(514, 186);
            txtNumero2.Name = "txtNumero2";
            txtNumero2.Size = new Size(100, 23);
            txtNumero2.TabIndex = 4;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Lucida Sans", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(467, 286);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(22, 22);
            lblResultado.TabIndex = 6;
            lblResultado.Text = "0";
            // 
            // btnEjecutar
            // 
            btnEjecutar.Location = new Point(694, 177);
            btnEjecutar.Name = "btnEjecutar";
            btnEjecutar.Size = new Size(104, 39);
            btnEjecutar.TabIndex = 7;
            btnEjecutar.Text = "OK";
            btnEjecutar.UseVisualStyleBackColor = true;
            btnEjecutar.Click += btnEjecutar_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Lucida Sans", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(359, 9);
            label2.Name = "label2";
            label2.Size = new Size(214, 22);
            label2.TabIndex = 8;
            label2.Text = "Convertor Numérico";
            label2.TextAlign = ContentAlignment.BottomRight;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Lucida Sans", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(359, 66);
            label3.Name = "label3";
            label3.Size = new Size(239, 18);
            label3.TabIndex = 9;
            label3.Text = "Conversores y operaciones :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Lucida Sans", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(123, 190);
            label5.Name = "label5";
            label5.Size = new Size(70, 17);
            label5.TabIndex = 11;
            label5.Text = "Valor 1 :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Lucida Sans", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(435, 189);
            label4.Name = "label4";
            label4.Size = new Size(70, 17);
            label4.TabIndex = 12;
            label4.Text = "Valor 2 :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Sans", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(262, 279);
            label1.Name = "label1";
            label1.Size = new Size(125, 24);
            label1.TabIndex = 13;
            label1.Text = "Resultado :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 395);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnEjecutar);
            Controls.Add(lblResultado);
            Controls.Add(txtNumero2);
            Controls.Add(txtNumero1);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private TextBox txtNumero1;
        private TextBox txtNumero2;
        private Label lblResultado;
        private Button btnEjecutar;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label4;
        private Label label1;
    }
}
