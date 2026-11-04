using SQLApp.Model;
using SQLApp.ModelView;
using System.Collections.ObjectModel;

namespace SQLApp.View;

public partial class ClientePage : ContentPage
{
    // Instância para tratamento da tabela Cliente
    CClienteService _service = new CClienteService();

    // Lista para preencher o componente CollectionView
    ObservableCollection<CCliente> _lista = new ObservableCollection<CCliente>();

    public ClientePage()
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
    private void Preencher(List<CCliente> dados)
    {
        _lista.Clear();
        dados.ForEach(i => _lista.Add(i));
    }

    private async Task Carregar()
    {
        try
        {
            Preencher(await _service.GetClientes());
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // Lê o formulário e monta o objeto que será validado no serviço
    private CCliente LerFormulario()
    {
        long.TryParse(txRG.Text, out long rg);
        int.TryParse(txCodigo.Text, out int codigo);

        return new CCliente
        {
            CodigoCliente = codigo,
            Nome = txNome.Text ?? string.Empty,
            RG = rg,
            Telefone = txTelefone.Text ?? string.Empty
        };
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

            CCliente? c = await _service.ConsultarCodigo(codigo);

            if (c == null)
            {
                await DisplayAlertAsync("Erro", "Cliente não encontrado.", "OK");
                return;
            }

            txNome.Text = c.Nome;
            txRG.Text = c.RG.ToString();
            txTelefone.Text = c.Telefone;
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
        txRG.Text = string.Empty;
        txTelefone.Text = string.Empty;
        cvLista.SelectedItem = null;
        txNome.Focus();
    }

    private async void btIncluir_Clicked(object sender, EventArgs e)
    {
        try
        {
            await _service.InsertCliente(LerFormulario());
            await DisplayAlertAsync("Sucesso", "Cliente cadastrado!", "OK");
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
            await _service.UpdateCliente(LerFormulario());
            await DisplayAlertAsync("Sucesso", "Cliente alterado!", "OK");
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
            await _service.DeleteCliente(codigo);
            await DisplayAlertAsync("Sucesso", "Cliente excluído!", "OK");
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
        if (e.CurrentSelection.FirstOrDefault() is CCliente c)
        {
            txCodigo.Text = c.CodigoCliente.ToString();
            txNome.Text = c.Nome;
            txRG.Text = c.RG.ToString();
            txTelefone.Text = c.Telefone;

            cvLista.SelectedItem = null;
        }
    }
}
