using System;
using Content.ContentWrappers;
using Models.Models.Realm;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Realm.Sectors
{
	[Serializable]
	public class RealmGridViewDescription : ISerializationCallbackReceiver
	{
		[SerializeField]
		private int _realmVersion;

		public RealmVersion RealmVersion
		{
			get
			{
				return default(RealmVersion);
			}
		}

		[field: SerializeField]
		private AssetReference Prefab { get; set; }

		public LoadedComponentContent<RealmGridView> Content { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
