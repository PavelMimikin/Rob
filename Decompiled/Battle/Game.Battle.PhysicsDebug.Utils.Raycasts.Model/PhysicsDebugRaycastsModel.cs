using Game.Battle.PhysicsDebug.Utils.Raycasts.Data;
using Models.Physics.Collections.Data;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.Utils.Raycasts.Model;

public class PhysicsDebugRaycastsModel
{
	private PhysicsLinkedListData<PhysicsDebugRaycastData> _raycasts;

	public int AddRaycast(in Vector3 from, in Vector3 to, bool isContact)
	{
		return 0;
	}

	public void ClearRaycasts()
	{
	}

	public void OnDrawGizmos()
	{
	}
}
