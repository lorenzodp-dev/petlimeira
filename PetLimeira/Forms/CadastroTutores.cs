using Microsoft.EntityFrameworkCore;
using PetLimeira.Data;
using PetLimeira.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using PetLimeira.Services;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace PetLimeira.Forms
{
    public partial class CadastroTutores : Form
    {
        private int IdSelecionado;
        public CadastroTutores()
        {
            InitializeComponent();
            ListarTutores();

            btnAtualizar.Enabled = false;
            btnExcluir.Enabled = false;
        }

        private void ListarTutores(string Filtro = "")
        {
            var DataBase = new DataBaseContext();
            var Tutores = DataBase.Controller
                .Where(p => p.NameTutor.Contains(Filtro))
                .ToList();

            dataGridView1.DataSource = Tutores;
        }

        private void LimparCampos()
        {
            txtCpf.Clear();
            txtNome.Clear();
            txtNum.Clear();
            txtNumTel1.Clear();
            numTel2.Clear();
            txtCep.Clear();
            txtCidade.Clear();
            txtRua.Clear();
            txtBairro.Clear();
            txtEmail.Clear();
        }

        private void Cadastrar_Click(object sender, EventArgs e)
        {
            // Verifica se o form é válido

            if (!CamposValidos())
            {
                return;
            }

            // Se chegar aqui, entradas são válidas para gravar no banco

            var Banco = new DataBaseContext();

            // Instanciar objeto de Selecao

            var TutorObj = new Tutor()
            {
                NameTutor = txtNome.Text,
                Cpf = txtCpf.Text,
                Street = txtRua.Text,
                Neighborhood = txtBairro.Text,
                City = txtCidade.Text,
                Email = txtEmail.Text,
                Phone1 = txtNumTel1.Text,
                Phone2 = numTel2.Text,
                HouseNum = txtNum.Text,
                Cep = txtCep.Text,
                CreatedDate = DateTime.Now
            };

            // Adicionar objeto no BD
            Banco.Controller.Add(TutorObj);
            Banco.SaveChanges();
            Mensagem.Aviso("Dados gravados com sucesso!");

            // Atualizar dataGridView1

            ListarTutores();

            // Limpar campos de input

            LimparCampos();

        }

        // Método para validar campos do formulário

        private bool CamposValidos()
        {
            if (txtNome.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o nome!");
                txtNome.Focus();

                return false;
            }

            if (txtCpf.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o CPF!");
                txtCpf.Focus();

                return false;
            }

            if (txtCidade.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe a cidade!");
                txtCidade.Focus();

                return false;
            }

            if (txtNum.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o número da casa!");
                txtNum.Focus();

                return false;
            }

            if (txtNumTel1.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o telefone (campo 1)!");
                txtNumTel1.Focus();

                return false;
            }

            if (txtEmail.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o email!");
                txtEmail.Focus();

                return false;
            }

            if (txtCep.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o CEP!");
                txtCep.Focus();

                return false;
            }

            if (txtRua.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe a rua!");
                txtRua.Focus();

                return false;
            }

            if (txtBairro.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o bairro");
                txtBairro.Focus();

                return false;
            }

            return true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) // O array retornado é apenas dos dados; o cabeçalho fica com -1 no index
            {
                return;
            }

            // objTutor = toda linha de dataGridView1, de acordo com o index de rows de 'e' - definido nos parâmetros -
            // e trazendo os dados do objeto instanciado usado para a inserção de dados no dataGridView1 (DataBoundItem)
            // como outro objeto de Tutor
            var objTutor = dataGridView1.Rows[e.RowIndex].DataBoundItem as Tutor;

            if (objTutor == null)
            {
                return;
            }

            // Acionar Atualizar e Excluir 
            btnAtualizar.Enabled = true;
            btnExcluir.Enabled = true;

            // Desabilitar Cadastrar
            Cadastrar.Enabled = false;

            // Identificação
            IdSelecionado = objTutor.IdTutor;
            txtNome.Text = objTutor.NameTutor;
            txtCpf.Text = objTutor.Cpf;

            // Localização
            txtCidade.Text = objTutor.City;
            txtCep.Text = objTutor.Cep;
            txtBairro.Text = objTutor.Neighborhood;
            txtRua.Text = objTutor.Street;
            txtNum.Text = objTutor.HouseNum;

            // Contatos
            txtNumTel1.Text = objTutor.Phone1;
            numTel2.Text = objTutor.Phone2;
            txtEmail.Text = objTutor.Email;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();

            btnAtualizar.Enabled = false;
            btnExcluir.Enabled = false;

            Cadastrar.Enabled = true;


        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            //if (IdSelecionado == 0)
            //{
            //Mensagem.Aviso("Selecione um tutor para excluir!");
            //}

            var Pergunta = Mensagem.Confirmacao("Você realmente deseja excluir um tutor?");

            if (Pergunta != DialogResult.Yes)
            {
                return;
            }

            var Banco = new DataBaseContext();

            var objTutor = Banco.Controller.Find(IdSelecionado);

            if (objTutor == null)
            {
                return;
            }

            Banco.Controller.Remove(objTutor);
            Banco.SaveChanges();

            Mensagem.Aviso("Dados excluídos com sucesso!");
            ListarTutores();
            LimparCampos();

            Cadastrar.Enabled = true;
            btnAtualizar.Enabled = false;
            btnExcluir.Enabled = false;
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (IdSelecionado == 0)
            {
                return;
                Mensagem.Aviso("Selecione uma linha na tabela para modificar!");
            }

            if (!CamposValidos())
            {
                return;
            }

            var Banco = new DataBaseContext();

            var ObjTutor = Banco.Controller.Find(IdSelecionado);

            if (ObjTutor == null)
            {
                return;
            }

            ObjTutor.NameTutor = txtNome.Text;
            ObjTutor.Cep = txtCep.Text;
            ObjTutor.Cpf = txtCpf.Text;
            ObjTutor.Email = txtEmail.Text;
            ObjTutor.Street = txtRua.Text;
            ObjTutor.City = txtCidade.Text;
            ObjTutor.HouseNum = txtNum.Text;
            ObjTutor.Phone1 = txtNumTel1.Text;
            ObjTutor.Phone2 = numTel2.Text;
            ObjTutor.Neighborhood = txtBairro.Text;

            Banco.SaveChanges();
            Mensagem.Aviso("Seleção atualizada!");

            LimparCampos();

            ListarTutores();
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            ListarTutores(txtBusca.Text);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ListarTutores(txtBusca.Text);
        }
    }
}
