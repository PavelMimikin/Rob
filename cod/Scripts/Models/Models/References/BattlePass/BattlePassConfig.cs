using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.BattlePass
{
	[BinarySerializable]
	public class BattlePassConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsEnabled_003Ek__BackingField;

		public int MaxPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxPoints_003Ek__BackingField;
			}
		}

		public bool IsEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEnabled_003Ek__BackingField;
			}
		}

		public BattlePassConfig(int maxPoints, bool isEnabled)
		{
		}
	}
}
