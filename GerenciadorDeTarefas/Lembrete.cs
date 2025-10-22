using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aplicativo
{
    class Lembrete
    {
        // Declaração das variáveis
        private int codigo;
        private string mensagem;
        private DateTime dataHora;

        public Lembrete()
        {
            this.codigo = 0;
            this.mensagem = "";
            this.dataHora = DateTime.Now;
        }// fim do construtor padrão

        public Lembrete(int codigo, string mensagem, DateTime dataHora)
        {
            this.codigo = codigo;
            this.mensagem = mensagem;
            this.dataHora = dataHora;
        }// fim do construtor com parâmetros

        // Métodos GET e SET
        public int ModificarCodigo
        {
            get { return this.codigo; }
            set { this.codigo = value; }
        }

        public string ModificarMensagem
        {
            get { return this.mensagem; }
            set { this.mensagem = value; }
        }

        public DateTime ModificarDataHora
        {
            get { return this.dataHora; }
            set { this.dataHora = value; }
        }

        public string Imprimir()
        {
            return "\nCódigo: " + ModificarCodigo +
                   "\nMensagem: " + ModificarMensagem +
                   "\nData e Hora: " + ModificarDataHora.ToString("dd/MM/yyyy HH:mm");
        }
    }// fim da classe
}// fim do projeto
