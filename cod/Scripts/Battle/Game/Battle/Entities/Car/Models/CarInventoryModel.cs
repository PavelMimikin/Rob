using System.Runtime.CompilerServices;
using Models.Models.PrimitiveModel;
using Models.References.Car;

namespace Game.Battle.Entities.Car.Models
{
	public class CarInventoryModel
	{
		private readonly IPrimitiveModel<bool> _hasCargo;

		private readonly IPrimitiveModel<bool> _hasFreeCargoSlot;

		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsRented_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public CarDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool IsRented
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRented_003Ek__BackingField;
			}
		}

		public bool HasCargo
		{
			get
			{
				return false;
			}
		}

		public bool HasFreeCargoSlot
		{
			get
			{
				return false;
			}
		}

		public CarInventoryModel(int carId, CarDescription description, IPrimitiveModel<bool> hasCargo, IPrimitiveModel<bool> hasFreeCargoSlot, bool isRented)
		{
		}
	}
}
