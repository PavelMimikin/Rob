using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Game.Global.SkinCenter.View;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class WeaponSkinModificationViewDescription : ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		[HideInInspector]
		public string Id;

		[SerializeField]
		private AssetReference _weaponReference;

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

		public LoadedComponentContent<WeaponMaterialView> Weapon { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
