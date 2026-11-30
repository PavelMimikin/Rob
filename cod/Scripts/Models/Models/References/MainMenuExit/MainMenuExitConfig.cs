using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.MainMenuExit
{
	[BinarySerializable]
	public class MainMenuExitConfig
	{
		[CompilerGenerated]
		private readonly long _003CExitTimeByAfk_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CExitTimeInsideEnemyPlot_003Ek__BackingField;

		public long ExitTimeByAfk
		{
			[CompilerGenerated]
			get
			{
				return _003CExitTimeByAfk_003Ek__BackingField;
			}
		}

		public long ExitTimeInsideEnemyPlot
		{
			[CompilerGenerated]
			get
			{
				return _003CExitTimeInsideEnemyPlot_003Ek__BackingField;
			}
		}

		public MainMenuExitConfig(long exitTimeByAfk, long exitTimeInsideEnemyPlot)
		{
		}
	}
}
