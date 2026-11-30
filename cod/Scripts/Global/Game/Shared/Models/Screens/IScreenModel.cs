namespace Game.Shared.Models.Screens
{
	public interface IScreenModel
	{
		ScreenState ScreenState { get; set; }

		IntentionScreen Intention { get; set; }

		bool IsVisible { get; }
	}
}
