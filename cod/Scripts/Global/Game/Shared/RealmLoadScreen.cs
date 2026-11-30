namespace Game.Shared
{
	public class RealmLoadScreen : ILoadScreen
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
