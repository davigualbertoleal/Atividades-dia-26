namespace MiniSistemaCadastro.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Limpa os recursos que estão sendo usados.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Configuração básica da janela
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 500);
            this.Text = "Cadastro de Clientes";
        }
    }
}