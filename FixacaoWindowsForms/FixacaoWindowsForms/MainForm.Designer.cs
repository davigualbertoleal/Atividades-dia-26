/*
 * Created by SharpDevelop.
 * User: Davi
 * Date: 26/02/2026
 * Time: 23:48
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace FixacaoWindowsForms
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button btnSaudar;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.Label label1;
		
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
			this.lblResultado = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.btnSaudar = new System.Windows.Forms.Button();
			this.txtNome = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblResultado
			// 
			this.lblResultado.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblResultado.Location = new System.Drawing.Point(12, 216);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(260, 23);
			this.lblResultado.TabIndex = 0;
			this.lblResultado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(62, 99);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(152, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Digite seu nome:";
			this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// btnSaudar
			// 
			this.btnSaudar.Location = new System.Drawing.Point(97, 174);
			this.btnSaudar.Name = "btnSaudar";
			this.btnSaudar.Size = new System.Drawing.Size(75, 23);
			this.btnSaudar.TabIndex = 2;
			this.btnSaudar.Text = "Saudar";
			this.btnSaudar.UseVisualStyleBackColor = true;
			this.btnSaudar.Click += new System.EventHandler(this.BtnSaudarClick);
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(62, 125);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(152, 20);
			this.txtNome.TabIndex = 3;
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F);
			this.label1.Location = new System.Drawing.Point(12, 43);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(260, 23);
			this.label1.TabIndex = 4;
			this.label1.Text = "Tela de Saudação";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(284, 261);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.btnSaudar);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.lblResultado);
			this.Name = "MainForm";
			this.Text = "FixacaoWindowsForms";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
