using System;
using UnityEngine.AddressableAssets;
using UnityEngine.U2D;

namespace Content
{
	[Serializable]
	public class SpriteAtlasResolution
	{
		public AssetReferenceT<SpriteAtlas> SpriteAtlasReference;

		public int ResolutionHeight;
	}
}
