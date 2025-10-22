using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace aplicativo
{
    class DAOCategoria
    {
        public MySqlConnection conexao;
        public string dados, comando, msg;
        public int i, contador;
        public int[] codigo;
        public string[] descricao;

        public DAOCategoria()
        {
            conexao = new MySqlConnection("server=localhost;DataBase=aplicativo;Uid=root;Password=;");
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

        public void CadastrarCategoria(string descricao)
        {
            try
            {
                conexao.Open();
                comando = "insert into categoria (descricao) values (@descricao)";
                MySqlCommand cmd = new MySqlCommand(comando, conexao);
                cmd.Parameters.AddWithValue("@descricao", descricao);
                cmd.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar categoria: " + ex.Message);
            }
        }


        public string ConsultarPorCodigo(int codigo)
        {
            try
            {
                // Simulação da consulta
                return "Consulta realizada com sucesso para a categoria de código: " + codigo;

                string sql = "SELECT * FROM categoria WHERE codigo = " + codigo;
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return "Código: " + reader["codigo"].ToString() +
                           "\nNome: " + reader["nome"].ToString();
                }
                else
                {
                    return "Nenhuma categoria encontrada com esse código.";
                }
                
            }
            catch (Exception ex)
            {
                return "Erro ao consultar categoria: " + ex.Message;
            }
        }


        public void PreencherVetor()
        {
            comando = "select * from categoria";
            contador = 0;

            try
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand(comando, conexao);
                MySqlDataReader leitor = cmd.ExecuteReader();

                while (leitor.Read())
                {
                    contador++;
                }

                codigo = new int[contador];
                descricao = new string[contador];

                leitor.Close();

                // segunda leitura
                MySqlCommand cmd2 = new MySqlCommand(comando, conexao);
                MySqlDataReader leitor2 = cmd2.ExecuteReader();
                i = 0;
                while (leitor2.Read())
                {
                    codigo[i] = Convert.ToInt32(leitor2["codigo"].ToString());
                    descricao[i] = leitor2["descricao"].ToString();
                    i++;
                }

                leitor2.Close();
                conexao.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao consultar categorias: " + ex.Message);
            }
        }

        public int QuantidadeDeDados()
        {
            return contador;
        }
    


        public string ConsultarTudo()
                {
                    PreencherVetor();
                    msg = "";
                    for (i = 0; i < contador; i++)
                    {
                        msg += $"\nCódigo: {codigo[i]} \nDescrição: {descricao[i]}";
                    }
                    return msg;
                }


        public void Atualizar(int codigo, string campo, object novoValor)
        {
            string valorFormatado = (novoValor is string) ? $"'{novoValor}'" : novoValor.ToString();
            comando = $"update categoria set {campo} = {valorFormatado} where codigo = {codigo}";

            try
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand(comando, conexao);
                cmd.ExecuteNonQuery();
                conexao.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar categoria: " + ex.Message);
            }
        }


        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from categoria where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                sql.ExecuteNonQuery();
                return "Categoria excluída!";
            }
            catch (Exception erro)
            {
                return $"Erro ao excluir!\n\n{erro}";
            }
        }

        public string ConsultarDescricao(int codigo)
        {
            string descricao = "";
            comando = "select descricao from categoria where codigo = " + codigo;

            try
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand(comando, conexao);
                MySqlDataReader leitor = cmd.ExecuteReader();

                if (leitor.Read())
                {
                    descricao = leitor["descricao"].ToString();
                }

                leitor.Close();
                conexao.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao consultar categoria: " + ex.Message);
            }

            return descricao;
        }

    }



}
