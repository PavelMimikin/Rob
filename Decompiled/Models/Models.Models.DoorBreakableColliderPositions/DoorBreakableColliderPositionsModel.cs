using System.Collections.Generic;
using System.Numerics;

namespace Models.Models.DoorBreakableColliderPositions;

public class DoorBreakableColliderPositionsModel
{
	private readonly Dictionary<int, Vector3> _values;

	public Vector3 this[int index] => default;

	public DoorBreakableColliderPositionsModel(Dictionary<int, Vector3> values)
	{
	}
}
