
using CrudSimples.Banco;
using CrudSimples.Entities;
using System;
using System.Windows.Forms;
using Enums;

namespace CrudSimples
{
    public partial class TelaPrincipal : Form
    {
        public TelaPrincipal()
        {
            InitializeComponent();

        }

        private void TelaPrincipal_Load(object sender, System.EventArgs e)
        {
            AcessoFuncionarios acessoFunc = new AcessoFuncionarios();
            acessoFunc.CarregarDados(dgvTabela);
        }

        private void btnAdicionarClick(object sender, System.EventArgs e)
        {
            AcessoFuncionarios acessoFunc = new AcessoFuncionarios();
            TelaCadastro telaCadastro = new TelaCadastro();

            // LAMBDA
            // QUANDO ESSE EVENTO ACONTECER, EXECUTE ESSE CÓDIGO...
            telaCadastro.FuncionariosAtualizados += () =>
            {
                acessoFunc.CarregarDados(dgvTabela);
            };
            telaCadastro.Show();
        }

        private void btnEditarClick(object sender, System.EventArgs e)
        {
            if (dgvTabela.CurrentRow != null)
            {
                // PEGA O ID DA LINHA SELECIONADA 
                int id = Convert.ToInt32(dgvTabela.CurrentRow.Cells["Id"].Value);

                Funcionario func = new Funcionario
                {
                    Id = id,
                    Nome = dgvTabela.CurrentRow.Cells["Nome"].Value.ToString(),
                    Email = dgvTabela.CurrentRow.Cells["Email"].Value.ToString(),
                    Telefone = dgvTabela.CurrentRow.Cells["Telefone"].Value.ToString(),
                    Sexo = (Sexo)Enum.Parse(typeof(Sexo), dgvTabela.CurrentRow.Cells[4].Value.ToString()),
                    Setor = (Setor)Enum.Parse(typeof(Setor), dgvTabela.CurrentRow.Cells[5].Value.ToString()),
                    TipoDeContrato = (TipoDeContrato)Enum.Parse(typeof(TipoDeContrato), dgvTabela.CurrentRow.Cells["TipoDeContrato"].Value.ToString()),
                    DataDeCadastro = DateTime.Parse(dgvTabela.CurrentRow.Cells["DataDeCadastro"].Value.ToString()),
                    DataDeAtualizacao = DateTime.Now
                };

                TelaCadastro telaCadastro = new TelaCadastro(func);
                telaCadastro.ShowDialog();
                AcessoFuncionarios acessoFunc = new AcessoFuncionarios();
                acessoFunc.CarregarDados(dgvTabela);

            }
        }

        private void btnExcluirClick(object sender, EventArgs e)
        {
            if (dgvTabela.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvTabela.CurrentRow.Cells["Id"].Value);
                Funcionario func = new Funcionario
                {
                    Id = id
                };

                AcessoFuncionarios acessoFunc = new AcessoFuncionarios();
                acessoFunc.RemoverFuncionarios(func);
                acessoFunc.CarregarDados(dgvTabela);
            }
            else
            {
                MessageBox.Show("Slecione um funcionario");
            }
        }
    }
}
