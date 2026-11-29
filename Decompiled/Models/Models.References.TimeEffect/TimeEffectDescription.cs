using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.TimeEffect;

[BinarySerializable]
public class TimeEffectDescription : MyEnumItem
{
	public Func<TimeEffectTypeDescription> TypeFunc { get; }

	public TimeEffectTypeDescription Type => null;

	public long Period { get; }

	public int TicksCount { get; }

	public long TotalDuration { get; }

	public int Health { get; }

	public bool IsHealth { get; }

	public TimeEffectDescription(string id, int index, Func<TimeEffectTypeDescription> typeFunc, long period, int ticksCount, int health)
		: base(null, 0)
	{
	}
}
