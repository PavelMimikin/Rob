using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MoneyWorkbench
{
	[BinarySerializable]
	public class MoneyWorkbenchUpgradeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<MoneyWorkbenchSpeedupUpgradeDescription> _003CSpeedupDescriptionFunc_003Ek__BackingField;

		public MoneyWorkbenchSpeedupUpgradeDescription SpeedupDescription
		{
			get
			{
				return null;
			}
		}

		public Func<MoneyWorkbenchSpeedupUpgradeDescription> SpeedupDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupDescriptionFunc_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchUpgradeDescription(string id, int index, Func<MoneyWorkbenchSpeedupUpgradeDescription> speedupDescriptionFunc)
			: base(null, 0)
		{
		}
	}
}
