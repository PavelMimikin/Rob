using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle
{
	[BinarySerializable]
	public class VehicleInteractDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CSubscribeOffsetDistance_003Ek__BackingField;

		public float SubscribeOffsetDistance
		{
			[CompilerGenerated]
			get
			{
				return _003CSubscribeOffsetDistance_003Ek__BackingField;
			}
		}

		public VehicleInteractDescription(string id, int index, float subscribeOffsetDistance)
			: base(null, 0)
		{
		}
	}
}
