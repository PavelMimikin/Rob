using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References;

namespace Models.Models.SafeDoor;

public class SafeDoorModel
{
	private readonly IPrimitiveData<bool> _isUnlocked;

	private readonly IPrimitiveData<long> _unlockEndTs;

	private readonly IPrimitiveData<bool> _isWaitingForTransition;

	public SafeDoorDescription Description { get; }

	public bool ShouldSwitchState { get; set; }

	public bool IsUnlocked => false;

	public bool IsUnlockInProcess => false;

	public long UnlockEndTs => 0L;

	public bool IsWaitingForTransition
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public SafeDoorModel(SafeDoorData data, SafeDoorDescription description)
	{
	}

	public void StartUnlock(long now)
	{
	}

	public void StopUnlock()
	{
	}

	public void FinishUnlock()
	{
	}

	public void Lock()
	{
	}

	public void Reset()
	{
	}
}
