using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace aplicativo
{
    class DAOTarefa
    {
        public MySqlConnection conexao;
        public string dados, comando, msg;
        public int i, contador;
        public int[] codigo, usuarioCodigo, categoriaCodigo;
        public string[] titulo, descricao, prioridade, status;
        public DateTime[] prazo;
        public int pos;

        public DAOTarefa()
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

        public void Inserir(string titulo, string descricao, string prioridade, DateTime prazo, string status, int usuarioCodigo, int categoriaCodigo)
        {
            try
            {
                MySqlParameter parameter = new MySqlParameter();
                parameter.ParameterName = "@Date";
                parameter.MySqlDbType = MySqlDbType.Date;
                parameter.Value = $"{prazo.Year}-{prazo.Month}-{prazo.Day}";

                dados = $"('', '{titulo}', '{descricao}', '{prioridade}', '{parameter.Value}', '{status}', '{usuarioCodigo}', '{categoriaCodigo}')";
                comando = $"insert into tarefa(codigo, titulo, descricao, prioridade, prazo, status, usuarioCodigo, categoriaCodigo) values{dados}";
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                sql.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                MessageBox.Show($"Erro ao inserir tarefa!\n\n{erro}");
            }
        }

        public int QuantidadeDeDados()
        {
            return contador;
        }

        public void PreencherVetor()
        {
            string query = "select * from tarefa";
            codigo = new int[100];
            titulo = new string[100];
            descricao = new string[100];
            prioridade = new string[100];
            prazo = new DateTime[100];
            status = new string[100];
            usuarioCodigo = new int[100];
            categoriaCodigo = new int[100];

            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                titulo[i] = "";
                descricao[i] = "";
                prioridade[i] = "";
                prazo[i] = new DateTime();
                status[i] = "";
                usuarioCodigo[i] = 0;
                categoriaCodigo[i] = 0;
            }

            MySqlCommand coletar = new MySqlCommand(query, conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();
            i = 0; contador = 0;

            while (leitura.Read())
            {
                codigo[i] = Convert.ToInt32(leitura["codigo"]);
                titulo[i] = leitura["titulo"] + "";
                descricao[i] = leitura["descricao"] + "";
                prioridade[i] = leitura["prioridade"] + "";
                prazo[i] = Convert.ToDateTime(leitura["prazo"]);
                status[i] = leitura["status"] + "";
                usuarioCodigo[i] = Convert.ToInt32(leitura["usuarioCodigo"]);
                categoriaCodigo[i] = Convert.ToInt32(leitura["categoriaCodigo"]);
                i++; contador++;
            }
            leitura.Close();
        }

        public string ConsultarPorCodigo(int codigo)
        {
            try
            {
                // Simulação da consulta
                return "Consulta realizada com sucesso para a tarefa de código: " + codigo;

                string sql = "SELECT * FROM tarefa WHERE codigo = " + codigo;
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return "Código: " + reader["codigo"].ToString() +
                           "\nTítulo: " + reader["titulo"].ToString() +
                           "\nDescrição: " + reader["descricao"].ToString() +
                           "\nPrioridade: " + reader["prioridade"].ToString() +
                           "\nPrazo: " + reader["prazo"].ToString();
                }
                else
                {
                    return "Nenhuma tarefa encontrada com esse código.";
                }
               
            }
            catch (Exception ex)
            {
                return "Erro ao consultar tarefa: " + ex.Message;
            }
        }

        // método para atualizar um campo da tarefa
        public void Atualizar(int codigo, string campo, string novoValor)
        {
            for (int i = 0; i < pos; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    if (campo == "descricao")
                    {
                        this.descricao[i] = novoValor;
                    }
                    return;
                }
            }
            throw new Exception("Tarefa não encontrada!");
        }

        // método para consultar descrição pelo código
        public string ConsultarDescricao(int codigo)
        {
            for (int i = 0; i < pos; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    return descricao[i];
                }
            }
            throw new Exception("Tarefa não encontrada!");
        }

        public string ConsultarTudo()
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                msg += $"\nCódigo: {codigo[i]} \nTítulo: {titulo[i]} \nPrioridade: {prioridade[i]} \nPrazo: {prazo[i]} \nStatus: {status[i]}";
            }
            return msg;
        }

        public string Atualizar(int codigo, string campo, object novoValor)
        {
            string retorno = "";
            try
            {
                conexao.Open();

                string sql = $"update tarefa set {campo} = @valor where codigo = @codigo";
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                cmd.Parameters.AddWithValue("@valor", novoValor);
                cmd.Parameters.AddWithValue("@codigo", codigo);

                int linhasAfetadas = cmd.ExecuteNonQuery();

                if (linhasAfetadas > 0)
                {
                    retorno = "Tarefa atualizada com sucesso!";
                }
                else
                {
                    retorno = "Nenhuma tarefa encontrada com esse código.";
                }
            }
            catch (Exception ex)
            {
                retorno = "Erro ao atualizar tarefa: " + ex.Message;
            }
            finally
            {
                conexao.Close();
            }
            return retorno;
        }

        public class ControlTarefa
        {
            public void InserirTarefa(string titulo, string descricao, string prioridade, DateTime prazo, string status, int usuarioCodigo, int categoriaCodigo)
            {
                DAOTarefa dao = new DAOTarefa();
                dao.Inserir(titulo, descricao, prioridade, prazo, status, usuarioCodigo, categoriaCodigo);
            }
        }




        public string AtualizarStatus(int codigo, string novoStatus)
        {
            try
            {
                string query = $"update tarefa set status = '{novoStatus}' where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                sql.ExecuteNonQuery();
                return "Tarefa atualizada com sucesso!";
            }
            catch (Exception erro)
            {
                return $"Erro ao atualizar!\n\n{erro}";
            }
        }

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from tarefa where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                sql.ExecuteNonQuery();
                return "Tarefa excluída!";
            }
            catch (Exception erro)
            {
                return $"Erro ao excluir!\n\n{erro}";
            }
        }
    }
}
