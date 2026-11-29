using System.Collections.Generic;
using Core.Updater;
using Models.References.Location;
using Models.RegularGrid;

namespace Game.Battle.Target;

public class InteractAreasNearPlayerModel
{
	public int GeneratorGridId;

	public Models.RegularGrid.RegularGrid DynamicInteractAreaTargetEntitiesRegularGrid { get; }

	public HashSet<InteractAreasTargetObject> InteractAreasNearToPlayer { get; }

	public Dictionary<int, InteractAreasTargetObject> TargetByGridId { get; }

	public Dictionary<InteractAreasTargetObject, IDisposableUpdater> RegularGridUpdaters { get; }

	public InteractAreasNearPlayerModel(LocationDescription locationDescription)
	{
	}
}
