using System.Windows.Forms;
using System.Data.SqlServerCe;
using System.Data;
namespace CrudSimples.Banco
{
    internal class AcessoFuncionarios
    {
        string sql = @"Data Source=C:\\Users\\Demezio\\Documents\\CRUD\\CrudSimples\\Banco\\FuncionariosDB.sdf";
        public void CarregarDados(DataGridView dgv)
        {
            using (SqlCeConnection con = new SqlCeConnection(sql))
            {
                con.Open();

                string comandoDeSelecao = "SELECT * FROM Funcionarios";

                SqlCeCommand comando = new SqlCeCommand(comandoDeSelecao, con);
                SqlCeDataAdapter adptador = new SqlCeDataAdapter(comando);
                DataTable tabela = new DataTable();

                adptador.Fill(tabela);
                dgv.DataSource = tabela;
            } 
        }
    }
}
