using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.SettlementBuilding;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Realm.SettlementBuilding
{
	[Serializable]
	public class SettlementBuildingViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReferenceT<Sprite> _sprite;

		[field: SerializeField]
		public IdentifiedProperty<SettlementBuildingDescription> Identified { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString SettlerBonus { get; private set; }

		[field: SerializeField]
		public LocalizedString OwnerBonus { get; private set; }

		public NotInstantiateLoadedContent<Sprite> Icon { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public void OnAfterDeserialize()
		{
		}

		public void OnBeforeSerialize()
		{
		}
	}
}
