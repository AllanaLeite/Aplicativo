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

namespace GerenciadorDeTarefas
{
    public partial class ConsultarTarefa : Form
    {
        ControlTarefa controle;
        DAOTarefa dao;
        public ConsultarTarefa()
        {
            InitializeComponent();

            controle = new ControlTarefa();
            dao = new DAOTarefa();
        

            // chamar todos os métodos na ordem
            ConfigurarGrid();     // estrutura do grid
            NomeDados();          // nomear colunas
            dao.PreencherVetor(); // preencher vetores com os dados do banco
                AdicionarDados();     // exibir os dados no DataGridView
        }

        // método para adicionar os dados na tabela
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
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnCount = 2; // código e descrição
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
    }
}
