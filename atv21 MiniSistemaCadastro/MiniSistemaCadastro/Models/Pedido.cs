using System;

namespace MiniSistemaCadastro.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int IdCliente { get; set; }
        public DateTime Data { get; set; }
        public decimal ValorTotal { get; set; }
        public string NomeCliente { get; set; }
    }
}