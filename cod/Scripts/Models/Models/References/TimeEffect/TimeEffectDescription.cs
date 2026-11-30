using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.TimeEffect
{
	[BinarySerializable]
	public class TimeEffectDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<TimeEffectTypeDescription> _003CTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTicksCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTotalDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CHealth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHealth_003Ek__BackingField;

		public Func<TimeEffectTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeFunc_003Ek__BackingField;
			}
		}

		public TimeEffectTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public long Period
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriod_003Ek__BackingField;
			}
		}

		public int TicksCount
		{
			[CompilerGenerated]
			get
			{
				return _003CTicksCount_003Ek__BackingField;
			}
		}

		public long TotalDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CTotalDuration_003Ek__BackingField;
			}
		}

		public int Health
		{
			[CompilerGenerated]
			get
			{
				return _003CHealth_003Ek__BackingField;
			}
		}

		public bool IsHealth
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHealth_003Ek__BackingField;
			}
		}

		public TimeEffectDescription(string id, int index, Func<TimeEffectTypeDescription> typeFunc, long period, int ticksCount, int health)
			: base(null, 0)
		{
		}
	}
}
