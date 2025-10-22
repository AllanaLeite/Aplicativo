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
    public partial class MenuCategoria : Form
    {
        public MenuCategoria()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CadastrarCategoria cadastrarCategoria = new CadastrarCategoria();
            cadastrarCategoria.ShowDialog();

        }// cadastrar

        private void button2_Click(object sender, EventArgs e)
        {
            ConsultarCategoria consultarCategoria = new ConsultarCategoria();
            consultarCategoria.ShowDialog();

        }// consultar

        private void button3_Click(object sender, EventArgs e)
        {
            AtualizarCategoria atualizarCategoria = new AtualizarCategoria();
            atualizarCategoria.ShowDialog();
        }// atualizar

        private void button4_Click(object sender, EventArgs e)
        {
            ExcluirCategoria excluirCategoria = new ExcluirCategoria();
            excluirCategoria.ShowDialog();

        }// excluir

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }// voltar

        private void MenuCategoria_Load(object sender, EventArgs e)
        {

        }
    }
}
