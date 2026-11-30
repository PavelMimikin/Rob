using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Water
{
	[BinarySerializable]
	public class WaterZoneEntityDescription
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WaterZoneDescription _003CDescription_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public WaterZoneDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public WaterZoneEntityDescription(int entityId, WaterZoneDescription description)
		{
		}
	}
}
