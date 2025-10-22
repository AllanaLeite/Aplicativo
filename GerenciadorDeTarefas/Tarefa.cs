using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aplicativo
{
    class Tarefa
    {
        // Declaração das variáveis
        private int codigo;
        private string titulo;
        private string descricao;
        private string prioridade;
        private DateTime prazo;
        private bool concluida;

        public Tarefa()
        {
            this.codigo = 0;
            this.titulo = "";
            this.descricao = "";
            this.prioridade = "";
            this.prazo = DateTime.Now;
            this.concluida = false;
        }// fim do construtor padrão

        public Tarefa(int codigo, string titulo, string descricao, string prioridade, DateTime prazo, bool concluida)
        {
            this.codigo = codigo;
            this.titulo = titulo;
            this.descricao = descricao;
            this.prioridade = prioridade;
            this.prazo = prazo;
            this.concluida = concluida;
        }// fim do construtor com parâmetros

        // Métodos GET e SET
        public int ModificarCodigo
        {
            get { return this.codigo; }
            set { this.codigo = value; }
        }

        public string ModificarTitulo
        {
            get { return this.titulo; }
            set { this.titulo = value; }
        }

        public string ModificarDescricao
        {
            get { return this.descricao; }
            set { this.descricao = value; }
        }

        public string ModificarPrioridade
        {
            get { return this.prioridade; }
            set { this.prioridade = value; }
        }

        public DateTime ModificarPrazo
        {
            get { return this.prazo; }
            set { this.prazo = value; }
        }

        public bool ModificarConcluida
        {
            get { return this.concluida; }
            set { this.concluida = value; }
        }

        public string Imprimir()
        {
            return "\nCódigo: " + ModificarCodigo +
                   "\nTítulo: " + ModificarTitulo +
                   "\nDescrição: " + ModificarDescricao +
                   "\nPrioridade: " + ModificarPrioridade +
                   "\nPrazo: " + ModificarPrazo.ToShortDateString() +
                   "\nConcluída: " + (ModificarConcluida ? "Sim" : "Não");
        }
    }// fim da classe
}// fim do projeto

