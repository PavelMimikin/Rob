using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Game.Battle.EntityModel.Cargo;
using Models.References.Cargo;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle
{
	public class CargoViewDescriptions : ViewDescriptions<CargoDescription, CargoViewDescription>
	{
		[SerializeField]
		private AssetReference _cargoSlotPrefab;

		[field: SerializeField]
		public LocalizedString SellPrice { get; private set; }

		[field: SerializeField]
		public Event TakeEvent { get; private set; }

		[field: SerializeField]
		public Event DropEvent { get; private set; }

		[field: SerializeField]
		public Event TrunkTakeEvent { get; private set; }

		[field: SerializeField]
		public long TriggerMarkerTime { get; private set; }

		[field: SerializeField]
		public Sprite CargoIcon { get; private set; }

		public PooledLoadedComponentContent<CargoSlotView> CargoSlot { get; private set; }

		protected override void AfterDeserialize()
		{
		}
	}
}
