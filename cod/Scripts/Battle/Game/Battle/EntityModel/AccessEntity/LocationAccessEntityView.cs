using System;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.AccessEntity
{
	[Serializable]
	public class LocationAccessEntityView
	{
		[SerializeField]
		public int EntityId;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public AccessEntityView AccessEntityView { get; private set; }

		public LocationAccessEntityView(int entityId, AccessEntityView view, TargetObjectView targetObjectView)
		{
		}
	}
}
