using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.CashWithdrawal;
using Models.Models.ShotEvents;
using Models.Physics.PhysicsBodies;
using Models.References.Location.LocationTraders;
using Models.References.VigilantNpc;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.VigilantNpc
{
	public class VigilantNpcModel
	{
		private const int _emptyId = -1;

		private readonly IPrimitiveData<VigilantNpcStateDescription> _state;

		private readonly IPrimitiveData<int> _progress;

		private readonly IPrimitiveData<long> _callTs;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CZoneTriggerBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationNpcDescription _003CLocationNpcDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationVigilantNpcDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventsSet<int> _003CCriminalIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotEventsModel _003CShotEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotEventsModel _003CMeleeHitEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CashWithdrawalEventModel _003CCashWithdrawalEventToggle_003Ek__BackingField;

		public HashSet<PhysicsBodyId> ZoneTriggerBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CZoneTriggerBodies_003Ek__BackingField;
			}
		}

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

		public LocationNpcDescription LocationNpcDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationNpcDescription_003Ek__BackingField;
			}
		}

		public LocationVigilantNpcDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IEventsSet<int> CriminalIds
		{
			[CompilerGenerated]
			get
			{
				return _003CCriminalIds_003Ek__BackingField;
			}
		}

		public bool HasCriminalsInsideZone
		{
			get
			{
				return false;
			}
		}

		public bool HasCopsInsideZone { get; set; }

		public int CallCharacterInitiator { get; private set; }

		public ShotEventsModel ShotEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CShotEvents_003Ek__BackingField;
			}
		}

		public ShotEventsModel MeleeHitEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeHitEvents_003Ek__BackingField;
			}
		}

		public CashWithdrawalEventModel CashWithdrawalEventToggle
		{
			[CompilerGenerated]
			get
			{
				return _003CCashWithdrawalEventToggle_003Ek__BackingField;
			}
		}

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
}
