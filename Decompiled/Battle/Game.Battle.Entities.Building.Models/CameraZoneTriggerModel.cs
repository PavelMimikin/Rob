using System.Collections.Generic;
using Models.Physics.PhysicsBodies;

namespace Game.Battle.Entities.Building.Models;

public class CameraZoneTriggerModel
{
	public HashSet<PhysicsBodyId> Bodies { get; }

	public bool IsTrigger { get; set; }

	public CameraZoneTriggerModel(HashSet<PhysicsBodyId> bodies)
	{
	}
}
