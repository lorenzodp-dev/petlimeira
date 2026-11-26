using PetLimeira.Data;
using PetLimeira.Models;
using PetLimeira.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetLimeira.Forms
{
    public partial class PetForm : Form
    {
        public PetForm()
        {
            InitializeComponent();

            CarregarComboBoxSexo();
            CarregarComboBoxTutores();
            CarregarGrid();
        }
        public bool ValidarCamposPet()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                Mensagem.Aviso("Por favor, preencha o campo Nome.");
                txtNome.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEspecie.Text))
            {
                Mensagem.Aviso("Por favor, preencha o campo Espécie.");
                txtEspecie.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRaca.Text))
            {
                Mensagem.Aviso("Por favor, preencha o campo Raça.");
                txtRaca.Focus();
                return false;
            }

            if (numPeso.Value <= 0)
            {
                Mensagem.Aviso("O peso deve ser superior a zero.");
                numPeso.Focus();
                return false;
            }

            if (cmbSexo.SelectedIndex == -1)
            {
                Mensagem.Aviso("Por favor, selecione o sexo do pet.");
                cmbSexo.Focus();
                return false;
            }

            if (cmbTutor.SelectedIndex == -1)
            {
                Mensagem.Aviso("Por favor, selecione o tutor responsável.");
                cmbTutor.Focus();
                return false;
            }

            return true;
        }

        public void CarregarGrid()
        {
            try
            {
                dataGridView1.DataSource = PetServices.ListarPets();
            }
            catch (Exception ex)
            {
                Mensagem.Aviso("Erro ao carregar os dados: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Valida os campos primeiro
            if (!ValidarCamposPet())
            {
                return;
            }

            try
            {
                // 2. Instancia e preenche o objeto Pet com os dados dos inputs
                Pet pet = new Pet
                {
                    Nome = txtNome.Text,
                    Especie = txtEspecie.Text,
                    Raca = txtRaca.Text,
                    PesoKg = numPeso.Value,
                    Sexo = (SexoPet?)cmbSexo.SelectedValue,
                    IdTutor = (int)cmbTutor.SelectedValue, // Ajusta conforme o teu mapeamento do combo
                    DataNascimento = dtpNasc.Value,
                    IsCastrated = cbIsCastrated.Checked // Usando o teu CheckBox booleano!
                };

                // 3. Envia o objeto para o método estático do serviço salvar
                PetServices.InserirPet(pet);

                Mensagem.Aviso("Pet registado com sucesso!");

                // 4. Atualiza o DataGridView para mostrar o novo pet na tabela
                CarregarGrid();
            }
            catch (Exception ex)
            {
                Mensagem.Aviso("Erro ao guardar o pet: " + ex.Message);
            }
        }

        public void CarregarComboBoxTutores()
        {
            using var banco = new DataBaseContext();

            cmbTutor.DataSource = banco.Controller.ToList();

            cmbTutor.DisplayMember = "NameTutor";
            cmbTutor.ValueMember = "IdTutor";
            cmbTutor.SelectedIndex = -1;
        }

        public void CarregarComboBoxSexo()
        {
            // Preenche o ComboBox com os valores M e F do Enum SexoPet
            cmbSexo.DataSource = Enum.GetValues(typeof(SexoPet));
            cmbSexo.SelectedIndex = -1; // Começa sem nada selecionado
        }
    }
}
