namespace Game.Start
{
	public static class StartGameErrorCodeUtils
	{
		public static StartGameErrorCategory GetCategory(this StartGameErrorCode code)
		{
			return StartGameErrorCategory.None;
		}

		public static string ToDisplayText(this StartGameErrorCode code)
		{
			return null;
		}
	}
}
