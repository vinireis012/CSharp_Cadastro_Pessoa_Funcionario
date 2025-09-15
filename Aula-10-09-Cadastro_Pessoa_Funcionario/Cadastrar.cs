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
using ViaCep;



namespace Aula_10_09_Cadastro_Pessoa_Funcionario
{
    public partial class Cadastrar : Form
    {
        public Cadastrar()
        {
            InitializeComponent();
            ClassMysql.conexao = new MySqlConnection(ClassMysql.servidor);
            ClassMysql.comando = ClassMysql.conexao.CreateCommand();
            preencheDATAGRID();
        }
        private void preencheDATAGRID()
        {
            ClassMysql.conexao.Open();
            ClassMysql.comando.CommandText = "Select tbl_pessoa.nome AS NOME, tbl_pessoa.sobrenome AS SOBRENOME, tbl_pessoa.cpf AS CPF, tbl_endereco.logradouro AS ENDERECO,tbl_pessoa.numero_endereco AS 'NUMERO DA CASA', tbl_endereco.bairro AS BAIRRO, tbl_endereco.uf AS 'ESTADO', tbl_endereco.cidade AS CIDADE , tbl_endereco.cep AS CEP from tbl_pessoa INNER JOIN tbl_endereco ON (tbl_pessoa.fk_endereco= tbl_endereco.id);";

            MySqlDataAdapter Adaptador = new MySqlDataAdapter(ClassMysql.comando);
            DataTable TabelaPESSOAS = new DataTable();
            Adaptador.Fill(TabelaPESSOAS);

            try
            {
                ClassMysql.comando.ExecuteNonQuery();
                dataGridViewPESSOA.DataSource = TabelaPESSOAS;

            }
            catch (Exception erroBD)
            {
                MessageBox.Show(erroBD.Message);
            }
            finally
            {
                if (ClassMysql.conexao.State == ConnectionState.Open)
                {
                    ClassMysql.conexao.Close();
                }
            }


        }

        private void limparCampos()
        {
            textBoxNOME.Text = dataGridViewPESSOA.CurrentRow.Cells[0].Value.ToString();
            textBoxSOBRENOME.Text = dataGridViewPESSOA.CurrentRow.Cells[1].Value.ToString();
            maskedTextBox1CPF.Text = dataGridViewPESSOA.CurrentRow.Cells[2].Value.ToString();
            textBoxLOGRADOURO.Text = dataGridViewPESSOA.CurrentRow.Cells[3].Value.ToString();
            textBoxNUMERO_RESIDENCIA.Text = dataGridViewPESSOA.CurrentRow.Cells[4].Value.ToString();
            textBoxBAIRRO.Text = dataGridViewPESSOA.CurrentRow.Cells[5].Value.ToString();
            comboBoxUF.Text = dataGridViewPESSOA.CurrentRow.Cells[6].Value.ToString();
            textBoxCIDADE.Text = dataGridViewPESSOA.CurrentRow.Cells[7].Value.ToString();
            textBoxCEP.Text = dataGridViewPESSOA.CurrentRow.Cells[8].Value.ToString();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void bnt_CADASTRAR_Click(object sender, EventArgs e)
        {
            int idEndereco = 0; // variável para guardar o ID do endereço

            // 1️⃣ Inserir endereço
            try
            {
                using (MySqlConnection conexao = new MySqlConnection(ClassMysql.servidor))
                {
                    conexao.Open();
                    MySqlCommand comandoEndereco = conexao.CreateCommand();

                    comandoEndereco.CommandText = "INSERT INTO tbl_endereco (cep, logradouro, bairro, cidade, uf) VALUES ('"
                        + textBoxCEP.Text.Trim() + "', '"
                        + textBoxLOGRADOURO.Text.Trim() + "', '"
                        + textBoxBAIRRO.Text.Trim() + "', '"
                        + textBoxCIDADE.Text.Trim() + "', '"
                        + comboBoxUF.Text.Trim() + "');";

                    comandoEndereco.ExecuteNonQuery();
                }

                MessageBox.Show("Endereço cadastrado com sucesso!");
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao cadastrar endereço: " + erro.Message);
                return; // sai do método se falhar
            }

            // 2️⃣ Pegar o maior ID do endereço inserido
            try
            {
                using (MySqlConnection conexao = new MySqlConnection(ClassMysql.servidor))
                {
                    conexao.Open();
                    MySqlCommand comandoSelect = conexao.CreateCommand();
                    comandoSelect.CommandText = "SELECT MAX(id) FROM tbl_endereco;";
                    idEndereco = Convert.ToInt32(comandoSelect.ExecuteScalar());
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao pegar ID do endereço: " + erro.Message);
                return;
            }

            // 3️⃣ Inserir pessoa usando o ID do endereço
            try
            {
                using (MySqlConnection conexao = new MySqlConnection(ClassMysql.servidor))
                {
                    conexao.Open();
                    MySqlCommand comandoPessoa = conexao.CreateCommand();

                    string cpfLimpo = new string(maskedTextBox1CPF.Text.Where(char.IsDigit).ToArray());

                    comandoPessoa.CommandText = "INSERT INTO tbl_pessoa (nome, sobrenome, cpf, numero_endereco, fk_endereco) VALUES ('"
                        + textBoxNOME.Text.Trim() + "', '"
                        + textBoxSOBRENOME.Text.Trim() + "', '"
                        + cpfLimpo + "', '"
                        + textBoxNUMERO_RESIDENCIA.Text.Trim() + "', "
                        + idEndereco + ");";

                    comandoPessoa.ExecuteNonQuery();
                }

                MessageBox.Show("Pessoa cadastrada com sucesso!");
                preencheDATAGRID();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao cadastrar pessoa: " + erro.Message);
            }


        }





        private void bnt_EXCLUIR_Click(object sender, EventArgs e)
        {
            if (Principal.CargoFuncionario != "Administrador")
            {
                MessageBox.Show("Você não tem permissão para excluir!");
                return;
            }

            if (MessageBox.Show("Deseja realmente excluir este registro?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                try
                {
                    ClassMysql.conexao.Open();

                    // Garantir que o comando use a conexão
                    ClassMysql.comando.Connection = ClassMysql.conexao;

                    // Remove máscara do CPF (apenas números)
                    string cpfLimpo = new string(maskedTextBox1CPF.Text.Where(char.IsDigit).ToArray());

                    // Mantendo o comando original, só trocando o valor do CPF
                    ClassMysql.comando.CommandText = "delete from tbl_pessoa where cpf = '" + cpfLimpo + "'";
                    ClassMysql.comando.ExecuteNonQuery();

                    MessageBox.Show("Apagado com sucesso");
                }
                catch (Exception erroBD)
                {
                    MessageBox.Show("Erro ao Apagar: " + erroBD.Message);
                }
                finally
                {
                    if (ClassMysql.conexao.State == ConnectionState.Open)
                    {
                        ClassMysql.conexao.Close();
                    }

                    preencheDATAGRID();
                }
            }
        }


        private void dataGridViewPESSOA_DoubleClick(object sender, EventArgs e)
        {
            limparCampos();
        }

        

        private void textBoxCEP_TextChanged(object sender, EventArgs e)
        {
            if (textBoxCEP.Text.Length == 8)
            {
                var result = new ViaCepClient().Search(textBoxCEP.Text); //searches for the postal code 01001-000
                textBoxBAIRRO.Text = result.Street;
                textBoxLOGRADOURO.Text = result.Street;
                textBoxCIDADE.Text = result.City;
                
            }
        }

        private void bnt_ALTERAR_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja realmente alterar este registro?", "Aviso",
         MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int idEndereco = 0;
                string cpfLimpo = new string(maskedTextBox1CPF.Text.Where(char.IsDigit).ToArray());

                using (MySqlConnection conexao = new MySqlConnection(ClassMysql.servidor))
                {
                    try
                    {
                        conexao.Open();

                        // 1️⃣ Pegar ID do endereço
                        MySqlCommand comandoSelect = conexao.CreateCommand();
                        comandoSelect.CommandText = "SELECT fk_endereco FROM tbl_pessoa WHERE cpf = '" + cpfLimpo + "';";
                        object resultado = comandoSelect.ExecuteScalar();

                        if (resultado == null)
                        {
                            MessageBox.Show("CPF não encontrado!");
                            return;
                        }

                        idEndereco = Convert.ToInt32(resultado);

                        // 2️⃣ Atualizar endereço
                        MySqlCommand comandoEndereco = conexao.CreateCommand();
                        comandoEndereco.CommandText = "UPDATE tbl_endereco SET " +
                            "cep = '" + textBoxCEP.Text.Trim() + "', " +
                            "logradouro = '" + textBoxLOGRADOURO.Text.Trim() + "', " +
                            "bairro = '" + textBoxBAIRRO.Text.Trim() + "', " +
                            "cidade = '" + textBoxCIDADE.Text.Trim() + "', " +
                            "uf = '" + comboBoxUF.Text.Trim() + "' " +
                            "WHERE id = " + idEndereco + ";";
                        comandoEndereco.ExecuteNonQuery();

                        // 3️⃣ Atualizar pessoa
                        MySqlCommand comandoPessoa = conexao.CreateCommand();
                        comandoPessoa.CommandText = "UPDATE tbl_pessoa SET " +
                            "nome = '" + textBoxNOME.Text.Trim() + "', " +
                            "sobrenome = '" + textBoxSOBRENOME.Text.Trim() + "', " +
                            "numero_endereco = '" + textBoxNUMERO_RESIDENCIA.Text.Trim() + "' " +
                            "WHERE cpf = '" + cpfLimpo + "';";
                        comandoPessoa.ExecuteNonQuery();

                        MessageBox.Show("Registro alterado com sucesso!");
                        preencheDATAGRID();
                    }
                    catch (Exception erro)
                    {
                        MessageBox.Show("Erro ao atualizar: " + erro.Message);
                    }
                }
            }
        }
        
    }
}


        
                



               

   

