namespace UnityEngine.Localization
{
	internal static class PlaymodeState
	{
		public static bool IsChangingPlayMode
		{
			get
			{
				return false;
			}
		}

		public static bool IsPlayingOrWillChangePlaymode
		{
			get
			{
				return false;
			}
		}

		public static bool IsPlaying
		{
			get
			{
				return false;
			}
		}
	}
}
