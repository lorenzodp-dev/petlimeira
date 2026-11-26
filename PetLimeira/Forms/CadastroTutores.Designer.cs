namespace PetLimeira.Forms
{
    partial class CadastroTutores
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
            groupBox1 = new GroupBox();
            txtBairro = new TextBox();
            txtEmail = new TextBox();
            numTel2 = new TextBox();
            txtNumTel1 = new TextBox();
            btnLimpar = new Button();
            btnExcluir = new Button();
            btnAtualizar = new Button();
            Cadastrar = new Button();
            txtCidade = new TextBox();
            txtCep = new TextBox();
            txtNum = new TextBox();
            txtRua = new TextBox();
            txtCpf = new TextBox();
            txtNome = new TextBox();
            dataGridView1 = new DataGridView();
            txtBusca = new TextBox();
            btnBuscar = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox1.BackColor = SystemColors.ControlLight;
            groupBox1.Controls.Add(txtBairro);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(numTel2);
            groupBox1.Controls.Add(txtNumTel1);
            groupBox1.Controls.Add(btnLimpar);
            groupBox1.Controls.Add(btnExcluir);
            groupBox1.Controls.Add(btnAtualizar);
            groupBox1.Controls.Add(Cadastrar);
            groupBox1.Controls.Add(txtCidade);
            groupBox1.Controls.Add(txtCep);
            groupBox1.Controls.Add(txtNum);
            groupBox1.Controls.Add(txtRua);
            groupBox1.Controls.Add(txtCpf);
            groupBox1.Controls.Add(txtNome);
            groupBox1.Font = new Font("Arial Unicode MS", 21.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(377, 607);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dados do Tutor";
            // 
            // txtBairro
            // 
            txtBairro.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBairro.Location = new Point(6, 228);
            txtBairro.Name = "txtBairro";
            txtBairro.PlaceholderText = "Bairro";
            txtBairro.Size = new Size(364, 33);
            txtBairro.TabIndex = 13;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(6, 140);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(364, 33);
            txtEmail.TabIndex = 12;
            // 
            // numTel2
            // 
            numTel2.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numTel2.Location = new Point(6, 334);
            numTel2.Name = "numTel2";
            numTel2.PlaceholderText = "Telefone 2 (opcional)";
            numTel2.Size = new Size(364, 33);
            numTel2.TabIndex = 11;
            // 
            // txtNumTel1
            // 
            txtNumTel1.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNumTel1.Location = new Point(7, 280);
            txtNumTel1.Name = "txtNumTel1";
            txtNumTel1.PlaceholderText = "Telefone 1";
            txtNumTel1.Size = new Size(364, 33);
            txtNumTel1.TabIndex = 10;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(128, 509);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(116, 41);
            btnLimpar.TabIndex = 9;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.Location = new Point(250, 453);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(116, 41);
            btnExcluir.TabIndex = 8;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAtualizar.Location = new Point(128, 453);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(116, 41);
            btnAtualizar.TabIndex = 7;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // Cadastrar
            // 
            Cadastrar.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Cadastrar.Location = new Point(6, 453);
            Cadastrar.Name = "Cadastrar";
            Cadastrar.Size = new Size(116, 41);
            Cadastrar.TabIndex = 6;
            Cadastrar.Text = "Cadastrar";
            Cadastrar.UseVisualStyleBackColor = true;
            Cadastrar.Click += Cadastrar_Click;
            // 
            // txtCidade
            // 
            txtCidade.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCidade.Location = new Point(218, 389);
            txtCidade.Name = "txtCidade";
            txtCidade.PlaceholderText = "Cidade";
            txtCidade.Size = new Size(152, 33);
            txtCidade.TabIndex = 5;
            // 
            // txtCep
            // 
            txtCep.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCep.Location = new Point(76, 389);
            txtCep.Name = "txtCep";
            txtCep.PlaceholderText = "CEP";
            txtCep.Size = new Size(136, 33);
            txtCep.TabIndex = 4;
            // 
            // txtNum
            // 
            txtNum.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNum.Location = new Point(6, 389);
            txtNum.Name = "txtNum";
            txtNum.PlaceholderText = "Nº";
            txtNum.Size = new Size(64, 33);
            txtNum.TabIndex = 3;
            // 
            // txtRua
            // 
            txtRua.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtRua.Location = new Point(6, 189);
            txtRua.Name = "txtRua";
            txtRua.PlaceholderText = "Rua";
            txtRua.Size = new Size(364, 33);
            txtRua.TabIndex = 2;
            // 
            // txtCpf
            // 
            txtCpf.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCpf.Location = new Point(7, 101);
            txtCpf.Name = "txtCpf";
            txtCpf.PlaceholderText = "CPF";
            txtCpf.Size = new Size(364, 33);
            txtCpf.TabIndex = 1;
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(6, 62);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome completo";
            txtNome.Size = new Size(364, 33);
            txtNome.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(445, 74);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(729, 545);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // txtBusca
            // 
            txtBusca.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBusca.Location = new Point(445, 24);
            txtBusca.Name = "txtBusca";
            txtBusca.PlaceholderText = "Buscar tutores";
            txtBusca.Size = new Size(470, 33);
            txtBusca.TabIndex = 2;
            txtBusca.TextChanged += txtBusca_TextChanged;
            // 
            // btnBuscar
            // 
            btnBuscar.Font = new Font("Arial Unicode MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(968, 24);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(116, 33);
            btnBuscar.TabIndex = 10;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // CadastroTutores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1186, 631);
            Controls.Add(btnBuscar);
            Controls.Add(txtBusca);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Name = "CadastroTutores";
            Text = "TutorForm";
            WindowState = FormWindowState.Maximized;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtNum;
        private TextBox txtRua;
        private TextBox txtCpf;
        private TextBox txtNome;
        private TextBox txtCep;
        private Button btnLimpar;
        private Button btnExcluir;
        private Button btnAtualizar;
        private Button Cadastrar;
        private TextBox txtCidade;
        private DataGridView dataGridView1;
        private TextBox numTel2;
        private TextBox txtNumTel1;
        private TextBox txtEmail;
        private TextBox txtBairro;
        private TextBox txtBusca;
        private Button btnBuscar;
    }
}