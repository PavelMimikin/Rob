using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using Models.References.Weapon;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class WeaponSkinViewDescription : ISkinCenterCellViewDescription, IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReferenceSprite _icon;

		[SerializeField]
		private WeaponSkinModificationViewDescription[] _weapons;

		[field: SerializeField]
		public IdentifiedProperty<WeaponSkinDescription> Identified { get; private set; }

		public string Id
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

		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public NotInstantiateLoadedContent<Sprite> Sprite { get; private set; }

		public IReadOnlyList<WeaponSkinModificationViewDescription> Weapons
		{
			get
			{
				return null;
			}
		}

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
