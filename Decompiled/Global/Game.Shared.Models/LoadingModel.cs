namespace Game.Shared.Models;

public class LoadingModel
{
	public ILoadScreen CurrentLoadScreen { get; set; }

	public ILoadScreen NeedLoadScreen { get; set; }

	public LoadingState State { get; set; }

	public bool HasScreen => false;

	public bool IsVisible => false;
}
