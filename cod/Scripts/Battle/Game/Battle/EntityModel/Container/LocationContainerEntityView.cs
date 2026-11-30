using System;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.Container
{
	[Serializable]
	public class LocationContainerEntityView
	{
		[SerializeField]
		public int EntityId;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public ContainerEntityView ContainerEntityView { get; private set; }

		public LocationContainerEntityView(int entityId, ContainerEntityView view, TargetObjectView targetObjectViewLevelEditor)
		{
		}
	}
}
