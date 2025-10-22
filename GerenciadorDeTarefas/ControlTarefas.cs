using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace aplicativo
{
    class ControlTarefa
    {
        // Variáveis que se conectam
        private Tarefa tarefa;
        private DAOTarefa dao;

        public ControlTarefa()
        {
            this.tarefa = new Tarefa(); // Conecta as classes
        }// fim do construtor

        public ControlTarefa(string titulo, string descricao, string prioridade, DateTime prazo, string status, int usuarioCodigo, int categoriaCodigo)
        {
            this.dao = new DAOTarefa(); // conexão
            dao.Inserir(titulo, descricao, prioridade, prazo, status, usuarioCodigo, categoriaCodigo); // inserir no banco
        }


        public void Imprimir()
        {
            this.dao = new DAOTarefa();
            Console.WriteLine(this.dao.ConsultarTudo());
        }// fim do método

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOTarefa();
            Console.WriteLine("Informe o código da tarefa que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }// fim do método

        public void Atualizar()
        {
            this.dao = new DAOTarefa();

            Console.WriteLine("Informe o campo que deseja atualizar: " +
                              "\n1. Título" +
                              "\n2. Descrição" +
                              "\n3. Prioridade" +
                              "\n4. Prazo" +
                              "\n5. Lembrete" +
                              "\n6. Status" +
                              "\n7. Código do Usuário");
            int escolha = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Informe o código da tarefa:");
            int codigo = Convert.ToInt32(Console.ReadLine());

            switch (escolha)
            {
                case 1:
                    Console.WriteLine("Novo título:");
                    string titulo = Console.ReadLine();
                    Console.WriteLine(this.dao.Atualizar(codigo, "titulo", titulo));
                    break;
                case 2:
                    Console.WriteLine("Nova descrição:");
                    string descricao = Console.ReadLine();
                    Console.WriteLine(this.dao.Atualizar(codigo, "descricao", descricao));
                    break;
                case 3:
                    Console.WriteLine("Nova prioridade:");
                    string prioridade = Console.ReadLine();
                    Console.WriteLine(this.dao.Atualizar(codigo, "prioridade", prioridade));
                    break;
                case 4:
                    Console.WriteLine("Novo prazo (yyyy-mm-dd):");
                    DateTime prazo = Convert.ToDateTime(Console.ReadLine());
                    Console.WriteLine(this.dao.Atualizar(codigo, "prazo", prazo));
                    break;
                case 5:
                    Console.WriteLine("Novo lembrete:");
                    string lembrete = Console.ReadLine();
                    Console.WriteLine(this.dao.Atualizar(codigo, "lembrete", lembrete));
                    break;
                case 6:
                    Console.WriteLine("Novo status (pendente/concluída/adiada):");
                    string status = Console.ReadLine();
                    Console.WriteLine(this.dao.Atualizar(codigo, "status", status));
                    break;
                case 7:
                    Console.WriteLine("Novo código de usuário:");
                    int usuarioCodigo = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(this.dao.Atualizar(codigo, "usuarioCodigo", usuarioCodigo));
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }// fim do atualizar



        public void Excluir()
        {
            this.dao = new DAOTarefa();

            Console.WriteLine("Informe o código da tarefa que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(this.dao.Deletar(codigo));
        }// fim do excluir
    }// fim da classe
}// fim do projeto
