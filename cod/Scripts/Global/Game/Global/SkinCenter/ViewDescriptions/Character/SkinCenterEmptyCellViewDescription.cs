using System;
using Content.ContentWrappers;
using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[Serializable]
	public class SkinCenterEmptyCellViewDescription : ISkinCenterCellViewDescription, IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReferenceSprite _icon;

		[field: SerializeField]
		public string Id { get; private set; }

		public LocalizedString Name
		{
			get
			{
				return null;
			}
		}

		public bool Empty
		{
			get
			{
				return false;
			}
		}

		public RarityItem Rare
		{
			get
			{
				return RarityItem.NoRare;
			}
		}

		public NotInstantiateLoadedContent<Sprite> Sprite { get; private set; }

		public LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData)
		{
			return null;
		}

		public bool CanInteractWithSkin()
		{
			return false;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
