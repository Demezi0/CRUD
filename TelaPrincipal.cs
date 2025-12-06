
using CrudSimples.Banco;
using System.Windows.Forms;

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
    }
}
