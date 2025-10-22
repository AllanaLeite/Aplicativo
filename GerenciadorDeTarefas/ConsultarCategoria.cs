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
    public partial class ConsultarCategoria : Form
    {
        ControlCategoria controle;
        DAOCategoria dao;
        public ConsultarCategoria()
        {
            InitializeComponent();

            controle = new ControlCategoria();
            dao = new DAOCategoria();

            // chamar todos os métodos na ordem
            ConfigurarGrid();   // estrutura do grid
            NomeDados();        // nomear colunas
            dao.PreencherVetor(); // preencher vetores com os dados do banco
            AdicionarDados();   // exibir os dados no DataGridView

        }

        public void AdicionarDados()
        {
            for (int i = 0; i < dao.QuantidadeDeDados(); i++)
            {
                dataGridView1.Rows.Add(dao.codigo[i], dao.descricao[i]);
            }
        }

        // método para configurar o grid
        public void ConfigurarGrid()
        {
            dataGridView1.AllowUserToAddRows = false;   // usuário não pode adicionar linhas
            dataGridView1.AllowUserToDeleteRows = false; // usuário não pode excluir
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnCount = 2; // apenas código e descrição
        }

        // método para nomear as colunas
        public void NomeDados()
        {
            dataGridView1.Columns[0].Name = "Código";
            dataGridView1.Columns[1].Name = "Descrição";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }// voltar

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
