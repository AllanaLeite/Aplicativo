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
    public partial class ConsultarLembrete : Form
    {
        ControlLembrete controle;
        DAOLembrete dao;
        public ConsultarLembrete()
        {
            InitializeComponent();
            controle = new ControlLembrete();
            dao = new DAOLembrete();
        }


        public ConsultarLembrete()
        {
            InitializeComponent();

            controle = new ControlLembrete();
            dao = new DAOLembrete();

            // chamar todos os métodos na ordem
            ConfigurarGrid();  // estrutura do grid
            NomearColunas();     // nomear as colunas
            dao.PreencherVetor(); // carregar os dados do banco
            AdicionarDados();    // exibir os dados no grid
        }

        // método para adicionar os dados ao DataGridView
        public void AdicionarDados()
        {
            for (int i = 0; i < dao.QuantidadeDeDados(); i++)
            {
                dataGridView1.Rows.Add(
                    dao.codigo[i],
                    dao.descricao[i],
                    dao.data[i],
                    dao.hora[i]
                );
            }
        }

        // método para configurar o grid
        public void ConfigurarGrid()
        {
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnCount = 5; // código, título, descrição, data e hora
        }

        // método para nomear as colunas
        public void NomearColunas()
        {
            dataGridView1.Columns[0].Name = "Código";
            dataGridView1.Columns[2].Name = "Descrição";
            dataGridView1.Columns[3].Name = "Data";
            dataGridView1.Columns[4].Name = "Hora";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }// voltar

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }// grid

        private void ConsultarLembrete_Load(object sender, EventArgs e)
        {

        }
    }
}
