using System.Windows.Forms;
using System.Data.SqlServerCe;
using System.Data;
using CrudSimples.Entities;
using System;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
namespace CrudSimples.Banco
{
    internal class AcessoFuncionarios
    {
        string sql = @"Data Source=C:\Users\Demezio\Documents\CRUD\CrudSimples\Banco\FuncionariosDB.sdf";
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
        public void AdicionarFuncionarios(Funcionario func)
        {
            using (SqlCeConnection con = new SqlCeConnection(sql))
            {
                con.Open();

                string comandoAdicionar = "INSERT INTO Funcionarios (Nome, Email, Telefone, Sexo, Setor, TipoDeContrato, DataDeCadastro, DataDeAtualizacao) VALUES (@Nome, @Email, @Telefone, @Sexo, @Setor, @TipoDeContrato, @DataDeCadastro, @DataDeAtualizacao)";

                SqlCeCommand comando = new SqlCeCommand(comandoAdicionar, con);

                comando.Parameters.AddWithValue("@Nome", func.Nome);
                comando.Parameters.AddWithValue("@Email", func.Email);
                comando.Parameters.AddWithValue("@Telefone", func.Telefone);
                comando.Parameters.AddWithValue("@Sexo", func.Sexo);
                comando.Parameters.AddWithValue("@Setor", func.Setor);
                comando.Parameters.AddWithValue("@TipoDeContrato", func.TipoDeContrato);
                comando.Parameters.AddWithValue("@DataDeCadastro", func.DataDeCadastro);

                // SE NÃO HOUVER ATUALIZAÇÃO, PODE SER NULO
                comando.Parameters.AddWithValue("@DataDeAtualizacao", func.DataDeAtualizacao.HasValue ? func.DataDeAtualizacao.Value : (object)DBNull.Value);

                comando.ExecuteNonQuery(); // EXECUTA O INSERT
            }
        }
        public void AtualizarFuncionarios(Funcionario func)
        {
            using (SqlCeConnection con = new SqlCeConnection(sql))
            {
                con.Open();

                string comandoAtualizacao = "UPDATE Funcionarios SET Nome = @Nome, Email = @Email, Telefone = @Telefone, Sexo = @Sexo, Setor = @Setor, TipoDeContrato = @TipoDeContrato, DataDeAtualizacao = @DataDeAtualizacao WHERE Id = @Id";

                using (SqlCeCommand comando = new SqlCeCommand(comandoAtualizacao, con))
                {
                    comando.Parameters.AddWithValue("@Nome", func.Nome);
                    comando.Parameters.AddWithValue("@Email", func.Email);
                    comando.Parameters.AddWithValue("@Telefone", func.Telefone);
                    comando.Parameters.AddWithValue("@Sexo", func.Sexo);
                    comando.Parameters.AddWithValue("@Setor", func.Setor);
                    comando.Parameters.AddWithValue("@TipoDeContrato", func.TipoDeContrato);
                    comando.Parameters.AddWithValue("@DataDeAtualizacao", DateTime.Now);
                    comando.Parameters.AddWithValue(@"Id", func.Id);

                    comando.ExecuteNonQuery();
                }
            }

            
        }
        public void RemoverFuncionarios(Funcionario func)
        {
            using (SqlCeConnection con = new SqlCeConnection(sql))
            {
                con.Open();

                string comandoRemover = "DELETE FROM Funcionarios WHERE Id = @Id";

                using (SqlCeCommand comando = new SqlCeCommand(comandoRemover, con))
                {
                    comando.Parameters.AddWithValue("Id", func.Id);
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}
