using Framework.Replication.Data.Primitive;
using Models.Models.PrimitiveModel;
using Models.References.Character;

namespace Models.Models.Sprint;

public class SprintModel
{
	private readonly IPrimitiveData<long> _endTs;

	private readonly IPrimitiveModel<bool> _isActive;

	private readonly IPrimitiveData<long> _cooldownEndTs;

	private readonly long _transitionTime;

	private readonly long _cooldownTime;

	public long TransitionEndTs => 0L;

	public bool IsActive => false;

	public bool IsCooldown => false;

	public long CooldownEndTs => 0L;

	public bool IsInTransition => false;

	public SprintModel(IPrimitiveData<long> endTs, IPrimitiveModel<bool> isActive, IPrimitiveData<long> cooldownEndTs, BattleCharacterConfig config)
	{
	}

	public void Start(long now)
	{
	}

	public void Stop()
	{
	}

	private void SetTransitionEndTs(long now)
	{
	}

	public void StopTransition()
	{
	}

	public void StartCooldown(long now)
	{
	}

	public void StopCooldown()
	{
	}
}
