using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.GrenadeDestroy;
using Models.Models.GrenadeFlyPhysics;
using Models.Models.GrenadeInitialize;
using Models.Models.GrenadeOwner;
using Models.Models.GrenadeTransform;
using Models.Models.GrenadeTrigger;
using Models.Models.PrimitiveModel;
using Models.Models.TimelineDataModel;
using Models.Models.Velocity;
using Models.References.Grenade;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Models.Models.Grenade
{
	public class GrenadeModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadeDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadeInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadeDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadeTransformModel _003CTransform_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VelocityModel _003CSourceVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CSourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadeFlyPhysicsModel _003CFlyPhysics_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CTriggerTimerEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadeTriggerModel _003CTrigger_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CPeriodsCounter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CRemoveTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadeOwnerModel _003COwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimelineDataModel<GrenadeTimelineData> _003CTimelineData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineSnapshotsData<GrenadeTimelineData> _003CSnapshots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimelineExtrapolationsData<GrenadeTimelineData> _003CExtrapolation_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public GrenadeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public GrenadeInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public GrenadeDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public GrenadeTransformModel Transform
		{
			[CompilerGenerated]
			get
			{
				return _003CTransform_003Ek__BackingField;
			}
		}

		public VelocityModel SourceVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CSourceVelocity_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> SourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSourceTs_003Ek__BackingField;
			}
		}

		public GrenadeFlyPhysicsModel FlyPhysics
		{
			[CompilerGenerated]
			get
			{
				return _003CFlyPhysics_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> TriggerTimerEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CTriggerTimerEndTs_003Ek__BackingField;
			}
		}

		public GrenadeTriggerModel Trigger
		{
			[CompilerGenerated]
			get
			{
				return _003CTrigger_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> PeriodsCounter
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriodsCounter_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> RemoveTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveTs_003Ek__BackingField;
			}
		}

		public GrenadeOwnerModel Owner
		{
			[CompilerGenerated]
			get
			{
				return _003COwner_003Ek__BackingField;
			}
		}

		public ITimelineDataModel<GrenadeTimelineData> TimelineData
		{
			[CompilerGenerated]
			get
			{
				return _003CTimelineData_003Ek__BackingField;
			}
		}

		public TimelineSnapshotsData<GrenadeTimelineData> Snapshots
		{
			[CompilerGenerated]
			get
			{
				return _003CSnapshots_003Ek__BackingField;
			}
		}

		public TimelineExtrapolationsData<GrenadeTimelineData> Extrapolation
		{
			[CompilerGenerated]
			get
			{
				return _003CExtrapolation_003Ek__BackingField;
			}
		}

		public GrenadeModel(int id, GrenadeData data, TimelineSnapshotsData<GrenadeTimelineData> timelineSnapshotsData, TimelineExtrapolationsData<GrenadeTimelineData> timelineExtrapolationsData)
		{
		}
	}
}
