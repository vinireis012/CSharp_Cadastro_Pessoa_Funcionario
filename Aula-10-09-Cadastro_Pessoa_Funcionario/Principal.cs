using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Aula_10_09_Cadastro_Pessoa_Funcionario
{   

    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }
        public static string CargoFuncionario = "";
       

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cadastrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Verifica se já existe uma instância aberta
            foreach (Form frm in this.MdiChildren)
            {
                if (frm is Cadastrar)
                {
                    frm.Focus(); // traz para frente
                    return;      // não abre outra
                }
            }

            Cadastrar formCadastro = new Cadastrar();
            formCadastro.MdiParent = this; // define que é filho do Form principal
            formCadastro.Show();
        }
    }
}
