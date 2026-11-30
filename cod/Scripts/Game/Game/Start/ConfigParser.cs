using Network.Config;

namespace Game.Start
{
	public class ConfigParser
	{
		private const string PlatformAlias = "windows";

		public bool Validate(GameConfigDto dto, out string error)
		{
			error = null;
			return false;
		}

		public GameConfig Parse(GameConfigDto dto)
		{
			return null;
		}
	}
}
