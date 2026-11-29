using System.Collections.Generic;
using Models.Models.BreakableColliderSet;

namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableColliderSetEntityModel : EntityModel
{
	public BreakableColliderSetModel ServerModel { get; }

	public HashSet<int> VehicleCollisionsIndexes { get; }

	public BreakableColliderSetEntityModel(int id, BreakableColliderSetModel serverModel)
		: base(0)
	{
	}
}
