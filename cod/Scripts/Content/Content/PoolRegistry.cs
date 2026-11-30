using System.Collections.Generic;
using Content.PoolCallbackReceiver;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Content
{
	public class PoolRegistry
	{
		private class Pool
		{
			public Transform Parent;

			public GameObject Template;

			public Queue<GameObject> Content;

			public int ReferenceCount;

			public IPoolCallbackReceiver CallbackReceiver;
		}

		private readonly Dictionary<string, Pool> _pooledContent;

		internal bool Exists(AssetReference reference)
		{
			return false;
		}

		internal void Prepare(AssetReference reference, Object asset, Transform parent, IEnumerable<GameObject> content, IPoolCallbackReceiver callbackReceiver)
		{
		}

		internal void IncrementReference(AssetReference reference)
		{
		}

		internal void DecrementReference(AssetReference reference)
		{
		}

		internal void Put(AssetReference reference, GameObject content)
		{
		}

		internal GameObject Take(AssetReference reference)
		{
			return null;
		}

		internal GameObject Take(AssetReference reference, Transform parent)
		{
			return null;
		}

		internal GameObject Take(AssetReference reference, Vector3 position, Quaternion rotation, Transform parent)
		{
			return null;
		}
	}
}
