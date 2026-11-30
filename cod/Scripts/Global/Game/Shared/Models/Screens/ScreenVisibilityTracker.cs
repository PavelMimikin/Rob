namespace Game.Shared.Models.Screens
{
	public class ScreenVisibilityTracker
	{
		public bool IsVisible { get; private set; }

		public bool IsOpened { get; private set; }

		public bool IsClosed { get; private set; }

		public void Update(bool isVisible)
		{
		}
	}
}
