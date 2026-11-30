using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.SecurityPanel
{
	[BinarySerializable]
	public class SecurityPanelDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CRepairTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CHackTime_003Ek__BackingField;

		public long RepairTime
		{
			[CompilerGenerated]
			get
			{
				return _003CRepairTime_003Ek__BackingField;
			}
		}

		public long HackTime
		{
			[CompilerGenerated]
			get
			{
				return _003CHackTime_003Ek__BackingField;
			}
		}

		public SecurityPanelDescription(string id, int index, long repairTime, long hackTime)
			: base(null, 0)
		{
		}
	}
}
