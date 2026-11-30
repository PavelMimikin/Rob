using System;
using System.Runtime.CompilerServices;
using Models.References.Grenade;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory
{
	[BinarySerializable]
	public class ThrowableItemDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<ThrowableItemTypeDescription> _003CTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTakeInTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCastTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPostCastTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<GrenadeDescription> _003CGrenadeFunc_003Ek__BackingField;

		public Func<ThrowableItemTypeDescription> TypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTypeFunc_003Ek__BackingField;
			}
		}

		public ThrowableItemTypeDescription Type
		{
			get
			{
				return null;
			}
		}

		public long TakeInTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeInTime_003Ek__BackingField;
			}
		}

		public long CastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCastTime_003Ek__BackingField;
			}
		}

		public long PostCastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CPostCastTime_003Ek__BackingField;
			}
		}

		public Func<GrenadeDescription> GrenadeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenadeFunc_003Ek__BackingField;
			}
		}

		public GrenadeDescription Grenade
		{
			get
			{
				return null;
			}
		}

		public bool IsGrenade
		{
			get
			{
				return false;
			}
		}

		public ThrowableItemDescription(string id, int index, Func<ThrowableItemTypeDescription> typeFunc, long takeInTime, long castTime, long postCastTime, Func<GrenadeDescription> grenadeFunc)
			: base(null, 0)
		{
		}
	}
}
