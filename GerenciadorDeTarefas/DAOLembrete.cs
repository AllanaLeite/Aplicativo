using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace aplicativo
{
    class DAOLembrete
    {
        public MySqlConnection conexao;
        public string dados, comando, msg;
        public int i, contador;
        public int[] codigo, tarefaCodigo;
        public DateTime[] dataHora;
        public string[] mensagem;
        public string[] descricao, data, hora;

        public DAOLembrete()
        {
            conexao = new MySqlConnection("server=localhost;DataBase=aplicativo;Uid=root;Password=;Convert Zero DateTime=True");
            try
            {
                conexao.Open();
            }
            catch (Exception erro)
            {
                MessageBox.Show($"Erro ao conectar!\n\n{erro}");
                conexao.Close();
            }
        }

        public void Inserir(string mensagem, string horaData, int codigoTarefa)
        {
            string sql = "insert into lembrete (mensagem, horaData, codigoTarefa) " +
                         "values (@mensagem, @horaData, @codigoTarefa)";
            MySqlCommand cmd = new MySqlCommand(sql, conexao);
            cmd.Parameters.AddWithValue("@mensagem", mensagem);
            cmd.Parameters.AddWithValue("@horaData", horaData);
            cmd.Parameters.AddWithValue("@codigoTarefa", codigoTarefa);

            conexao.Open();
            cmd.ExecuteNonQuery();
            conexao.Close();
        }


        public string ConsultarPorCodigo(int codigo)
        {
            try
            {
                string sql = "SELECT * FROM lembrete WHERE codigo = " + codigo;
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string resultado =
                        "Código: " + reader["codigo"].ToString() +
                        "\nMensagem: " + reader["mensagem"].ToString() +
                        "\nData/Hora: " + reader["data_hora"].ToString() +
                        "\nCódigo da Tarefa: " + reader["tarefaCodigo"].ToString();

                    reader.Close();
                    return resultado;
                }
                else
                {
                    reader.Close();
                    return "Nenhum lembrete encontrado com esse código.";
                }
            }
            catch (Exception ex)
            {
                return "Erro ao consultar lembrete: " + ex.Message;
            }
        }

        public void PreencherVetor()
        {
            string query = "select * from lembrete";
            codigo = new int[100];
            tarefaCodigo = new int[100];
            dataHora = new DateTime[100];
            mensagem = new string[100];

            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                tarefaCodigo[i] = 0;
                dataHora[i] = new DateTime();
                mensagem[i] = "";
            }

            MySqlCommand coletar = new MySqlCommand(query, conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();
            i = 0; contador = 0;

            while (leitura.Read())
            {
                codigo[i] = Convert.ToInt32(leitura["codigo"]);
                dataHora[i] = Convert.ToDateTime(leitura["data_hora"]);
                mensagem[i] = leitura["mensagem"] + "";
                tarefaCodigo[i] = Convert.ToInt32(leitura["tarefaCodigo"]);
                i++; contador++;
            }
            leitura.Close();
        }

        public string ConsultarTudo()
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                msg += $"\nCódigo: {codigo[i]} \nMensagem: {mensagem[i]} \nData/Hora: {dataHora[i]} \nCódigo da Tarefa: {tarefaCodigo[i]}\n";
            }
            return msg;
        }

        // Atualizar (corrige o erro)
        public string Atualizar(int codigo, string campo, object novoValor)
        {
            try
            {
                string valorFormatado;

                if (novoValor is DateTime data)
                    valorFormatado = $"'{((DateTime)novoValor).ToString("yyyy-MM-dd HH:mm:ss")}'";
                else
                    valorFormatado = $"'{novoValor}'";

                string query = $"update lembrete set {campo} = {valorFormatado} where codigo = {codigo}";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                sql.ExecuteNonQuery();
                return "Lembrete atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"Erro ao atualizar lembrete!\n\n{erro.Message}";
            }
        }

        public string ConsultarCodigo(int cod)
        {
            for (int i = 0; i < contador; i++)
            {
                if (codigo[i] == cod)
                {
                    return descricao[i];
                }
            }
            throw new Exception("Lembrete não encontrado!");
        }




        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from lembrete where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                sql.ExecuteNonQuery();
                return "Lembrete excluído!";
            }
            catch (Exception erro)
            {
                return $"Erro ao excluir!\n\n{erro}";
            }
        }
    }
}

