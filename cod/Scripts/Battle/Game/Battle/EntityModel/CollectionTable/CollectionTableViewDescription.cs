using System;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Models.References.Collection;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.CollectionTable
{
	[Serializable]
	public class CollectionTableViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
	{
		[SerializeField]
		private AssetReference _prefab;

		[field: SerializeField]
		public IdentifiedProperty<CollectionTableDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public ILoadedContent[] Content { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public LoadedComponentContent<CollectionTableView> View { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
