using System;
using System.Collections.Generic;
using System.Numerics;
using References.Attributes;

namespace Models.References.Door;

[BinarySerializable]
public class DoorPartDescription
{
	public Vector3 Position { get; }

	public IReadOnlyList<DoorColliderDescription> Colliders { get; }

	public Lazy<IReadOnlyList<DoorBreakableColliderDescription>> BreakableCollidersCollection { get; }

	public IReadOnlyList<DoorBreakableColliderDescription> BreakableColliders => null;

	public DoorPartDescription(Vector3 position, IReadOnlyList<DoorColliderDescription> colliders, Lazy<IReadOnlyList<DoorBreakableColliderDescription>> breakableCollidersCollection)
	{
	}
}
