using System.Runtime.CompilerServices;
using Models.Data.Vehicle;
using Models.Models.OwnedItemsModel;
using Models.Models.SelectedVehicles;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Models.PlayerVehicles
{
	public class PlayerVehiclesModel
	{
		[CompilerGenerated]
		private readonly IOwnedItemsModel<CarDescription> _003COwnedCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<HelicopterDescription> _003COwnedHelicopters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SelectedVehiclesModel<CarSlotDescription, CarDescription> _003CSelectedCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SelectedVehiclesModel<HelicopterSlotDescription, HelicopterDescription> _003CSelectedHelicopters_003Ek__BackingField;

		public IOwnedItemsModel<CarDescription> OwnedCars
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedCars_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<HelicopterDescription> OwnedHelicopters
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedHelicopters_003Ek__BackingField;
			}
		}

		public SelectedVehiclesModel<CarSlotDescription, CarDescription> SelectedCars
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedCars_003Ek__BackingField;
			}
		}

		public SelectedVehiclesModel<HelicopterSlotDescription, HelicopterDescription> SelectedHelicopters
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedHelicopters_003Ek__BackingField;
			}
		}

		public PlayerVehiclesModel(PlayerVehiclesData data)
		{
		}

		public void Clear()
		{
		}
	}
}
