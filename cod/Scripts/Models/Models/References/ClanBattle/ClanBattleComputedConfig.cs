using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models;
using Models.References.Location;

namespace Models.References.ClanBattle
{
	public class ClanBattleComputedConfig
	{
		[CompilerGenerated]
		private readonly IReadOnlyDictionary<ClanConquestObjectTypeDescription, LocationDescription> _003CLocationsByClanConquestObjects_003Ek__BackingField;

		public IReadOnlyDictionary<ClanConquestObjectTypeDescription, LocationDescription> LocationsByClanConquestObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationsByClanConquestObjects_003Ek__BackingField;
			}
		}

		public ClanBattleComputedConfig(global::Models.Models.References references)
		{
		}
	}
}
