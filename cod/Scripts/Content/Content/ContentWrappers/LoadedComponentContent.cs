using Content.Disposable;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Content.ContentWrappers
{
	public class LoadedComponentContent<T> : LoadedContent<GameObject>, IComponentInstantiateContent<T>, IInstantiateContent<T>, IDisposeBehavior<T> where T : Component
	{
		public LoadedComponentContent(AssetReference reference, LoadFlags loadFlags = LoadFlags.None)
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
