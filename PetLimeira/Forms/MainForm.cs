using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;

namespace PetLimeira.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime dataHoraAgora = DateTime.Now;

            toolStripStatusLabel3.Text = dataHoraAgora.ToString();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Pedir confirmação
            DialogResult confirm = MessageBox.Show(
                "Deseja fechar a aplicação?",
                "Confirmação",
                MessageBoxButtons.OKCancel, // Confirmar ou cancelar
                MessageBoxIcon.Question); // Ícone do MessageBox

            if (confirm == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void youTubeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("explorer-exe", "https://youtu.be/Aq5WXmQQooo");
        }

        private void blocoDeNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("notepad.exe");
        }

        private void calendárioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("HxCalendarAppImm.exe");
        }

        private void tutoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroTutores cadastroTutores = new CadastroTutores();

            cadastroTutores.MdiParent = this;

            cadastroTutores.ControlBox = false;

            cadastroTutores.Show();
        }

        private void animaisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PetForm petForm = new PetForm();
            petForm.MdiParent = this;
            petForm.ControlBox = false;
            petForm.Show();
        }
    }
}