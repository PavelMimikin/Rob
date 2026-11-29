using Framework.Replication.EnumItem;
using Models.Data;
using Models.Models.BreachStateEntity;
using Models.Models.DescriptionModel;
using Models.Models.InteractableObjectOpened;
using Models.Models.PlotVehicleModelAdapter;
using Models.Models.PlotVehicleSlotCollidersModel;
using Models.Models.PlotVehicleTransformModel;
using Models.Models.PrimitiveModel;
using Models.References.Plot;

namespace Models.Models.PlotVehicleModel;

public abstract class PlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription> : IPlotVehicleModel<TPlotVehicleSlotDescription, TVehicleDescription>, IPlotVehicleModel where TVehicleDescription : class, IEnumItem
{
	private readonly PlotVehicleData<TVehicleDescription> _data;

	private readonly IPlotVehicleModelAdapter<TVehicleDescription> _plotVehicleModelAdapter;

	public DescriptionModel<LocationVehicleSlotDescription<TPlotVehicleSlotDescription>> DescriptionModel { get; }

	public int Id => 0;

	public LocationVehicleSlotDescription<TPlotVehicleSlotDescription> Description => null;

	public bool HasVehicle => false;

	public bool HasTrunk => false;

	public bool IsVehicleSpawned
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool HasColliders => false;

	public TVehicleDescription VehicleDescription => null;

	public IPlotVehicleTransformModel TransformModel { get; }

	public IPlotVehicleSlotCollidersModel CollidersModel { get; }

	public InteractableObjectOpenedModel TrunkOpenedModel { get; }

	public IPrimitiveModel<bool> IsTrunkEmpty { get; }

	public IPrimitiveModel<bool> HasFreeCargoSlot { get; }

	public IPrimitiveModel<bool> HasCargo { get; }

	public BreachStateEntityModel TrunkBreachModel { get; }

	protected PlotVehicleModel(PlotVehicleData<TVehicleDescription> data, IPlotVehicleModelAdapter<TVehicleDescription> plotVehicleModelAdapter)
	{
	}

	public void SetVehicle(TVehicleDescription vehicleDescription)
	{
	}

	public void Clear()
	{
	}
}
