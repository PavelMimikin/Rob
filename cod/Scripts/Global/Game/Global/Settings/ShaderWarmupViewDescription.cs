using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.Settings
{
	[Serializable]
	public class ShaderWarmupViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReferenceT<ShaderVariantCollection> _collection;

		[field: SerializeField]
		public IdentifiedProperty<ShaderWarmupCombinationDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public ShaderVariantCollectionContent Collection { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		private void CreateCollection()
		{
		}
	}
}
