using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class SkinCenterCryptoCoinsViewDescription : ISkinCenterCellViewDescription, IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReferenceSprite _icon;

		[SerializeField]
		private AssetReferenceT<Transform> _model;

		[field: SerializeField]
		public IdentifiedProperty<SkinCenterCryptoCoinsTierDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public int MinCryptoCoins { get; private set; }

		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public bool Empty
		{
			get
			{
				return false;
			}
		}

		public NotInstantiateLoadedContent<Sprite> Sprite { get; private set; }

		public LoadedComponentContent<Transform> Model { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		public LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData)
		{
			return null;
		}

		public bool CanInteractWithSkin()
		{
			return false;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
