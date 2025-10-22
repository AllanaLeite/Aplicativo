using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aplicativo
{
    class Usuario
    {
        // Declaração das variáveis
        private int codigo;
        private string nome;
        private string email;
        private string senha;

        public Usuario()
        {
            this.codigo = 0;
            this.nome = "";
            this.email = "";
            this.senha = "";
        }// fim do construtor padrão

        public Usuario(int codigo, string nome, string email, string senha)
        {
            this.codigo = codigo;
            this.nome = nome;
            this.email = email;
            this.senha = senha;
        }// fim do construtor com parâmetros

        // Métodos GET e SET
        public int ModificarCodigo
        {
            get { return this.codigo; }
            set { this.codigo = value; }
        }

        public string ModificarNome
        {
            get { return this.nome; }
            set { this.nome = value; }
        }

        public string ModificarEmail
        {
            get { return this.email; }
            set { this.email = value; }
        }

        public string ModificarSenha
        {
            get { return this.senha; }
            set { this.senha = value; }
        }

        public string Imprimir()
        {
            return "\nCódigo: " + ModificarCodigo +
                   "\nNome: " + ModificarNome +
                   "\nEmail: " + ModificarEmail;
        }
    }// fim da classe
}// fim do projeto
