using System.Collections.Generic;
using Models.Data;
using Models.Models.BreakableCollider;
using Models.Models.BreakableColliderBreakEvents;
using Models.Models.BreakableColliderHits;
using Models.Models.BreakableColliderSetBodies;
using Models.Models.BreakableColliderSetDestroy;
using Models.Models.BreakableColliderSetInitialize;
using Models.Models.ShotEvents;
using Models.References.BreakableCollider;

namespace Models.Models.BreakableColliderSet;

public class BreakableColliderSetModel
{
	public int Id { get; }

	public BreakableColliderSetDescription Description { get; }

	public BreakableColliderSetInitializeModel Initialize { get; }

	public BreakableColliderSetDestroyModel Destroy { get; }

	public BreakableColliderSetBodiesModel Bodies { get; }

	public ShotEventsModel ShotEvents { get; }

	public BreakableColliderBreakEventsModel BreakEvents { get; }

	public IReadOnlyList<BreakableColliderModel> BreakableColliderModels { get; }

	public BreakableColliderHitsModel<LocationBreakableColliderDescription> Hits { get; }

	public BreakableColliderSetModel(int id, BreakableColliderSetData data)
	{
	}
}
