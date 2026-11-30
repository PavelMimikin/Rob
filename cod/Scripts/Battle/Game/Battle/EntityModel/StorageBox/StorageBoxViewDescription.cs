using System;
using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.EntityModel.StorageBox.Views;
using Models.References.Storage;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.StorageBox
{
	[Serializable]
	public class StorageBoxViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _prefab;

		[field: SerializeField]
		public IdentifiedProperty<StorageDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public Switch WwiseSwitch { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		public LoadedComponentContent<StorageBoxView> View { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
