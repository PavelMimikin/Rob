using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.PointOfInterest;

namespace Models.Models.PointOfInterest;

public class PointOfInterestModel
{
	private readonly IPrimitiveData<long> _cooldownEndTsData;

	private readonly IPrimitiveData<bool> _damageSoundToggleData;

	private readonly IPrimitiveData<bool> _itemSoundToggleData;

	private long _lastItemSoundTickIndex;

	private long _lastDamageSoundTickIndex;

	public LocationPointOfInterestDescription Description { get; }

	public long CooldownEndTs => 0L;

	public bool DamageSoundToggle => false;

	public bool ItemSoundToggle => false;

	public PointOfInterestModel(PointOfInterestData data)
	{
	}

	public bool IsOnCooldown(long now)
	{
		return false;
	}

	public void SetCooldownEndTs(long cooldownEndTs)
	{
	}

	public void ToggleItemSound(long tickIndex)
	{
	}

	public void ToggleDamageSound(long tickIndex)
	{
	}
}
