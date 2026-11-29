using System;
using Models.References.Battle;
using Models.References.Location;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class BattleSettingsDescription : MyEnumItem
{
	public Func<LocationCharacterSlotsDescription> CharacterSlotsFunc { get; }

	public LocationCharacterSlotsDescription CharacterSlots => null;

	public Func<PlayerRoleDescription> StartRoleFunc { get; }

	public PlayerRoleDescription StartRole => null;

	public int MaxCopsCount { get; }

	public BattleSettingsDescription(string id, int index, Func<LocationCharacterSlotsDescription> characterSlotsFunc, Func<PlayerRoleDescription> startRoleFunc, int maxCopsCount)
		: base(null, 0)
	{
	}
}
