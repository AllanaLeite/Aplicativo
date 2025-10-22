using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace aplicativo
{
    class ControlCategoria
    {
        // Variáveis que se conectam
        private Categoria categoria;
        private DAOCategoria dao;

        public ControlCategoria()
        {
            this.categoria = new Categoria(); // Conecta a classe modelo
        }// fim do construtor

        public ControlCategoria(string descricao)
        {
            this.dao = new DAOCategoria(); // Abre conexão com o BD
            dao.Inserir(descricao); // Insere o dado no banco
        }// fim do construtor

        public void Imprimir()
        {
            this.dao = new DAOCategoria();
            Console.WriteLine(this.dao.ConsultarTudo());
        }// fim do método

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOCategoria();
            Console.Write("Informe o código da categoria que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }


        public void Atualizar()
        {
            this.dao = new DAOCategoria();

            Console.WriteLine("Informe o campo que deseja atualizar: \n1. Nome");
            int escolha = Convert.ToInt32(Console.ReadLine());

            Console.Write("Informe o código da categoria: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            switch (escolha)
            {
                case 1:
                    Console.Write("Informe o novo nome da categoria: ");
                    string nome = Console.ReadLine();
                    Console.WriteLine(this.dao.Atualizar(codigo, "nome", nome));
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }


        public void Excluir()
        {
            this.dao = new DAOCategoria();

            Console.WriteLine("Informe o código que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(this.dao.Deletar(codigo));
        }// fim do excluir
    }// fim da classe
}// fim do projeto
