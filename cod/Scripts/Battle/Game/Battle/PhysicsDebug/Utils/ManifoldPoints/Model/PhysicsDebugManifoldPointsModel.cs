using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Data;
using Models.Physics.Utils;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Model
{
	public class PhysicsDebugManifoldPointsModel
	{
		public int AddManifoldPoint(ref PhysicsDebugManifoldData data, [In][IsReadOnly] ref ManifoldPoint manifoldPoint)
		{
			return 0;
		}

		public void ClearManifoldPoints(ref PhysicsDebugManifoldData data)
		{
		}

		public void OnDrawGizmos(ref PhysicsDebugManifoldData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 linearVelocity, [In][IsReadOnly] ref Vector3 angularVelocity)
		{
		}
	}
}
