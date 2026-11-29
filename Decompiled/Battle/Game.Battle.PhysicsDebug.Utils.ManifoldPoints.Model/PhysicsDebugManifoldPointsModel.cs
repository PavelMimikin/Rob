using Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Data;
using Models.Physics.Utils;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Model;

public class PhysicsDebugManifoldPointsModel
{
	public int AddManifoldPoint(ref PhysicsDebugManifoldData data, in ManifoldPoint manifoldPoint)
	{
		return 0;
	}

	public void ClearManifoldPoints(ref PhysicsDebugManifoldData data)
	{
	}

	public void OnDrawGizmos(ref PhysicsDebugManifoldData data, in Vector3 position, in Vector3 linearVelocity, in Vector3 angularVelocity)
	{
	}
}
