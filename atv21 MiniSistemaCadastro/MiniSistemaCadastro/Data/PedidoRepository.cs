using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using MiniSistemaCadastro.Models;

namespace MiniSistemaCadastro.Data
{
    public class PedidoRepository
    {
        // Mesma conexão do Cliente
        private string connectionString = "Server=localhost;Database=oficina_db;Uid=root;Pwd=;";

        // 1. Método para LISTAR os pedidos com o nome do cliente (o famoso JOIN)
        public List<Pedido> ListarTodos()
        {
            List<Pedido> lista = new List<Pedido>();

            using (MySqlConnection conexao = new MySqlConnection(connectionString))
            {
                conexao.Open();

                // Aqui está o JOIN exigido pelo professor!
                string query = @"SELECT p.Id, p.IdCliente, p.Data, p.ValorTotal, c.Nome AS NomeCliente 
                                 FROM Pedidos p 
                                 INNER JOIN Clientes c ON p.IdCliente = c.Id";

                using (MySqlCommand comando = new MySqlCommand(query, conexao))
                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Pedido p = new Pedido();
                        p.Id = Convert.ToInt32(reader["Id"]);
                        p.IdCliente = Convert.ToInt32(reader["IdCliente"]);
                        p.Data = Convert.ToDateTime(reader["Data"]);
                        p.ValorTotal = Convert.ToDecimal(reader["ValorTotal"]);
                        p.NomeCliente = reader["NomeCliente"].ToString(); // Pegando o nome do banco

                        lista.Add(p);
                    }
                }
            }
            return lista;
        }

        // 2. Método para INSERIR um novo pedido
        public void Inserir(Pedido pedido)
        {
            using (MySqlConnection conexao = new MySqlConnection(connectionString))
            {
                conexao.Open();
                string query = "INSERT INTO Pedidos (IdCliente, Data, ValorTotal) VALUES (@IdCliente, @Data, @ValorTotal)";

                using (MySqlCommand comando = new MySqlCommand(query, conexao))
                {
                    comando.Parameters.AddWithValue("@IdCliente", pedido.IdCliente);
                    comando.Parameters.AddWithValue("@Data", pedido.Data);
                    comando.Parameters.AddWithValue("@ValorTotal", pedido.ValorTotal);

                    comando.ExecuteNonQuery();
                }
            }
        }

        // 3. Método para EXCLUIR um pedido
        public void Excluir(int id)
        {
            using (MySqlConnection conexao = new MySqlConnection(connectionString))
            {
                conexao.Open();
                string query = "DELETE FROM Pedidos WHERE Id=@Id";

                using (MySqlCommand comando = new MySqlCommand(query, conexao))
                {
                    comando.Parameters.AddWithValue("@Id", id);
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}