using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Content.ContentWrappers
{
	public class NotInstantiateLoadedContent<T> : LoadedContent<T>, INotInstantiateContent<T>, ILoadedContent where T : Object
	{
		public NotInstantiateLoadedContent(AssetReference reference, LoadFlags loadFlags = LoadFlags.None)
			: base((AssetReference)null, LoadFlags.None)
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
