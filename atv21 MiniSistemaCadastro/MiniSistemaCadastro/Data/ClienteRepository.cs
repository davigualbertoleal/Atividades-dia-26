using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using MiniSistemaCadastro.Models;

namespace MiniSistemaCadastro.Data
{
    public class ClienteRepository
    {
        private string connectionString = "Server=localhost;Database=oficina_db;Uid=root;Pwd=;";

        // 1. Método para LISTAR os clientes (SELECT)
        public List<Cliente> ListarTodos()
        {
            List<Cliente> lista = new List<Cliente>();

            using (MySqlConnection conexao = new MySqlConnection(connectionString))
            {
                conexao.Open(); // Abre a porta para a base de dados
                string query = "SELECT Id, Nome, Telefone, Email FROM Clientes";

                using (MySqlCommand comando = new MySqlCommand(query, conexao))
                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Cliente c = new Cliente();
                        c.Id = Convert.ToInt32(reader["Id"]);
                        c.Nome = reader["Nome"].ToString();
                        c.Telefone = reader["Telefone"].ToString();
                        c.Email = reader["Email"].ToString();

                        lista.Add(c);
                    }
                }
            }
            return lista;
        }

        // 2. Método para INSERIR um novo cliente (INSERT)
        public void Inserir(Cliente cliente)
        {
            using (MySqlConnection conexao = new MySqlConnection(connectionString))
            {
                conexao.Open();
                // Usamos @ para evitar falhas de segurança (SQL Injection)
                string query = "INSERT INTO Clientes (Nome, Telefone, Email) VALUES (@Nome, @Telefone, @Email)";

                using (MySqlCommand comando = new MySqlCommand(query, conexao))
                {
                    comando.Parameters.AddWithValue("@Nome", cliente.Nome);
                    comando.Parameters.AddWithValue("@Telefone", cliente.Telefone);
                    comando.Parameters.AddWithValue("@Email", cliente.Email);

                    comando.ExecuteNonQuery(); // Executa o comando na base de dados
                }
            }
        }

        // 3. Método para EDITAR um cliente (UPDATE)
        public void Editar(Cliente cliente)
        {
            using (MySqlConnection conexao = new MySqlConnection(connectionString))
            {
                conexao.Open();
                string query = "UPDATE Clientes SET Nome=@Nome, Telefone=@Telefone, Email=@Email WHERE Id=@Id";

                using (MySqlCommand comando = new MySqlCommand(query, conexao))
                {
                    comando.Parameters.AddWithValue("@Id", cliente.Id);
                    comando.Parameters.AddWithValue("@Nome", cliente.Nome);
                    comando.Parameters.AddWithValue("@Telefone", cliente.Telefone);
                    comando.Parameters.AddWithValue("@Email", cliente.Email);

                    comando.ExecuteNonQuery();
                }
            }
        }

        // 4. Método para EXCLUIR um cliente (DELETE)
        public void Excluir(int id)
        {
            using (MySqlConnection conexao = new MySqlConnection(connectionString))
            {
                conexao.Open();
                string query = "DELETE FROM Clientes WHERE Id=@Id";

                using (MySqlCommand comando = new MySqlCommand(query, conexao))
                {
                    comando.Parameters.AddWithValue("@Id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}