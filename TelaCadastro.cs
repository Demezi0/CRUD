using CrudSimples.Banco;
using CrudSimples.Entities;
using System.Windows.Forms;
using Enums;
using System;

namespace CrudSimples
{
    public partial class TelaCadastro : Form
    {
        public TelaCadastro()
        {
            InitializeComponent();
            lblTitulo.Size = new System.Drawing.Size(200, 50);
        }

        public event Action FuncionariosAtualizados;
        private void btnSalvarClick(object sender, System.EventArgs e)
        {
            AcessoFuncionarios dados = new AcessoFuncionarios();
            Funcionario func = new Funcionario();

            // ADICIONANDO OS VALORES AOS FUNCIONARIOS
            func.Nome = tbNome.Text;
            func.Email = tbEmail.Text;
            func.Telefone = tbTelefone.Text;

            if (cbSexo.SelectedItem == "MASCULINO")
            {
                func.Sexo = Sexo.M;
            }
            else if (cbSexo.SelectedItem == "FEMININO")
            {
                func.Sexo = Sexo.F;
            }
            else if (cbSexo.SelectedItem == "OUTRO")
            {
                func.Sexo = Sexo.O;
            }
            else
            {
                MessageBox.Show("Defina um gênero para prosseguir");
                return;
            }

            if (cbSetor.SelectedItem == "Logistica")
            {
                func.Setor = Setor.Logistica;
            }
            else if (cbSetor.SelectedItem == "Manutencao")
            {
                func.Setor = Setor.Manutencao;
            }
            else if (cbSetor.SelectedItem == "Vendas")
            {
                func.Setor = Setor.Vendas;
            }
            else if (cbSetor.SelectedItem == "Financeiro")
            {
                func.Setor = Setor.Financeiro;
            }
            else if (cbSetor.SelectedItem == "RH")
            {
                func.Setor = Setor.RH;
            }
            else if (cbSetor.SelectedItem == "Seguranca")
            {
                func.Setor = Setor.Seguranca;
            }
            else if (cbSetor.SelectedItem == "TI")
            {
                func.Setor = Setor.TecnologiaInformacao;
            }
            else if (cbSetor.SelectedItem == "SAC")
            {
                func.Setor = Setor.SAC;
            }
            else if (cbSetor.SelectedItem == "Diretoria")
            {
                func.Setor = Setor.Diretoria;
            }
            else
            {
                MessageBox.Show("Selecione um setor para poder proseguir");
                return;
            }

            if (cbContrato.SelectedItem == "CLT")
            {
                func.TipoDeContrato = TipoDeContrato.CLT;
            }
            else if (cbContrato.SelectedItem == "PJ")
            {
                func.TipoDeContrato = TipoDeContrato.PJ;
            }
            else if (cbContrato.SelectedItem == "AUT")
            {
                func.TipoDeContrato = TipoDeContrato.AUT;
            }
            else
            {
                MessageBox.Show("Selecione um tipo de contrato para prosseguir");
                return;
            }

            func.DataDeCadastro = DateTime.Now;
            func.DataDeAtualizacao = null;

            dados.AdicionarFuncionarios(func);
            FuncionariosAtualizados?.Invoke();
            this.Close();
        }
    }
}
