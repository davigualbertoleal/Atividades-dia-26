/*
 * Created by SharpDevelop.
 * User: Davi
 * Date: 26/02/2026
 * Time: 20:41
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace TelaLoginValidacao
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.TextBox txtUsuario;
		private System.Windows.Forms.TextBox txtSenha;
		private System.Windows.Forms.Label lblTitulo;
		private System.Windows.Forms.Label lblUsuario;
		private System.Windows.Forms.Label lblSenha;
		private System.Windows.Forms.Button btnEntrar;
		private System.Windows.Forms.Button btnLimpar;
		private System.Windows.Forms.Button btnSair;
		private System.Windows.Forms.CheckBox chkMostrarSenha;
		private System.Windows.Forms.Label lblMensagem;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.txtUsuario = new System.Windows.Forms.TextBox();
			this.txtSenha = new System.Windows.Forms.TextBox();
			this.lblTitulo = new System.Windows.Forms.Label();
			this.lblUsuario = new System.Windows.Forms.Label();
			this.lblSenha = new System.Windows.Forms.Label();
			this.btnEntrar = new System.Windows.Forms.Button();
			this.btnLimpar = new System.Windows.Forms.Button();
			this.btnSair = new System.Windows.Forms.Button();
			this.chkMostrarSenha = new System.Windows.Forms.CheckBox();
			this.lblMensagem = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// txtUsuario
			// 
			this.txtUsuario.Location = new System.Drawing.Point(31, 163);
			this.txtUsuario.Name = "txtUsuario";
			this.txtUsuario.Size = new System.Drawing.Size(258, 20);
			this.txtUsuario.TabIndex = 0;
			// 
			// txtSenha
			// 
			this.txtSenha.Location = new System.Drawing.Point(31, 228);
			this.txtSenha.Name = "txtSenha";
			this.txtSenha.Size = new System.Drawing.Size(258, 20);
			this.txtSenha.TabIndex = 1;
			this.txtSenha.UseSystemPasswordChar = true;
			// 
			// lblTitulo
			// 
			this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
			this.lblTitulo.Location = new System.Drawing.Point(31, 61);
			this.lblTitulo.Name = "lblTitulo";
			this.lblTitulo.Size = new System.Drawing.Size(258, 23);
			this.lblTitulo.TabIndex = 2;
			this.lblTitulo.Text = "Acesso ao Sistema";
			this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// lblUsuario
			// 
			this.lblUsuario.Location = new System.Drawing.Point(31, 137);
			this.lblUsuario.Name = "lblUsuario";
			this.lblUsuario.Size = new System.Drawing.Size(100, 23);
			this.lblUsuario.TabIndex = 3;
			this.lblUsuario.Text = "Usuário";
			this.lblUsuario.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// lblSenha
			// 
			this.lblSenha.Location = new System.Drawing.Point(31, 202);
			this.lblSenha.Name = "lblSenha";
			this.lblSenha.Size = new System.Drawing.Size(100, 23);
			this.lblSenha.TabIndex = 4;
			this.lblSenha.Text = "Senha";
			this.lblSenha.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			this.lblSenha.Click += new System.EventHandler(this.Label3Click);
			// 
			// btnEntrar
			// 
			this.btnEntrar.Location = new System.Drawing.Point(31, 339);
			this.btnEntrar.Name = "btnEntrar";
			this.btnEntrar.Size = new System.Drawing.Size(75, 23);
			this.btnEntrar.TabIndex = 5;
			this.btnEntrar.Text = "Entrar";
			this.btnEntrar.UseVisualStyleBackColor = true;
			this.btnEntrar.Click += new System.EventHandler(this.BtnEntrarClick);
			// 
			// btnLimpar
			// 
			this.btnLimpar.Location = new System.Drawing.Point(122, 339);
			this.btnLimpar.Name = "btnLimpar";
			this.btnLimpar.Size = new System.Drawing.Size(75, 23);
			this.btnLimpar.TabIndex = 6;
			this.btnLimpar.Text = "Limpar";
			this.btnLimpar.UseVisualStyleBackColor = true;
			this.btnLimpar.Click += new System.EventHandler(this.BtnLimparClick);
			// 
			// btnSair
			// 
			this.btnSair.Location = new System.Drawing.Point(213, 339);
			this.btnSair.Name = "btnSair";
			this.btnSair.Size = new System.Drawing.Size(75, 23);
			this.btnSair.TabIndex = 7;
			this.btnSair.Text = "Sair";
			this.btnSair.UseVisualStyleBackColor = true;
			this.btnSair.Click += new System.EventHandler(this.BtnSairClick);
			// 
			// chkMostrarSenha
			// 
			this.chkMostrarSenha.Location = new System.Drawing.Point(31, 263);
			this.chkMostrarSenha.Name = "chkMostrarSenha";
			this.chkMostrarSenha.Size = new System.Drawing.Size(104, 24);
			this.chkMostrarSenha.TabIndex = 8;
			this.chkMostrarSenha.Text = "Exibir senha";
			this.chkMostrarSenha.UseVisualStyleBackColor = true;
			this.chkMostrarSenha.CheckedChanged += new System.EventHandler(this.ChkMostrarSenhaCheckedChanged);
			// 
			// lblMensagem
			// 
			this.lblMensagem.ForeColor = System.Drawing.Color.Crimson;
			this.lblMensagem.Location = new System.Drawing.Point(31, 303);
			this.lblMensagem.Name = "lblMensagem";
			this.lblMensagem.Size = new System.Drawing.Size(258, 23);
			this.lblMensagem.TabIndex = 9;
			this.lblMensagem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(324, 388);
			this.Controls.Add(this.lblMensagem);
			this.Controls.Add(this.chkMostrarSenha);
			this.Controls.Add(this.btnSair);
			this.Controls.Add(this.btnLimpar);
			this.Controls.Add(this.btnEntrar);
			this.Controls.Add(this.lblSenha);
			this.Controls.Add(this.lblUsuario);
			this.Controls.Add(this.lblTitulo);
			this.Controls.Add(this.txtSenha);
			this.Controls.Add(this.txtUsuario);
			this.Name = "MainForm";
			this.Text = "TelaLoginValidacao";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
