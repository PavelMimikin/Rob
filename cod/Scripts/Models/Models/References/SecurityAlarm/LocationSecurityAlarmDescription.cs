using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.SecurityAlarm
{
	[BinarySerializable]
	public class LocationSecurityAlarmDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public LocationSecurityAlarmDescription(string id, int index, int entityId)
			: base(null, 0)
		{
		}
	}
}
