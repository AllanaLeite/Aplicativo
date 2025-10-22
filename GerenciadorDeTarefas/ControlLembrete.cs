using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace aplicativo
{
    class ControlLembrete
    {
        // Variáveis que se conectam
        private Lembrete lembrete;
        private DAOLembrete dao;

        public ControlLembrete()
        {
            this.lembrete = new Lembrete(); // Conecta a classe modelo
        }// fim do construtor

        public ControlLembrete(string mensagem, string horaData, int codigoTarefa)
        {
            DAOLembrete dao = new DAOLembrete();
            dao.Inserir(mensagem, horaData, codigoTarefa);
        }

        public void Imprimir()
        {
            this.dao = new DAOLembrete();
            Console.WriteLine(this.dao.ConsultarTudo());
        }// fim do método

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOLembrete();
            Console.WriteLine("Informe o código do lembrete que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }// fim do método

        public void Atualizar()
        {
            this.dao = new DAOLembrete();

            Console.WriteLine("Informe o campo que deseja atualizar: " +
                              "\n1. Mensagem" +
                              "\n2. Data do Lembrete" +
                              "\n3. Código da Tarefa");
            int escolha = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Informe o código do lembrete:");
            int codigo = Convert.ToInt32(Console.ReadLine());

            switch (escolha)
            {
                case 1:
                    Console.WriteLine("Informe a nova mensagem:");
                    string mensagem = Console.ReadLine();
                    Console.WriteLine(this.dao.Atualizar(codigo, "mensagem", mensagem));
                    break;
                case 2:
                    Console.WriteLine("Informe a nova data (yyyy-mm-dd):");
                    DateTime data = Convert.ToDateTime(Console.ReadLine());
                    Console.WriteLine(this.dao.Atualizar(codigo, "dataLembrete", data));
                    break;
                case 3:
                    Console.WriteLine("Informe o novo código da tarefa:");
                    int tarefaCodigo = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(this.dao.Atualizar(codigo, "tarefaCodigo", tarefaCodigo));
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }// fim do atualizar

        public void Excluir()
        {
            this.dao = new DAOLembrete();

            Console.WriteLine("Informe o código do lembrete que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(this.dao.Deletar(codigo));
        }// fim do excluir
    }// fim da classe
}// fim do projeto
