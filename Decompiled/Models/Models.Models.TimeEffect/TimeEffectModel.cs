using Framework.Replication.Data.Primitive;
using Models.Data.TimeEffect;
using Models.References.TimeEffect;

namespace Models.Models.TimeEffect;

public class TimeEffectModel
{
	private readonly IPrimitiveData<TimeEffectDescription> _effect;

	private readonly IPrimitiveData<long> _startTs;

	private long _tickEndTs;

	public bool IsActive => false;

	public TimeEffectDescription Effect => null;

	public long EndTs => 0L;

	public long TickEndTs => 0L;

	public TimeEffectModel(TimeEffectData data)
	{
	}

	public void Start(TimeEffectDescription effect, long now)
	{
	}

	public void Tick()
	{
	}

	public void Stop()
	{
	}
}
