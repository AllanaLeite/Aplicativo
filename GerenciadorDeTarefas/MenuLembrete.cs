using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aplicativo
{
    public partial class MenuLembrete : Form
    {
        public MenuLembrete()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            ExcluirLembrete excluirLembrete = new ExcluirLembrete();
            excluirLembrete.ShowDialog();

        }// excluir

        private void button3_Click(object sender, EventArgs e)
        {
            AtualizarLembrete atualizarLembrete = new AtualizarLembrete();
            atualizarLembrete.ShowDialog();

        }// atualizar

        private void button2_Click(object sender, EventArgs e)
        {
            ConsultarLembrete consultarLembrete = new ConsultarLembrete();
            consultarLembrete.ShowDialog();

        }// consultar

        private void button1_Click(object sender, EventArgs e)
        {
            CadastrarLembrete cadastrarLembrete = new CadastrarLembrete();
            cadastrarLembrete.ShowDialog();

        }// cadastrar

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }// voltar

        private void MenuLembrete_Load(object sender, EventArgs e)
        {

        }
    }
}
