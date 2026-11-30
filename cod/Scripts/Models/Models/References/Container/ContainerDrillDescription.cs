using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.Container
{
	[BinarySerializable]
	public class ContainerDrillDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CCanBeDrilled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDrillTime_003Ek__BackingField;

		public bool CanBeDrilled
		{
			[CompilerGenerated]
			get
			{
				return _003CCanBeDrilled_003Ek__BackingField;
			}
		}

		public long DrillTime
		{
			[CompilerGenerated]
			get
			{
				return _003CDrillTime_003Ek__BackingField;
			}
		}

		public ContainerDrillDescription(string id, int index, bool canBeDrilled, long drillTime)
			: base(null, 0)
		{
		}
	}
}
