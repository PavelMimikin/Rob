using System.Numerics;
using Framework.Replication.Data.Primitive;
using Models.Models.DescriptionModel;
using Models.Models.PlotVehicleModelAdapter;
using Models.References.Plot;

namespace Models.Models.PlotVehicleTransformModel;

public class PlotVehicleTransformModel<TPlotVehicleSlotDescription, TVehicleDescription> : IPlotVehicleTransformModel
{
	private readonly DescriptionModel<LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> _descriptionModel;

	private readonly IPrimitiveData<TVehicleDescription> _vehicleData;

	private readonly IPlotVehicleModelAdapter<TVehicleDescription> _plotVehicleModelAdapter;

	private TVehicleDescription Vehicle => default;

	public Vector3 SlotPosition => default;

	public Quaternion SlotOrientation => default;

	public PlotVehicleTransformModel(DescriptionModel<LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> descriptionModel, IPrimitiveData<TVehicleDescription> vehicleData, IPlotVehicleModelAdapter<TVehicleDescription> plotVehicleModelAdapter)
	{
	}

	public Vector3 GetVehiclePivotPosition()
	{
		return default;
	}

	public Vector3 GetVehicleTrunkPosition()
	{
		return default;
	}
}
