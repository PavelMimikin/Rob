using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.PlotHelicopterDestroy;
using Models.Models.PlotHelicopterInitialize;
using Models.Models.PlotVehicleModel;
using Models.Models.PlotVehicleModelAdapter;
using Models.References;
using Models.References.Helicopter;

namespace Models.Models.PlotHelicopter
{
	public class PlotHelicopterModel : PlotVehicleModel<PlotHelicopterSlotDescription, HelicopterDescription>, IPlotVehicleModel<PlotHelicopterSlotDescription, HelicopterDescription>, IPlotVehicleModel
	{
		[CompilerGenerated]
		private readonly PlotHelicopterInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotHelicopterDestroyModel _003CDestroyModel_003Ek__BackingField;

		public PlotHelicopterInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public PlotHelicopterDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public PlotHelicopterModel(PlotHelicopterData data)
			: base((PlotVehicleData<HelicopterDescription>)null, (IPlotVehicleModelAdapter<HelicopterDescription>)null)
		{
		}
	}
}
