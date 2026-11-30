using Content.Disposable;
using Content.PoolCallbackReceiver;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Content.ContentWrappers
{
	public class PooledLoadedComponentContent<T> : LoadedContent<GameObject>, IComponentInstantiateContent<T>, IInstantiateContent<T>, IDisposeBehavior<T> where T : Component
	{
		private readonly int _count;

		private readonly IPoolCallbackReceiver _callbackReceiver;

		private PoolRegistry _pool;

		private GameObject ReferenceValue
		{
			get
			{
				return null;
			}
		}

		public PooledLoadedComponentContent(AssetReference reference, int count, IPoolCallbackReceiver callbackReceiver, LoadFlags loadFlags = LoadFlags.None)
			: base((AssetReference)null, LoadFlags.None)
		{
		}

		protected override void AfterLoad()
		{
		}

		protected override void AfterUnload()
		{
		}

		public IDisposableContent<T> Generate()
		{
			return null;
		}

		public IDisposableContent<T> Generate(Transform parent)
		{
			return null;
		}

		public IDisposableContent<T> Generate(Vector3 position, Quaternion rotation, Transform parent = null)
		{
			return null;
		}

		private IDisposableContent<T> GetOrGenerateItem()
		{
			return null;
		}

		private IDisposableContent<T> GetOrGenerateItem(Transform parent)
		{
			return null;
		}

		private IDisposableContent<T> GetOrGenerateItem(Vector3 position, Quaternion rotation, Transform parent)
		{
			return null;
		}

		private IDisposableContent<T> CreateDisposableContent(GameObject go)
		{
			return null;
		}

		void IDisposeBehavior<T>.Dispose(IDisposableContent<T> content)
		{
		}
	}
}
