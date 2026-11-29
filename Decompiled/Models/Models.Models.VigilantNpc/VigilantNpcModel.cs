using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.CashWithdrawal;
using Models.Models.ShotEvents;
using Models.Physics.PhysicsBodies;
using Models.References.Location.LocationTraders;
using Models.References.VigilantNpc;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.VigilantNpc;

public class VigilantNpcModel
{
	private const int _emptyId = -1;

	private readonly IPrimitiveData<VigilantNpcStateDescription> _state;

	private readonly IPrimitiveData<int> _progress;

	private readonly IPrimitiveData<long> _callTs;

	public HashSet<PhysicsBodyId> ZoneTriggerBodies { get; }

	public PhysicsBodyId BodyId { get; set; }

	public VigilantNpcStateDescription State
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int Progress
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public long CallEndTs
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public long CallCooldownTs { get; set; }

	public long EndAlarmTs { get; set; }

	public LocationNpcDescription LocationNpcDescription { get; }

	public LocationVigilantNpcDescription Description { get; }

	public IEventsSet<int> CriminalIds { get; }

	public bool HasCriminalsInsideZone => false;

	public bool HasCopsInsideZone { get; set; }

	public int CallCharacterInitiator { get; private set; }

	public ShotEventsModel ShotEvents { get; }

	public ShotEventsModel MeleeHitEvents { get; }

	public CashWithdrawalEventModel CashWithdrawalEventToggle { get; }

	public long HandsUpEndTs { get; private set; }

	public VigilantNpcModel(VigilantNpcData data, LocationNpcDescription locationNpcDescription, ShotEventsModel shotEvents, ShotEventsModel meleeHitEvents)
	{
	}

	public void SetDefaultState()
	{
	}

	public void SetDead()
	{
	}

	public void HandsUp(long endTs)
	{
	}

	public void StartCall(int callCharacterInitiator)
	{
	}

	public void StopCall()
	{
	}
}
