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
    public partial class ExcluirTarefa : Form
    {
        DAOTarefa dao;
        public ExcluirTarefa()
        {
            InitializeComponent();
            dao = new DAOTarefa();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }// voltar

        private void button3_Click(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(textBox1.Text);
            MessageBox.Show(dao.Deletar(codigo));

        }// excluir

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }// codigo
    }
}
