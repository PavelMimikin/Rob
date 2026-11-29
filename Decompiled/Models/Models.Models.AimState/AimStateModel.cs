using Framework.Replication.Data.Primitive;
using Models.Models.Sprint;
using Models.References;

namespace Models.Models.AimState;

public class AimStateModel
{
	private readonly IPrimitiveData<long> _stateEndTs;

	private readonly IPrimitiveData<AimStateDescription> _state;

	private readonly IPrimitiveData<long> _cooldownEndTs;

	public long EndTs => 0L;

	public AimStateDescription State => null;

	public bool IsCooldownActive => false;

	public long CooldownEndTs => 0L;

	public AimStateModel(IPrimitiveData<long> stateEndTs, IPrimitiveData<AimStateDescription> state, IPrimitiveData<long> cooldownEndTs)
	{
	}

	public void Set(long endTs, AimStateDescription state)
	{
	}

	public void Clear()
	{
	}

	public bool CheckStart(SprintModel sprint)
	{
		return false;
	}

	public void SetCooldown(long value)
	{
	}

	public void UnsetCooldown()
	{
	}
}
