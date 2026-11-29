using System;
using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BattlePartyMode;

[BinarySerializable]
public class BattlePartyFilterDescription : MyEnumItem
{
	public IReadOnlyList<Func<BattlePartyModeDescription>> Options { get; }

	public BattlePartyFilterDescription(string id, int index, IReadOnlyList<Func<BattlePartyModeDescription>> options)
		: base(null, 0)
	{
	}

	public bool Match(BattlePartyModeDescription partyMode)
	{
		return false;
	}
}
