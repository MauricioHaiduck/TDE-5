using SQLApp.Model;
using SQLApp.ModelView;
using System.Collections.ObjectModel;

namespace SQLApp.View;

public partial class CompraPage : ContentPage
{
    // Instâncias para tratamento das tabelas
    CCompraService _compraService = new CCompraService();
    CItemCompraService _itemService = new CItemCompraService();
    CClienteService _clienteService = new CClienteService();
    CProdutoService _produtoService = new CProdutoService();

    // Listas para preencher os componentes CollectionView
    ObservableCollection<CCompra> _compras = new ObservableCollection<CCompra>();
    ObservableCollection<CItemCompra> _itens = new ObservableCollection<CItemCompra>();

    // Listas para preencher os componentes Picker
    List<CCliente> _clientes = new List<CCliente>();
    List<CProduto> _produtos = new List<CProduto>();

    public CompraPage()
    {
        InitializeComponent();
        cvCompras.ItemsSource = _compras;
        cvItens.ItemsSource = _itens;
        dpData.Date = DateTime.Today;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            // Recarrega porque clientes e produtos podem ter mudado nas outras páginas
            _clientes = await _clienteService.GetClientes();
            _produtos = await _produtoService.GetProdutos();
            pkCliente.ItemsSource = _clientes;
            pkProduto.ItemsSource = _produtos;

            await CarregarCompras();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async Task CarregarCompras()
    {
        _compras.Clear();
        (await _compraService.GetCompras()).ForEach(c => _compras.Add(c));
    }

    private async Task CarregarItens(int codigoCompra)
    {
        _itens.Clear();
        (await _itemService.GetItens(codigoCompra)).ForEach(i => _itens.Add(i));
    }

    // Mostra uma compra no formulário e carrega os seus itens
    private async Task MostrarCompra(CCompra c)
    {
        txCodigoCompra.Text = c.CodigoCompra.ToString();
        pkCliente.SelectedItem = _clientes.FirstOrDefault(x => x.CodigoCliente == c.CodigoCliente);
        dpData.Date = c.DataCompra;
        lbValorTotal.Text = "Valor Total: " + c.ValorTotal.ToString("F2");
        LimparItem();
        await CarregarItens(c.CodigoCompra);
    }

    private void LimparItem()
    {
        txCodigoItem.Text = string.Empty;
        txQuantidade.Text = string.Empty;
        pkProduto.SelectedItem = null;
        cvItens.SelectedItem = null;
    }

    private void LimparCompra()
    {
        txCodigoCompra.Text = string.Empty;
        pkCliente.SelectedItem = null;
        dpData.Date = DateTime.Today;
        lbValorTotal.Text = "Valor Total: " + 0m.ToString("F2");
        cvCompras.SelectedItem = null;
        _itens.Clear();
        LimparItem();
    }

    // Lê o formulário e monta o objeto que será validado no serviço
    private CCompra LerCompra()
    {
        int.TryParse(txCodigoCompra.Text, out int codigo);

        return new CCompra
        {
            CodigoCompra = codigo,
            CodigoCliente = (pkCliente.SelectedItem as CCliente)?.CodigoCliente ?? 0,
            DataCompra = (DateTime?)dpData.Date ?? DateTime.Today
        };
    }

    private CItemCompra LerItem()
    {
        int.TryParse(txCodigoItem.Text, out int codigoItem);
        int.TryParse(txCodigoCompra.Text, out int codigoCompra);
        int.TryParse(txQuantidade.Text, out int quantidade);

        return new CItemCompra
        {
            CodigoItem = codigoItem,
            CodigoCompra = codigoCompra,
            CodigoProduto = (pkProduto.SelectedItem as CProduto)?.CodigoProduto ?? 0,
            Quantidade = quantidade
        };
    }

    // Atualiza a tela depois de uma mudança nos itens da compra atual
    private async Task AtualizarCompraAtual()
    {
        await CarregarCompras();

        if (int.TryParse(txCodigoCompra.Text, out int codigo))
        {
            CCompra? c = await _compraService.ConsultarCodigo(codigo);
            if (c != null)
                await MostrarCompra(c);
        }
    }

    // ----- Eventos da tabela Compra -----

    private async void btConsultarCompra_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(txCodigoCompra.Text, out int codigo))
            {
                await DisplayAlertAsync("Erro", "Informe um código válido.", "OK");
                return;
            }

            CCompra? c = await _compraService.ConsultarCodigo(codigo);

            if (c == null)
            {
                await DisplayAlertAsync("Erro", "Compra não encontrada.", "OK");
                return;
            }

            await MostrarCompra(c);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private void btLimparCompra_Clicked(object sender, EventArgs e)
    {
        LimparCompra();
    }

    private async void btIncluirCompra_Clicked(object sender, EventArgs e)
    {
        try
        {
            CCompra c = LerCompra();
            await _compraService.InsertCompra(c);
            await DisplayAlertAsync("Sucesso", "Compra cadastrada! Agora inclua os itens.", "OK");

            // Mantém a nova compra no formulário para receber os itens
            await CarregarCompras();
            await MostrarCompra(c);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void btAlterarCompra_Clicked(object sender, EventArgs e)
    {
        try
        {
            await _compraService.UpdateCompra(LerCompra());
            await DisplayAlertAsync("Sucesso", "Compra alterada!", "OK");
            await AtualizarCompraAtual();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void btExcluirCompra_Clicked(object sender, EventArgs e)
    {
        try
        {
            int.TryParse(txCodigoCompra.Text, out int codigo);
            await _compraService.DeleteCompra(codigo);
            await DisplayAlertAsync("Sucesso", "Compra e itens excluídos!", "OK");
            LimparCompra();
            await CarregarCompras();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void cvCompras_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        try
        {
            if (e.CurrentSelection.FirstOrDefault() is CCompra c)
            {
                await MostrarCompra(c);
                cvCompras.SelectedItem = null;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // ----- Eventos da tabela ItemCompra -----

    private void MostrarItem(CItemCompra i)
    {
        txCodigoItem.Text = i.CodigoItem.ToString();
        txQuantidade.Text = i.Quantidade.ToString();
        pkProduto.SelectedItem = _produtos.FirstOrDefault(p => p.CodigoProduto == i.CodigoProduto);
    }

    private async void btConsultarItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(txCodigoItem.Text, out int codigo))
            {
                await DisplayAlertAsync("Erro", "Informe um código válido.", "OK");
                return;
            }

            CItemCompra? i = await _itemService.ConsultarCodigo(codigo);

            if (i == null)
            {
                await DisplayAlertAsync("Erro", "Item não encontrado.", "OK");
                return;
            }

            // Mostra a compra do item e depois o próprio item
            CCompra? c = await _compraService.ConsultarCodigo(i.CodigoCompra);
            if (c != null)
                await MostrarCompra(c);

            MostrarItem(i);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private void btLimparItem_Clicked(object sender, EventArgs e)
    {
        LimparItem();
    }

    private async void btIncluirItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            await _itemService.InsertItem(LerItem());
            await DisplayAlertAsync("Sucesso", "Item incluído!", "OK");
            await AtualizarCompraAtual();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void btAlterarItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            await _itemService.UpdateItem(LerItem());
            await DisplayAlertAsync("Sucesso", "Item alterado!", "OK");
            await AtualizarCompraAtual();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void btExcluirItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            int.TryParse(txCodigoItem.Text, out int codigo);
            await _itemService.DeleteItem(codigo);
            await DisplayAlertAsync("Sucesso", "Item excluído!", "OK");
            await AtualizarCompraAtual();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private void cvItens_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CItemCompra i)
        {
            MostrarItem(i);
            cvItens.SelectedItem = null;
        }
    }
}
