using Framework.Replication.Data.Primitive;

namespace Models.Models.VehicleSlot;

public class VehicleSlotModel<TVehicleSlotDescription, TVehicle>
{
	public TVehicleSlotDescription Description { get; }

	public TVehicle Vehicle
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public bool IsEmpty => false;

	public IPrimitiveData<TVehicle> Data { get; }

	public VehicleSlotModel(TVehicleSlotDescription description, IPrimitiveData<TVehicle> data)
	{
	}
}
