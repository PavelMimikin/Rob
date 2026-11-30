namespace Game.Shared
{
	public class BattleLoadScreen : ILoadScreen
	{
		private byte[] SessionGuid { get; set; }

		public bool NeedWaitReady
		{
			get
			{
				return false;
			}
		}

		public void SetSessionGuid(byte[] sessionGuid)
		{
		}

		public static bool MatchesSession(ILoadScreen screen, byte[] sessionGuid)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		private bool Equals(BattleLoadScreen other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
