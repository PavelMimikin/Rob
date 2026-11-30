using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Game.Battle.EntityModel.Container;
using Models.References.Container;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Containers
{
	public class ContainersViewDescriptions : ViewDescriptions<ContainerDescription, ContainerViewDescription>
	{
		[SerializeField]
		private AssetReference _drill;

		[field: SerializeField]
		public Event OpenContainerLoot { get; private set; }

		[field: SerializeField]
		public Event LockContainer { get; private set; }

		[field: SerializeField]
		public Event DrillContainer { get; private set; }

		[field: SerializeField]
		public Event TakeOffDrill { get; private set; }

		public PooledLoadedComponentContent<ContainerDrillView> DrillView { get; private set; }

		protected override void AfterDeserialize()
		{
		}
	}
}
