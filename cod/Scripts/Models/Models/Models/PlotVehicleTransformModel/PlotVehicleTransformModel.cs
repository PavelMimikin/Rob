using System.Numerics;
using Framework.Replication.Data.Primitive;
using Models.Models.DescriptionModel;
using Models.Models.PlotVehicleModelAdapter;
using Models.References.Plot;

namespace Models.Models.PlotVehicleTransformModel
{
	public class PlotVehicleTransformModel<TPlotVehicleSlotDescription, TVehicleDescription> : IPlotVehicleTransformModel
	{
		private readonly DescriptionModel<LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> _descriptionModel;

		private readonly IPrimitiveData<TVehicleDescription> _vehicleData;

		private readonly IPlotVehicleModelAdapter<TVehicleDescription> _plotVehicleModelAdapter;

		private TVehicleDescription Vehicle
		{
			get
			{
				return default(TVehicleDescription);
			}
		}

		public Vector3 SlotPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		public Quaternion SlotOrientation
		{
			get
			{
				return default(Quaternion);
			}
		}

		public PlotVehicleTransformModel(DescriptionModel<LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> descriptionModel, IPrimitiveData<TVehicleDescription> vehicleData, IPlotVehicleModelAdapter<TVehicleDescription> plotVehicleModelAdapter)
		{
		}

		public Vector3 GetVehiclePivotPosition()
		{
			return default(Vector3);
		}

		public Vector3 GetVehicleTrunkPosition()
		{
			return default(Vector3);
		}
	}
}
