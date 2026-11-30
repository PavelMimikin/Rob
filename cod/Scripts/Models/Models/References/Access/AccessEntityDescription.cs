using System;
using System.Runtime.CompilerServices;
using Models.References.GrandHeist;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Access
{
	[BinarySerializable]
	public class AccessEntityDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CCastTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAccessGettingDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAccessResetDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CAccessResetCopSalaryReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CAccessItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<GrandHeistDescription> _003CGrandHeistDescriptionFunc_003Ek__BackingField;

		public long CastTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCastTime_003Ek__BackingField;
			}
		}

		public long AccessGettingDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessGettingDuration_003Ek__BackingField;
			}
		}

		public long AccessResetDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessResetDuration_003Ek__BackingField;
			}
		}

		public int AccessResetCopSalaryReward
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessResetCopSalaryReward_003Ek__BackingField;
			}
		}

		public Func<InventoryItemDescription> AccessItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription AccessItem
		{
			get
			{
				return null;
			}
		}

		public Func<GrandHeistDescription> GrandHeistDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CGrandHeistDescriptionFunc_003Ek__BackingField;
			}
		}

		public GrandHeistDescription GrandHeistDescription
		{
			get
			{
				return null;
			}
		}

		public AccessEntityDescription(string id, int index, long castTime, long accessGettingDuration, long accessResetDuration, int accessResetCopSalaryReward, Func<InventoryItemDescription> accessItemFunc, Func<GrandHeistDescription> grandHeistDescriptionFunc)
			: base(null, 0)
		{
		}
	}
}
