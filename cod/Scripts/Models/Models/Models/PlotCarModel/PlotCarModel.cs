using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.CarUpgradesSlots;
using Models.Models.PlotCarDestroy;
using Models.Models.PlotCarInitialize;
using Models.Models.PlotVehicleModel;
using Models.Models.PlotVehicleModelAdapter;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.Car;

namespace Models.Models.PlotCarModel
{
	public class PlotCarModel : PlotVehicleModel<PlotCarSlotDescription, CarDescription>, IPlotCarModel, IPlotVehicleModel<PlotCarSlotDescription, CarDescription>, IPlotVehicleModel
	{
		[CompilerGenerated]
		private readonly PlotCarInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotCarDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsHoodOpened_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarUpgradesSlotsModel _003CUpgradesSlots_003Ek__BackingField;

		public PlotCarInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public PlotCarDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsHoodOpened
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHoodOpened_003Ek__BackingField;
			}
		}

		public CarUpgradesSlotsModel UpgradesSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesSlots_003Ek__BackingField;
			}
		}

		public PlotCarModel(PlotCarData data)
			: base((PlotVehicleData<CarDescription>)null, (IPlotVehicleModelAdapter<CarDescription>)null)
		{
		}
	}
}
