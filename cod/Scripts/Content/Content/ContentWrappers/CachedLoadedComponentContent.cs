using Content.Disposable;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Content.ContentWrappers
{
	public class CachedLoadedComponentContent<T> : LoadedContent<GameObject>, IComponentInstantiateContent<T>, IInstantiateContent<T>, IDisposeBehavior<T> where T : Component
	{
		private IDisposableContent<T> _disposableContent;

		private GameObject _content;

		private Transform _contentTransform;

		private bool _initVisible;

		public CachedLoadedComponentContent(AssetReference reference, LoadFlags flags = LoadFlags.None)
			: base((AssetReference)null, LoadFlags.None)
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

		private IDisposableContent<T> CreateDisposableContent(GameObject content)
		{
			return null;
		}

		void IDisposeBehavior<T>.Dispose(IDisposableContent<T> content)
		{
		}

		protected override void AfterLoad()
		{
		}

		protected override void AfterUnload()
		{
		}
	}
}
