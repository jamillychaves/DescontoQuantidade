using DescontoQuantidade.Controller;
using DescontoQuantidade.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;


namespace DescontoQuantidade
{
    public partial class MainForm : Form
    {
        private readonly CalculadoraModel _model;
        private readonly CalculadoraController _controller;

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public MainForm()
        {
            InitializeComponent();

            Thread.CurrentThread.CurrentCulture = new CultureInfo("pt-BR");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("pt-BR");

            _model = new CalculadoraModel();
            _controller = new CalculadoraController(_model);

            ConfigurarDataGridView();
            AtualizarLabelDeInstrucao();
        }

        private void ConfigurarDataGridView()
        {
            dgvResultados.AutoGenerateColumns = false;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.Columns.Clear();

            dgvResultados.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantidade",
                HeaderText = "Quantidade"
            });
            dgvResultados.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PrecoTotal",
                HeaderText = "Preço Total Final",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
            dgvResultados.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ValorSistema",
                HeaderText = "Valor a inserir no sistema",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Font = new System.Drawing.Font(this.Font, System.Drawing.FontStyle.Bold) }
            });
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            try
            {
                _controller.AdicionarNovaFaixa(txtPrecoTotal.Text);
                AtualizarGrid();
                AtualizarLabelDeInstrucao();
                txtPrecoTotal.Clear();
                txtPrecoTotal.Focus();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Erro de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro inesperado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            _controller.LimparDados();
            AtualizarGrid();
            AtualizarLabelDeInstrucao();
            txtPrecoTotal.Clear();
            txtPrecoTotal.Focus();
        }

        private void AtualizarGrid()
        {
            dgvResultados.DataSource = null;
            dgvResultados.DataSource = _controller.GetFaixas();
        }

        private void txtPrecoTotal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAdicionar_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void AtualizarLabelDeInstrucao()
        {
            int proximaQuantidade = _controller.GetFaixas().Count + 1;
            lblInstrucaoPreco.Text = $"Valor total para {proximaQuantidade} unidade(s):";
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            _controller.RemoverUltimaFaixa();

            AtualizarGrid();
            AtualizarLabelDeInstrucao();
            txtPrecoTotal.Focus();
        }

        private void bntSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pnlTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}
