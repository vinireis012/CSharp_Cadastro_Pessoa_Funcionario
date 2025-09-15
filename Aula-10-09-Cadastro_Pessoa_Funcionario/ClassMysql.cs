using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace Aula_10_09_Cadastro_Pessoa_Funcionario
{
    internal class ClassMysql
    {
        public static string servidor = "Server=localhost;Database=bd_pessoa_funcionario;Uid=root;Pwd=";
        public static MySqlConnection conexao = null;
        public static MySqlCommand comando = null;

    }
}
