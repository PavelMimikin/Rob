using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.ShotEvents;
using Models.Physics.PhysicsBodies;
using Models.References.Camera;

namespace Models.Models.Camera;

public class CameraModel
{
	private readonly IPrimitiveData<bool> _isBroken;

	private readonly IPrimitiveData<int> _progress;

	private readonly IPrimitiveData<long> _alarmTs;

	public LocationCameraDescription Description { get; }

	public ShotEventsModel ShotEvents { get; }

	public HashSet<PhysicsBodyId> ZoneTriggerBodies { get; }

	public bool IsBroken
	{
		get
		{
			return false;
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

	public long AlarmTs
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public int AlarmInitiatorEntityId { get; set; }

	public CameraModel(CameraData data, LocationCameraDescription description, ShotEventsModel shotEvents)
	{
	}

	public void Reset()
	{
	}
}
