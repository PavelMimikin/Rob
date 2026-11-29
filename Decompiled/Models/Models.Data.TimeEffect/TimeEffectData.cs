using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.TimeEffect;

namespace Models.Data.TimeEffect;

public class TimeEffectData : CompositeData
{
	public IPrimitiveData<TimeEffectDescription> Effect { get; }

	public IPrimitiveData<long> StartTs { get; }
}
