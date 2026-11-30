using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class SuicideConfig
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<UserTargetBattleDescription>> _003CLazyTargetBattles_003Ek__BackingField;

		public Lazy<IReadOnlyList<UserTargetBattleDescription>> LazyTargetBattles
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyTargetBattles_003Ek__BackingField;
			}
		}

		public IReadOnlyList<UserTargetBattleDescription> TargetBattles
		{
			get
			{
				return null;
			}
		}

		public SuicideConfig(Lazy<IReadOnlyList<UserTargetBattleDescription>> lazyTargetBattles)
		{
		}
	}
}
