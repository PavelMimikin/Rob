using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class SectorCenterConfig
	{
		[CompilerGenerated]
		private readonly bool _003CMatchmakingEnabled_003Ek__BackingField;

		public bool MatchmakingEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CMatchmakingEnabled_003Ek__BackingField;
			}
		}

		public SectorCenterConfig(bool matchmakingEnabled)
		{
		}
	}
}
