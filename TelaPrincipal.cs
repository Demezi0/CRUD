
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
    }
}
