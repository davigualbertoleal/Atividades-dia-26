﻿/*
    Programa: Form login
    Descrição: tela de login
    Aluno: Davi Gualberto Leal, pablo miguel
    Instrutor(es): Claudio Iwakami
    Data: 25/02/2026
    Versão: 1.0
*/

using System;
using System.Drawing;
using System.Windows.Forms;

namespace TelaLoginValidacao
{
    public partial class MainForm : Form
    {
        private int contadorTentativas = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        void BtnEntrarClick(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string senha = txtSenha.Text;

            if (string.IsNullOrEmpty(usuario)) {
                lblMensagem.ForeColor = Color.DarkRed;
                lblMensagem.Text = "Digite o nome de usuário.";
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrEmpty(senha)) {
                lblMensagem.ForeColor = Color.DarkRed;
                lblMensagem.Text = "Digite a senha.";
                txtSenha.Focus();
                return;
            }

            string userCerto = "admin";
            string passCerta = "1234";

            if (usuario == userCerto && senha == passCerta) {
                lblMensagem.ForeColor = Color.Green;
                lblMensagem.Text = "✅ Acesso Autorizado!";
                MessageBox.Show("Bem-vindo, " + usuario + "!", "Sucesso");
                contadorTentativas = 0; 
            }
            else {
                contadorTentativas++;
                lblMensagem.ForeColor = Color.Red;
                lblMensagem.Text = "❌ Usuário ou senha incorretos!";

                if (contadorTentativas >= 3) {
                    lblMensagem.Text = "🔒 ACESSO BLOQUEADO!";
                    btnEntrar.Enabled = false; 
                    txtUsuario.Enabled = false;
                    txtSenha.Enabled = false;
                    MessageBox.Show("Limite de tentativas excedido!", "Segurança");
                } else {
                    int restantes = 3 - contadorTentativas;
                    lblMensagem.Text += " Restam " + restantes + " tentativas.";
                }
            }
        }

        void Label3Click(object sender, EventArgs e)
        {
        }
		void BtnLimparClick(object sender, EventArgs e)
		{
			txtUsuario.Clear();
    		txtSenha.Clear();
    		lblMensagem.Text = "";
    		txtUsuario.Focus();

		}
		void BtnSairClick(object sender, EventArgs e)
		{
			var resp = MessageBox.Show("Deseja sair?", "Confirmação",
        	MessageBoxButtons.YesNo, MessageBoxIcon.Question);

    		if (resp == DialogResult.Yes)
        	this.Close();
		}
		void ChkMostrarSenhaCheckedChanged(object sender, EventArgs e)
		{
    		txtSenha.UseSystemPasswordChar = !chkMostrarSenha.Checked;
		}
    }
}