using Game.Shared;

namespace Game.Global
{
	public class StartGameLoadScreen : ILoadScreen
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
