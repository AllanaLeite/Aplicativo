using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aplicativo
{
    class Categoria
    {
        // Declaração das variáveis
        private int codigo;
        private string descricao;

        public Categoria()
        {
            this.codigo = 0;
            this.descricao = "";
        }// fim do construtor padrão

        public Categoria(int codigo, string descricao)
        {
            this.codigo = codigo;
            this.descricao = descricao;
        }// fim do construtor com parâmetros

        // Métodos GET e SET
        public int ModificarCodigo
        {
            get { return this.codigo; }
            set { this.codigo = value; }
        }

        public string ModificarDescricao
        {
            get { return this.descricao; }
            set { this.descricao = value; }
        }

        // Método para imprimir
        public string Imprimir()
        {
            return "\nCódigo: " + ModificarCodigo +
                   "\nDescrição: " + ModificarDescricao;
        }
    }// fim da classe
}// fim do projeto

