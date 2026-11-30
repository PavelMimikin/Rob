using Content.Disposable;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Content.ContentWrappers
{
	public class InstantiateLoadedContent<T> : LoadedContent<T>, IInstantiateContent<T>, IDisposeBehavior<T> where T : Object
	{
		public InstantiateLoadedContent(AssetReference reference, LoadFlags loadFlags = LoadFlags.None)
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

		void IDisposeBehavior<T>.Dispose(IDisposableContent<T> content)
		{
		}
	}
}
