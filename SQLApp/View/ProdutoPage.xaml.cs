using SQLApp.Model;
using SQLApp.ModelView;
using System.Collections.ObjectModel;
using System.Globalization;

namespace SQLApp.View;

public partial class ProdutoPage : ContentPage
{
    // Instância para tratamento da tabela Produto
    CProdutoService _service = new CProdutoService();

    // Lista para preencher o componente CollectionView
    ObservableCollection<CProduto> _lista = new ObservableCollection<CProduto>();

    public ProdutoPage()
    {
        InitializeComponent();
        cvLista.ItemsSource = _lista;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Carregar();
    }

    // Preenche a lista com o resultado de uma consulta ao banco
    private void Preencher(List<CProduto> dados)
    {
        _lista.Clear();
        dados.ForEach(i => _lista.Add(i));
    }

    private async Task Carregar()
    {
        try
        {
            Preencher(await _service.GetProdutos());
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // Lê o formulário e monta o objeto que será validado no serviço.
    // O preço aceita vírgula ou ponto como separador decimal.
    private CProduto LerFormulario()
    {
        int.TryParse(txCodigo.Text, out int codigo);

        if (!int.TryParse(txEstoque.Text, out int estoque))
            estoque = -1;

        decimal.TryParse((txPreco.Text ?? string.Empty).Replace(',', '.'),
            NumberStyles.Number, CultureInfo.InvariantCulture, out decimal preco);

        return new CProduto
        {
            CodigoProduto = codigo,
            NomeProduto = txNome.Text ?? string.Empty,
            Tipo = txTipo.Text ?? string.Empty,
            Preco = preco,
            QtdEstoque = estoque
        };
    }

    private void MostrarNoFormulario(CProduto p)
    {
        txCodigo.Text = p.CodigoProduto.ToString();
        txNome.Text = p.NomeProduto;
        txTipo.Text = p.Tipo;
        txPreco.Text = p.Preco.ToString("F2", CultureInfo.InvariantCulture);
        txEstoque.Text = p.QtdEstoque.ToString();
    }

    private async void btConsultar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(txCodigo.Text, out int codigo))
            {
                await DisplayAlertAsync("Erro", "Informe um código válido.", "OK");
                return;
            }

            CProduto? p = await _service.ConsultarCodigo(codigo);

            if (p == null)
            {
                await DisplayAlertAsync("Erro", "Produto não encontrado.", "OK");
                return;
            }

            MostrarNoFormulario(p);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private void btLimpar_Clicked(object? sender, EventArgs e)
    {
        txCodigo.Text = string.Empty;
        txNome.Text = string.Empty;
        txTipo.Text = string.Empty;
        txPreco.Text = string.Empty;
        txEstoque.Text = string.Empty;
        cvLista.SelectedItem = null;
        txNome.Focus();
    }

    private async void btIncluir_Clicked(object sender, EventArgs e)
    {
        try
        {
            await _service.InsertProduto(LerFormulario());
            await DisplayAlertAsync("Sucesso", "Produto cadastrado!", "OK");
            btLimpar_Clicked(sender, e);
            await Carregar();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void btAlterar_Clicked(object sender, EventArgs e)
    {
        try
        {
            await _service.UpdateProduto(LerFormulario());
            await DisplayAlertAsync("Sucesso", "Produto alterado!", "OK");
            btLimpar_Clicked(sender, e);
            await Carregar();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void btExcluir_Clicked(object sender, EventArgs e)
    {
        try
        {
            int.TryParse(txCodigo.Text, out int codigo);
            await _service.DeleteProduto(codigo);
            await DisplayAlertAsync("Sucesso", "Produto excluído!", "OK");
            btLimpar_Clicked(sender, e);
            await Carregar();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void pkOrdem_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Preencher(await _service.OrdenarPorNome(pkOrdem.SelectedIndex == 0));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void sbBusca_TextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            Preencher(await _service.ConsultarNome(e.NewTextValue));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void rvLista_Refreshing(object sender, EventArgs e)
    {
        await Carregar();
        rvLista.IsRefreshing = false;
    }

    private void cvLista_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CProduto p)
        {
            MostrarNoFormulario(p);
            cvLista.SelectedItem = null;
        }
    }
}
