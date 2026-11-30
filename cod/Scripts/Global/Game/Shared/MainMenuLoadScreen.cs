namespace Game.Shared
{
	public class MainMenuLoadScreen : ILoadScreen
	{
		public bool NeedWaitReady
		{
			get
			{
				return false;
			}
		}

		public override string ToString()
		{
			return null;
		}
	}
}
