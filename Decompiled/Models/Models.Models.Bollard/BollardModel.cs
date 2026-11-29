using Framework.Replication.Data.Primitive;
using Models.Data.Bollard;
using Models.References.Bollard;
using Models.References.KinematicObject;

namespace Models.Models.Bollard;

public class BollardModel
{
	private readonly IPrimitiveData<KinematicObjectMovementStateDescription> _state;

	private readonly IPrimitiveData<long> _cooldownTs;

	public LocationBollardDescription Description { get; }

	public KinematicObjectMovementStateDescription State => null;

	public long CooldownTs
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public BollardModel(BollardData data, LocationBollardDescription description)
	{
	}
}
