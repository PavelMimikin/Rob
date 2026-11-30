using Framework.Core.BinaryStream;

namespace Models.References.MainMenuExit
{
	public static class MainMenuExitConfigBinarySerializer
	{
		public static void WriteMainMenuExitConfig(this IBinaryWriteStream stream0, MainMenuExitConfig value)
		{
		}

		public static bool TryReadMainMenuExitConfig(this IBinaryReadStream stream0, out MainMenuExitConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
