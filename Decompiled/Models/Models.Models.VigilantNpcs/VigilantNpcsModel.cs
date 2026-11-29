using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.PhysicsScene;
using Models.Models.ShotEvents;
using Models.Models.VigilantNpc;
using Models.References.Location.LocationTraders;

namespace Models.Models.VigilantNpcs;

public class VigilantNpcsModel
{
	private readonly List<VigilantNpcModel> _models;

	public int Count => 0;

	public VigilantNpcModel this[int index] => null;

	public VigilantNpcModel this[LocationNpcDescription description] => null;

	public ShotEventsModel ShotEvents { get; }

	public ShotEventsModel MeleeHitEvents { get; }

	public VigilantNpcsModel(ReferenceMapData<LocationNpcDescription, VigilantNpcData> data, ReadOnlyEnum<LocationNpcDescription> npcDescriptions)
	{
	}

	public void Reset(PhysicsSceneModel physicsSceneModel)
	{
	}
}
