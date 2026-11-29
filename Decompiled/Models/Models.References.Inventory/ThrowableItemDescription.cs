using System;
using Models.References.Grenade;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class ThrowableItemDescription : MyEnumItem
{
	public Func<ThrowableItemTypeDescription> TypeFunc { get; }

	public ThrowableItemTypeDescription Type => null;

	public long TakeInTime { get; }

	public long CastTime { get; }

	public long PostCastTime { get; }

	public Func<GrenadeDescription> GrenadeFunc { get; }

	public GrenadeDescription Grenade => null;

	public bool IsGrenade => false;

	public ThrowableItemDescription(string id, int index, Func<ThrowableItemTypeDescription> typeFunc, long takeInTime, long castTime, long postCastTime, Func<GrenadeDescription> grenadeFunc)
		: base(null, 0)
	{
	}
}
