using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BattlePartyMode
{
	[BinarySerializable]
	public class BattlePartyFilterDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<Func<BattlePartyModeDescription>> _003COptions_003Ek__BackingField;

		public IReadOnlyList<Func<BattlePartyModeDescription>> Options
		{
			[CompilerGenerated]
			get
			{
				return _003COptions_003Ek__BackingField;
			}
		}

		public BattlePartyFilterDescription(string id, int index, IReadOnlyList<Func<BattlePartyModeDescription>> options)
			: base(null, 0)
		{
		}

		public bool Match(BattlePartyModeDescription partyMode)
		{
			return false;
		}
	}
}
