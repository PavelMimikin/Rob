using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Game.Battle.Builder;
using Models.References.CargoExchangeWorkbench;
using UI;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder
{
	public class CargoExchangeWorkbenchViewDescriptions : ViewDescriptions<CargoExchangeWorkbenchDescription, CargoExchangeWorkbenchViewDescription>, ILoadedContentScope
	{
		[Header("Vfx")]
		[SerializeField]
		private AssetReference _exchangeVfx;

		[field: SerializeField]
		public Event CargoPlacing { get; private set; }

		[field: SerializeField]
		public Event CargoExchangeProcess { get; private set; }

		[field: SerializeField]
		public Event CargoExchangingFinish { get; private set; }

		[field: Header("Take Attention")]
		[field: SerializeField]
		public LocalizedString TakeAttentionTitle { get; private set; }

		[field: SerializeField]
		public Text TakeAttentionDescription { get; private set; }

		[field: SerializeField]
		public GroupsOrderList GroupsOrder { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription AdditionalSlotUpgradeSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription SpeedupUpgradeSlot { get; private set; }

		public PooledLoadedComponentContent<ParticleSystem> ExchangeCargoParticles { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		protected override void AfterDeserialize()
		{
		}

		private void OnValidate()
		{
		}
	}
}
