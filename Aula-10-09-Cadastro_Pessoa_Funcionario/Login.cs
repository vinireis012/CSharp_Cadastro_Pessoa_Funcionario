using System;
using System.Collections;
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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            ClassMysql.conexao = new MySqlConnection(ClassMysql.servidor);
            ClassMysql.comando = ClassMysql.conexao.CreateCommand();
        }

        private void buttonENTRAR_Click(object sender, EventArgs e)
        {
            string usuario = textBoxUSUARIO.Text;
            string senha = textBoxSENHA.Text;
            try
            {
                ClassMysql.conexao.Open();
                ClassMysql.comando.CommandText = "SELECT * FROM tbl_funcionario WHERE usuario = '" + usuario + "' AND senha = '" + senha + "'";


                MySqlDataReader reader = ClassMysql.comando.ExecuteReader();
                if (reader.Read()) // Lê o registro encontrado
                {
                    // Pega o cargo
                    string cargo = reader["cargo"].ToString();

                    // Armazena em uma variável pública do FormPrincipal
                    Principal.CargoFuncionario = cargo;
                    Principal telaPrincipal = new Principal();  // cria a instância do Principal

                    // Faz o Login fechar quando o Principal for fechado
                    telaPrincipal.FormClosed += (s, args) => this.Close();

                    telaPrincipal.Show();  // mostra o Principal
                    this.Hide();           // esconde o Login
                }
                else
                {
                    MessageBox.Show("Usuário ou senha incorretos!");
                }

                reader.Close();
                ClassMysql.conexao.Close();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro de conexão com o banco!" + erro.Message);
            }
            finally
            {
                if (ClassMysql.conexao.State == ConnectionState.Open)
                {
                    ClassMysql.conexao.Close();
                }
            }
        }

        private void buttonSAIR_Click(object sender, EventArgs e)
        {
            Application.Exit(); // fecha todos os formulários e encerra o programa

        }
    }
}
