namespace Game.Shared.Models.Screens
{
	public class ScreenModel : IScreenModel
	{
		public ScreenState ScreenState { get; set; }

		public IntentionScreen Intention { get; set; }

		public bool IsVisible
		{
			get
			{
				return false;
			}
		}
	}
}
