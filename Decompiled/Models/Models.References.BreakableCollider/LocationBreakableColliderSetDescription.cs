using System;
using System.Collections.Generic;
using Models.MathUtils;
using Models.References.HideObject;
using References.Attributes;

namespace Models.References.BreakableCollider;

[BinarySerializable]
public class LocationBreakableColliderSetDescription
{
	public Func<BreakableColliderSetDescription> DescriptionFunc { get; }

	public BreakableColliderSetDescription Description => null;

	public AABB ResetZoneAabb { get; }

	public Lazy<IReadOnlyList<LocationHideObjectDescription>> HideObjectsLazy { get; }

	public IReadOnlyList<LocationHideObjectDescription> HideObjects => null;

	public LocationBreakableColliderSetDescription(Func<BreakableColliderSetDescription> descriptionFunc, AABB resetZoneAabb, Lazy<IReadOnlyList<LocationHideObjectDescription>> hideObjectsLazy)
	{
	}

	public static LocationBreakableColliderSetDescription New(BreakableColliderSetDescription description, AABB resetZoneAabb, IReadOnlyList<LocationHideObjectDescription> hideObjects)
	{
		return null;
	}
}
