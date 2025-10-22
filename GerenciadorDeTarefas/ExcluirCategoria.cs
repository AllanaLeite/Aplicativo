using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace aplicativo
{
    public partial class ExcluirCategoria : Form
    {
        DAOCategoria dao;
        public ExcluirCategoria()
        {
            InitializeComponent();
            dao = new DAOCategoria();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }// excluir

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
