using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace aplicativo
{
    class ControlUsuario
    {
        // Variáveis que se conectam
        private Usuario usuario;
        private DAOUsuario dao;

        public ControlUsuario()
        {
            this.usuario = new Usuario(); // Conecta as classes
        }// fim do construtor

        public ControlUsuario(string nome, string email, string senha)
        {
            this.dao = new DAOUsuario(); // Abre conexão com o BD
            dao.Inserir(nome, email, senha); // Insere o dado no banco
        }// fim do construtor

        public void Imprimir()
        {
            this.dao = new DAOUsuario();
            Console.WriteLine(this.dao.ConsultarTudo());
        }// fim do método

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOUsuario();
            Console.WriteLine("Informe o código que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }// fim do método

        public void Atualizar()
        {
            this.dao = new DAOUsuario();

            Console.WriteLine("Informe o campo que deseja atualizar: " +
                              "\n1. Nome" +
                              "\n2. Email" +
                              "\n3. Senha");
            int escolha = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Informe o código do usuário:");
            int codigo = Convert.ToInt32(Console.ReadLine());

            switch (escolha)
            {
                case 1:
                    Console.WriteLine("Informe o novo nome:");
                    string nome = Console.ReadLine();
                    Console.WriteLine(this.dao.Atualizar(codigo, "nome", nome));
                    break;
                case 2:
                    Console.WriteLine("Informe o novo email:");
                    string email = Console.ReadLine();
                    Console.WriteLine(this.dao.Atualizar(codigo, "email", email));
                    break;
                case 3:
                    Console.WriteLine("Informe a nova senha:");
                    string senha = Console.ReadLine();
                    Console.WriteLine(this.dao.Atualizar(codigo, "senha", senha));
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }// fim do atualizar

        public void Excluir()
        {
            this.dao = new DAOUsuario();

            Console.WriteLine("Informe o código que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(this.dao.Deletar(codigo));
        }// fim do excluir
    }// fim da classe
}// fim do projeto
