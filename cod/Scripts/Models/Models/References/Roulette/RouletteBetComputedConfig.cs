using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models;

namespace Models.References.Roulette
{
	public class RouletteBetComputedConfig
	{
		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, HashSet<RouletteBetDescription>> _003CBetsByField_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxPlayersPerTable_003Ek__BackingField;

		public ReadOnly.Dictionary<int, HashSet<RouletteBetDescription>> BetsByField
		{
			[CompilerGenerated]
			get
			{
				return _003CBetsByField_003Ek__BackingField;
			}
		}

		public int MaxPlayersPerTable
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxPlayersPerTable_003Ek__BackingField;
			}
		}

		public RouletteBetComputedConfig(global::Models.Models.References references)
		{
		}
	}
}
