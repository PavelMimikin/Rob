using System.Runtime.CompilerServices;
using Game.Battle.Entities.Plot.VehicleBench;
using Models.Models.PlotHelicopterGarage;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class HelicopterBenchSlotsModel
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

		public HelicopterBenchSlotsModel(int id, PlotHelicopterGarageModel helicopterGarage)
		{
		}
	}
}
