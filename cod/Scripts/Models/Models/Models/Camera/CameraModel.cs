using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.ShotEvents;
using Models.Physics.PhysicsBodies;
using Models.References.Camera;

namespace Models.Models.Camera
{
	public class CameraModel
	{
		private readonly IPrimitiveData<bool> _isBroken;

		private readonly IPrimitiveData<int> _progress;

		private readonly IPrimitiveData<long> _alarmTs;

		[CompilerGenerated]
		private readonly LocationCameraDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotEventsModel _003CShotEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CZoneTriggerBodies_003Ek__BackingField;

		public LocationCameraDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public ShotEventsModel ShotEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CShotEvents_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> ZoneTriggerBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CZoneTriggerBodies_003Ek__BackingField;
			}
		}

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
}
