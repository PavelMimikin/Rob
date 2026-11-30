using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugShotsData
	{
		[CompilerGenerated]
		private readonly Dictionary<long, ShotDebugInfoPair> _003CShots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SortedSet<long> _003CTicks_003Ek__BackingField;

		public Dictionary<long, ShotDebugInfoPair> Shots
		{
			[CompilerGenerated]
			get
			{
				return _003CShots_003Ek__BackingField;
			}
		}

		public SortedSet<long> Ticks
		{
			[CompilerGenerated]
			get
			{
				return _003CTicks_003Ek__BackingField;
			}
		}

		public void Clear()
		{
		}
	}
}
