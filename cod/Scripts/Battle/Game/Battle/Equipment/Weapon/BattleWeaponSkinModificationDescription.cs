using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Equipment.Weapon
{
	[Serializable]
	public class BattleWeaponSkinModificationDescription
	{
		[Serializable]
		public class ModelReference : ISerializationCallbackReceiver, ILoadedContentScope
		{
			[SerializeField]
			private AssetReference _weaponReference;

			[CompilerGenerated]
			private readonly ILoadedContent[] _003CContent_003Ek__BackingField;

			public PooledLoadedComponentContent<CharacterWeaponView> Weapon { get; private set; }

			public ILoadedContent[] Content
			{
				[CompilerGenerated]
				get
				{
					return _003CContent_003Ek__BackingField;
				}
			}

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

			[CompilerGenerated]
			private readonly List<NotInstantiateLoadedContent<Material>> _003CMaterials_003Ek__BackingField;

			public List<NotInstantiateLoadedContent<Material>> Materials
			{
				[CompilerGenerated]
				get
				{
					return _003CMaterials_003Ek__BackingField;
				}
			}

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
}
