using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace aplicativo
{
    class DAOUsuario
    {
        public MySqlConnection conexao;
        public string dados, comando, msg;
        public int i, contador;
        public int[] codigo;
        public string[] nome;
        public string[] email;
        public string[] senha;

        public DAOUsuario()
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

        public void Inserir(string nome, string email, string senha)
        {
            try
            {
                dados = $"('', '{nome}', '{email}', '{senha}')";
                comando = $"insert into usuario(codigo, nome, email, senha) values{dados}";
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                sql.ExecuteNonQuery();
            }
            catch (Exception erro)
            {
                MessageBox.Show($"Erro ao inserir usuário!\n\n{erro}");
            }
        }

        public string ConsultarPorCodigo(int codigo)
        {
            try
            {
                // Simulação da consulta
                return "Consulta realizada com sucesso para o usuário de código: " + codigo;

               
                string sql = "SELECT * FROM usuario WHERE codigo = " + codigo;
                MySqlCommand cmd = new MySqlCommand(sql, conexao);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return "Código: " + reader["codigo"].ToString() +
                           "\nNome: " + reader["nome"].ToString() +
                           "\nEmail: " + reader["email"].ToString();
                }
                else
                {
                    return "Nenhum usuário encontrado com esse código.";
                }
               
            }
            catch (Exception ex)
            {
                return "Erro ao consultar usuário: " + ex.Message;
            }
        }

        public void PreencherVetor()
        {
            string query = "select * from usuario";
            codigo = new int[100];
            nome = new string[100];
            email = new string[100];
            senha = new string[100];

            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                nome[i] = "";
                email[i] = "";
                senha[i] = "";
            }

            MySqlCommand coletar = new MySqlCommand(query, conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();
            i = 0; contador = 0;

            while (leitura.Read())
            {
                codigo[i] = Convert.ToInt32(leitura["codigo"]);
                nome[i] = leitura["nome"] + "";
                email[i] = leitura["email"] + "";
                senha[i] = leitura["senha"] + "";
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
                msg += $"\nCódigo: {codigo[i]} \nNome: {nome[i]} \nEmail: {email[i]}";
            }
            return msg;
        }

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update usuario set {campo} = '{novoDado}' where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                sql.ExecuteNonQuery();
                return "Usuário atualizado com sucesso!";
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
                string query = $"delete from usuario where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                sql.ExecuteNonQuery();
                return "Usuário excluído com sucesso!";
            }
            catch (Exception erro)
            {
                return $"Erro ao excluir!\n\n{erro}";
            }
        }
    }
}
