using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing; // Para posicionar os botões
using MiniSistemaCadastro.Models;
using MiniSistemaCadastro.Data;

namespace MiniSistemaCadastro.UI
{
    public partial class Form1 : Form
    {
        private TextBox txtNome;
        private TextBox txtTelefone;
        private TextBox txtEmail;
        private Button btnSalvar;
        private Button btnExcluir;
        private Button btnLimpar;
        private DataGridView dgvClientes;

        private ClienteRepository repo = new ClienteRepository();

        public Form1()
        {
            // Isso aqui vai desenhar a tela via código, sem precisar do mouse!
            MontarTelaManual();
            AtualizarGrid();
        }

        private void MontarTelaManual()
        {
            this.Text = "Cadastro de Clientes - Oficina";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Criando Labels e TextBoxes
            Label lblNome = new Label { Text = "Nome:", Top = 20, Left = 20, Width = 50 };
            txtNome = new TextBox { Top = 20, Left = 80, Width = 250 };

            Label lblTelefone = new Label { Text = "Fone:", Top = 50, Left = 20, Width = 50 };
            txtTelefone = new TextBox { Top = 50, Left = 80, Width = 250 };

            Label lblEmail = new Label { Text = "Email:", Top = 80, Left = 20, Width = 50 };
            txtEmail = new TextBox { Top = 80, Left = 80, Width = 250 };

            // Criando Botões
            btnSalvar = new Button { Text = "Salvar", Top = 120, Left = 80, Width = 70 };
            btnExcluir = new Button { Text = "Excluir", Top = 120, Left = 160, Width = 70 };
            btnLimpar = new Button { Text = "Limpar", Top = 120, Left = 240, Width = 70 };

            // Criando a Tabela (DataGridView)
            dgvClientes = new DataGridView
            {
                Top = 160,
                Left = 20,
                Width = 440,
                Height = 250,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true
            };

            // Adicionando tudo no formulário
            this.Controls.Add(lblNome); this.Controls.Add(txtNome);
            this.Controls.Add(lblTelefone); this.Controls.Add(txtTelefone);
            this.Controls.Add(lblEmail); this.Controls.Add(txtEmail);
            this.Controls.Add(btnSalvar); this.Controls.Add(btnExcluir); this.Controls.Add(btnLimpar);
            this.Controls.Add(dgvClientes);

            // Ligando os cliques aos códigos
            btnSalvar.Click += btnSalvar_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnLimpar.Click += btnLimpar_Click;
        }

        private void AtualizarGrid()
        {
            try
            {
                dgvClientes.DataSource = null;
                dgvClientes.DataSource = repo.ListarTodos();
            }
            catch { /* Ignora erro se o banco não estiver pronto ainda */ }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var c = new Cliente { Nome = txtNome.Text, Telefone = txtTelefone.Text, Email = txtEmail.Text };
            if (string.IsNullOrWhiteSpace(c.Nome) || !c.Email.Contains("@"))
            {
                MessageBox.Show("Preencha Nome e um Email válido!");
                return;
            }
            repo.Inserir(c);
            MessageBox.Show("Cliente salvo!");
            LimparCampos();
            AtualizarGrid();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["Id"].Value);
                repo.Excluir(id);
                AtualizarGrid();
                MessageBox.Show("Removido!");
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e) => LimparCampos();

        private void LimparCampos()
        {
            txtNome.Clear(); txtTelefone.Clear(); txtEmail.Clear(); txtNome.Focus();
        }
    }
}