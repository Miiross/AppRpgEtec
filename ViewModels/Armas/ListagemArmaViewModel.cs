using System.Collections.ObjectModel;
using AppRpgEtec.Models;
using AppRpgEtec.Services.Armas;

namespace AppRpgEtec.ViewModels.Armas;

public class ListagemArmaViewModel : BaseViewModel
{
	private ArmaService aService;
	public ObservableCollection<Arma> Armas { get; set; }
	public ListagemArmaViewModel()
	{
		string token = Preferences.Get("UsuarioToken", string.Empty);
		aService = new ArmaService(token);
		Armas = new ObservableCollection<Arma>();

		_ = ObterArma();
	}

	public async Task ObterArma()
	{
		try
		{
			Armas = await aService.GetArmasAsync();
			OnPropertyChanged(nameof(Armas));
		}
		catch (Exception ex)
		{
			await Application.Current.MainPage.DisplayAlert("Ops", ex.Message + " Detalhes: " + ex.InnerException, "Ok");

		}
	}
}