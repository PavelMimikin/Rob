using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.Models.WaterZone;
using Models.Physics.PhysicsBodies;

namespace Models.Models.WorldWaterZonesModel;

public interface IWorldWaterZonesModel
{
	int Count { get; }

	void Add(WaterZoneModel waterZone);

	void Remove(WaterZoneModel waterZone);

	void Clear();

	bool TryGetOBB(PhysicsBodyId bodyId, out OBB obb);

	void OverlapsQuery(in Vector3 min, in Vector3 max, bool excludeDecorative, List<PhysicsBodyId> result);

	bool IntersectionTest(PhysicsBodyId bodyId, bool useCachedContactsFromPhysics, bool excludeDecorative, out WaterZoneModel result);
}
