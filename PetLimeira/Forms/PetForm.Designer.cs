namespace PetLimeira.Forms
{
    partial class PetForm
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
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            cmbSexo = new ComboBox();
            label9 = new Label();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label8 = new Label();
            label7 = new Label();
            cmbTutor = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            numPeso = new NumericUpDown();
            txtRaca = new TextBox();
            label4 = new Label();
            txtEspecie = new TextBox();
            label3 = new Label();
            txtNome = new TextBox();
            label2 = new Label();
            dtpNasc = new DateTimePicker();
            cbIsCastrated = new CheckBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPeso).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(394, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1051, 742);
            dataGridView1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ScrollBar;
            panel1.Controls.Add(cmbSexo);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(cmbTutor);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(numPeso);
            panel1.Controls.Add(txtRaca);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtEspecie);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtNome);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dtpNasc);
            panel1.Controls.Add(cbIsCastrated);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(376, 742);
            panel1.TabIndex = 1;
            // 
            // cmbSexo
            // 
            cmbSexo.FormattingEnabled = true;
            cmbSexo.Items.AddRange(new object[] { "M", "F" });
            cmbSexo.Location = new Point(158, 360);
            cmbSexo.Name = "cmbSexo";
            cmbSexo.Size = new Size(194, 23);
            cmbSexo.TabIndex = 21;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F);
            label9.Location = new Point(36, 360);
            label9.Name = "label9";
            label9.Size = new Size(116, 21);
            label9.TabIndex = 20;
            label9.Text = "Sexo (M ou F)  :";
            // 
            // button4
            // 
            button4.Location = new Point(276, 475);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 19;
            button4.Text = "Excluir";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(198, 475);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 18;
            button3.Text = "Limpar";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(117, 475);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 17;
            button2.Text = "Atualizar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(36, 475);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 16;
            button1.Text = "Cadastrar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label8.Location = new Point(143, 21);
            label8.Name = "label8";
            label8.Size = new Size(98, 46);
            label8.TabIndex = 15;
            label8.Text = "PETS";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(36, 405);
            label7.Name = "label7";
            label7.Size = new Size(54, 21);
            label7.TabIndex = 14;
            label7.Text = "Tutor :";
            // 
            // cmbTutor
            // 
            cmbTutor.FormattingEnabled = true;
            cmbTutor.Location = new Point(96, 403);
            cmbTutor.Name = "cmbTutor";
            cmbTutor.Size = new Size(256, 23);
            cmbTutor.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(28, 319);
            label6.Name = "label6";
            label6.Size = new Size(158, 21);
            label6.TabIndex = 12;
            label6.Text = "Data de nascimento : ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(30, 268);
            label5.Name = "label5";
            label5.Size = new Size(97, 21);
            label5.TabIndex = 11;
            label5.Text = "Peso em Kg :";
            // 
            // numPeso
            // 
            numPeso.Location = new Point(131, 268);
            numPeso.Name = "numPeso";
            numPeso.Size = new Size(71, 23);
            numPeso.TabIndex = 10;
            // 
            // txtRaca
            // 
            txtRaca.Location = new Point(96, 215);
            txtRaca.Name = "txtRaca";
            txtRaca.Size = new Size(256, 23);
            txtRaca.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(40, 215);
            label4.Name = "label4";
            label4.Size = new Size(50, 21);
            label4.TabIndex = 7;
            label4.Text = "Raça :";
            // 
            // txtEspecie
            // 
            txtEspecie.Location = new Point(96, 155);
            txtEspecie.Name = "txtEspecie";
            txtEspecie.Size = new Size(256, 23);
            txtEspecie.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(28, 153);
            label3.Name = "label3";
            label3.Size = new Size(68, 21);
            label3.TabIndex = 5;
            label3.Text = "Espécie :";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(96, 98);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(256, 23);
            txtNome.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(30, 98);
            label2.Name = "label2";
            label2.Size = new Size(60, 21);
            label2.TabIndex = 3;
            label2.Text = "Nome :";
            // 
            // dtpNasc
            // 
            dtpNasc.Format = DateTimePickerFormat.Short;
            dtpNasc.Location = new Point(192, 319);
            dtpNasc.Name = "dtpNasc";
            dtpNasc.Size = new Size(160, 23);
            dtpNasc.TabIndex = 2;
            // 
            // cbIsCastrated
            // 
            cbIsCastrated.Font = new Font("Segoe UI", 12F);
            cbIsCastrated.Location = new Point(312, 274);
            cbIsCastrated.Name = "cbIsCastrated";
            cbIsCastrated.Size = new Size(14, 14);
            cbIsCastrated.TabIndex = 1;
            cbIsCastrated.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(218, 270);
            label1.Name = "label1";
            label1.Size = new Size(88, 21);
            label1.TabIndex = 0;
            label1.Text = "É castrado?";
            // 
            // PetForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1457, 766);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Name = "PetForm";
            Text = "PetForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPeso).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Panel panel1;
        private DateTimePicker dtpNasc;
        private CheckBox cbIsCastrated;
        private Label label1;
        private TextBox txtRaca;
        private Label label4;
        private TextBox txtEspecie;
        private Label label3;
        private TextBox txtNome;
        private Label label2;
        private Label label6;
        private Label label5;
        private NumericUpDown numPeso;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private Label label8;
        private Label label7;
        private ComboBox cmbTutor;
        private ComboBox cmbSexo;
        private Label label9;
    }
}