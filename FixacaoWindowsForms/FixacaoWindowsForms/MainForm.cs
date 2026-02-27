/*
 * Created by SharpDevelop.
 * User: Davi
 * Date: 26/02/2026
 * Time: 23:48
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FixacaoWindowsForms
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void BtnSaudarClick(object sender, EventArgs e)
		{
		    string nome = txtNome.Text;
		
		    if (nome == "")
		    {
		        lblResultado.Text = "Por favor, digite seu nome.";
		    }
		    else if (nome.Length < 3)
		    {
		    	lblResultado.Text = "Nome muito pequeno.";
		    }
		    else if (nome.Length > 15)
		    {
		    	lblResultado.Text = "Nome muito grande!";
		    }
		    else
		    {
		        lblResultado.Text = "Olá, " + nome + "! Seja bem-vindo.";
		    }

		}
	}
}
