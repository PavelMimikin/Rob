using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.PhysicsScene;
using Models.Models.ShotEvents;
using Models.Models.VigilantNpc;
using Models.References.Location.LocationTraders;

namespace Models.Models.VigilantNpcs
{
	public class VigilantNpcsModel
	{
		private readonly List<VigilantNpcModel> _models;

		[CompilerGenerated]
		private readonly ShotEventsModel _003CShotEvents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShotEventsModel _003CMeleeHitEvents_003Ek__BackingField;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public VigilantNpcModel this[int index]
		{
			get
			{
				return null;
			}
		}

		public VigilantNpcModel this[LocationNpcDescription description]
		{
			get
			{
				return null;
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

		public ShotEventsModel MeleeHitEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeHitEvents_003Ek__BackingField;
			}
		}

		public VigilantNpcsModel(ReferenceMapData<LocationNpcDescription, VigilantNpcData> data, ReadOnlyEnum<LocationNpcDescription> npcDescriptions)
		{
		}

		public void Reset(PhysicsSceneModel physicsSceneModel)
		{
		}
	}
}
