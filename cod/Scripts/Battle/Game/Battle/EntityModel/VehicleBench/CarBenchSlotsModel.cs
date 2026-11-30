using System.Runtime.CompilerServices;
using Game.Battle.Entities.Plot.VehicleBench;
using Models.Models.PlotCarGarage;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class CarBenchSlotsModel
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IVehicleBenchSlotModel[] _003CSlots_003Ek__BackingField;

		private int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public IVehicleBenchSlotModel[] Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public CarBenchSlotsModel(int id, PlotCarGarageModel carGarage)
		{
		}
	}
}
