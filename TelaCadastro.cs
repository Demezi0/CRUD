using CrudSimples.Banco;
using CrudSimples.Entities;
using System.Windows.Forms;
using Enums;
using System;

namespace CrudSimples
{
    public partial class TelaCadastro : Form
    {
        private Funcionario funcionario;
        public TelaCadastro()
        {
            InitializeComponent();
            lblTitulo.Size = new System.Drawing.Size(200, 50);
        }
        private void TelaCadastro_Load(object sender, EventArgs e)
        {
            // Preenche com os valores do enum
            cbSexo.DataSource = Enum.GetValues(typeof(Sexo));
            cbSetor.DataSource = Enum.GetValues(typeof(Setor));
            cbContrato.DataSource = Enum.GetValues(typeof(TipoDeContrato));
            cbSexo.SelectedItem = null;
            cbSetor.SelectedIndex = - 1;
            cbContrato.SelectedIndex = -1;
        }
        internal TelaCadastro(Funcionario func)
        {
            InitializeComponent();
            funcionario = func;
            tbNome.Text = funcionario.Nome;
            tbEmail.Text = funcionario.Email;
            tbTelefone.Text = funcionario.Telefone;
            cbSexo.SelectedItem = funcionario.Sexo.ToString();
            cbSetor.SelectedItem = funcionario.Setor.ToString();
            cbContrato.SelectedItem = funcionario.TipoDeContrato.ToString();
        }

        // CRIA UM EVENTO
        public event Action FuncionariosAtualizados;
        private void btnSalvarClick(object sender, System.EventArgs e)
        {
            AcessoFuncionarios dados = new AcessoFuncionarios();
            Funcionario func = funcionario ?? new Funcionario();

            // ADICIONANDO OS VALORES AOS FUNCIONARIOS
            func.Nome = tbNome.Text;
            func.Email = tbEmail.Text;
            func.Telefone = tbTelefone.Text;
            func.Sexo = (Sexo)cbSexo.SelectedItem;
            func.Setor = (Setor)cbSetor.SelectedItem;
            func.TipoDeContrato = (TipoDeContrato)cbContrato.SelectedItem;
            
            if (func.Id == 0)
            {
                func.DataDeCadastro = DateTime.Now;
                func.DataDeAtualizacao = null;
                dados.AdicionarFuncionarios(func);
            }
            else
            {
                func.DataDeAtualizacao = DateTime.Now;
                dados.AtualizarFuncionarios(func);
            }

            // SE ALGUÉM ESTIVER ESCRITO NESSE EVENTO
            FuncionariosAtualizados?.Invoke();
            this.Close();
        }
    }
}
