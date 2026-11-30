using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarBonnetToTrunkCollisionDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CCanTurnAnotherCarWheels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CWheelsCanBeTurned_003Ek__BackingField;

		public bool CanTurnAnotherCarWheels
		{
			[CompilerGenerated]
			get
			{
				return _003CCanTurnAnotherCarWheels_003Ek__BackingField;
			}
		}

		public bool WheelsCanBeTurned
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelsCanBeTurned_003Ek__BackingField;
			}
		}

		public CarBonnetToTrunkCollisionDescription(string id, int index, bool canTurnAnotherCarWheels, bool wheelsCanBeTurned)
			: base(null, 0)
		{
		}
	}
}
