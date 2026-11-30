using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Utils.Builder.Content.Grass.Scripts.Data;
using Utils.Grass.Scripts.Data;

namespace Utils.Grass.Scripts
{
	[Serializable]
	public class GrassConfig : ILoadedContentScope, ISerializationCallbackReceiver
	{
		[field: SerializeField]
		public List<AssetReferenceT<PrototypeViewDescription>> PrototypesRef { get; private set; }

		[field: SerializeField]
		public AssetReferenceT<GrassData> GrassDataRef { get; set; }

		public ILoadedContent[] Content { get; private set; }

		public NotInstantiateLoadedContent<GrassData> GrassDataContent { get; set; }

		public NotInstantiateLoadedContent<PrototypeViewDescription>[] PrototypesContent { get; set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
