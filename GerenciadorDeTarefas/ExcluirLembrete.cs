using aplicativo;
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
    public partial class ExcluirLembrete : Form
    {
        DAOLembrete dao;
        public ExcluirLembrete()
        {
            InitializeComponent();
            dao = new DAOLembrete();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }// botão voltar

        private void button3_Click(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(textBox1.Text);
            MessageBox.Show(dao.Deletar(codigo));

        }// botão excluir

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }// codigo

        private void ExcluirLembrete_Load(object sender, EventArgs e)
        {

        }
    }
}
