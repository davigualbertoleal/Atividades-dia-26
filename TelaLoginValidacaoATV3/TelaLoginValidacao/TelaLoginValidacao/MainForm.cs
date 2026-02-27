/*
    Programa: Form login
    Descrição: tela de login com lista de usuários (POO)
    Aluno: Davi Gualberto Leal, pablo miguel
    Instrutor(es): Claudio Iwakami
    Data: 25/02/2026
    Versão: 2.0 (Com Lista)
*/

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TelaLoginValidacao
{
    public partial class MainForm : Form
    {
        // Lista que substitui as credenciais hardcoded
        private List<Usuario> usuarios = new List<Usuario>();
        private int contadorTentativas = 0;

        public MainForm()
        {
            InitializeComponent();
            PrepararSistema();
        }

        private void PrepararSistema()
        {
            this.Text = "Login (POO + Lista)";
            
            // Popula a lista de usuários simulando um banco de dados
            usuarios.Add(new Usuario("admin", "1234", "Administrador"));
            usuarios.Add(new Usuario("aluno", "senai", "Aluno"));
            usuarios.Add(new Usuario("prof", "ctti", "Professor"));

            lblMensagem.Text = "";
            txtSenha.UseSystemPasswordChar = true;
        }

        private void BtnEntrarClick(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string senha = txtSenha.Text;

            // Validações básicas de preenchimento
            if (string.IsNullOrEmpty(usuario)) 
            {
                lblMensagem.ForeColor = Color.DarkRed;
                lblMensagem.Text = "Digite o nome de usuário.";
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrEmpty(senha)) 
            {
                lblMensagem.ForeColor = Color.DarkRed;
                lblMensagem.Text = "Digite a senha.";
                txtSenha.Focus();
                return;
            }

            if (senha.Length < 4)
            {
                lblMensagem.ForeColor = Color.DarkRed;
                lblMensagem.Text = "Senha muito curta (mínimo 4 caracteres).";
                txtSenha.Focus();
                return;
            }

            // Busca o usuário na lista
            Usuario u = BuscarUsuario(usuario, senha);

            if (u != null) 
            {
                lblMensagem.ForeColor = Color.Green;
                lblMensagem.Text = "✅ Acesso Autorizado!";
                MessageBox.Show("Bem-vindo! Perfil: " + u.Perfil, "Sucesso");
                contadorTentativas = 0; 
            }
            else 
            {
                contadorTentativas++;
                lblMensagem.ForeColor = Color.Red;
                lblMensagem.Text = "❌ Usuário ou senha incorretos! Tentativas: " + contadorTentativas;

                if (contadorTentativas >= 3) 
                {
                    lblMensagem.Text = "⛔ ACESSO BLOQUEADO!";
                    btnEntrar.Enabled = false; 
                    txtUsuario.Enabled = false;
                    txtSenha.Enabled = false;
                    MessageBox.Show("Limite de tentativas excedido!", "Segurança");
                }
            }
        }

        // Função que percorre a lista para validar o login
        private Usuario BuscarUsuario(string login, string senha)
        {
            for (int i = 0; i < usuarios.Count; i++)
            {
                // Verifica login e a senha exata
                if (usuarios[i].Login.Equals(login, StringComparison.OrdinalIgnoreCase) && 
                    usuarios[i].Senha == senha)
                {
                    return usuarios[i];
                }
            }
            return null; // Retorna null se não achar ninguém
        }

        private void BtnLimparClick(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtSenha.Clear();
            lblMensagem.Text = "Campos limpos.";
            lblMensagem.ForeColor = Color.Gray;
            
            // Desbloqueia a tela caso estivesse bloqueada
            btnEntrar.Enabled = true;
            txtUsuario.Enabled = true;
            txtSenha.Enabled = true;
            contadorTentativas = 0;
            
            txtUsuario.Focus();
        }

        private void BtnSairClick(object sender, EventArgs e)
        {
            var resp = MessageBox.Show("Deseja sair?", "Confirmação",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resp == DialogResult.Yes)
                this.Close();
        }

        private void ChkMostrarSenhaCheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !chkMostrarSenha.Checked;
        }
        void Label3Click(object sender, EventArgs e)
        {
            // Deixando vazio só pro SharpDevelop parar de chorar
        }
    }
}