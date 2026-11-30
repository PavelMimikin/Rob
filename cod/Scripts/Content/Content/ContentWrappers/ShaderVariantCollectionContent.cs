using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Content.ContentWrappers
{
	public class ShaderVariantCollectionContent : LoadedContent<ShaderVariantCollection>, INotInstantiateContent<ShaderVariantCollection>, ILoadedContent
	{
		public ShaderVariantCollectionContent(AssetReference reference, LoadFlags loadFlags = LoadFlags.None)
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
