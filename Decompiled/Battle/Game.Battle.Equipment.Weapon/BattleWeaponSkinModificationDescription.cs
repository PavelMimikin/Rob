using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Equipment.Weapon;

[Serializable]
public class BattleWeaponSkinModificationDescription
{
	[Serializable]
	public class ModelReference : ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _weaponReference;

		public PooledLoadedComponentContent<CharacterWeaponView> Weapon { get; private set; }

		public ILoadedContent[] Content { get; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}

	[Serializable]
	public class MaterialReference : ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference[] _materialReferences;

		public List<NotInstantiateLoadedContent<Material>> Materials { get; }

		public ILoadedContent[] Content { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}

	[SerializeField]
	[HideInInspector]
	public string Id;

	[field: SerializeField]
	public ModelReference ModelContent { get; private set; }

	[field: SerializeField]
	public MaterialReference MaterialContent { get; private set; }
}
