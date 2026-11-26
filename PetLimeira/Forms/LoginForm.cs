using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using PetLimeira.Data;
using PetLimeira.Models;
using PetLimeira.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace PetLimeira.Forms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o seu usuário!");
                txtLogin.Focus();
                return;
            }
            if (txtPass.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe a sua senha!");
                txtPass.Focus();
                return;
            }

            var Banco = new DataBaseContext();

            var Usuario = Banco.ControllerUsuario.FirstOrDefault(User =>
                User.User == txtLogin.Text.Trim()
                );

            // O código acima irá retornar um objeto usuário do banco.
            // Com isso poderemos usar usuario.id, usuario.login e usuario.senha
            // Na comparação abaixo, chamo o método verificar e passo como parâmetro
            // a senha digitada e a senha retornada do banco.

            if (Usuario == null || !Hasher.Verify(txtPass.Text, Usuario.Password)) // Se Hasher.Verify retornar NULL
            {
                Mensagem.Aviso("Usuário não encontrado ou senha incorreta. Verifique!");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                txtPass.PasswordChar = '*';
            }
            else
            {
                txtPass.PasswordChar = '\0';
            }
            // txtPass.PasswordChar = !checkBox1.Checked ? '*' : '\0';
        }

        //private void CriarHashParaOBanco()
        //{
        //    var minhaHash = HashSenha.GerarSenhaHash("Oct@vius123");

        //    var Banco = new BancoContext();
        //    var admin = new Usuario
        //    {
        //        Login = "oct",
        //        Senha = minhaHash
        //    };
        //    Banco.ControllerUsuario.Add(admin);
        //    Banco.SaveChanges();
        //}
    }
}
