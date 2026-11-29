using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data;

public class RealmAssetsValuesData : CompositeData
{
	public IPrimitiveData<int> ClearCash { get; }

	public IPrimitiveData<int> ThingValue { get; }

	public IPrimitiveData<int> VehicleValue { get; }

	public IPrimitiveData<int> ImmovableValue { get; }

	public IPrimitiveData<int> VendorTreeValue { get; }

	public IPrimitiveData<int> LandValue { get; }

	public IPrimitiveData<int> ClanValue { get; }

	public IPrimitiveData<int> BribeValue { get; }

	public IPrimitiveData<bool> IsVipActive { get; }
}
