using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.PointOfInterest;

namespace Models.Data;

public class PointOfInterestData : CompositeData
{
	public LocationPointOfInterestDescription Description { get; }

	public IPrimitiveData<long> CooldownEndTs { get; }

	public IPrimitiveData<bool> DamageSoundToggle { get; }

	public IPrimitiveData<bool> ItemSoundToggle { get; }

	public PointOfInterestData(LocationPointOfInterestDescription description)
	{
	}
}
