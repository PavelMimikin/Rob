namespace UnityEngine.Rendering.Universal
{
	public static class URP2D_GraphicsExtensions
	{
		public static SpriteMaskInteraction GetSpriteMaskInteraction(this MeshRenderer meshRenderer)
		{
			return (SpriteMaskInteraction)0;
		}

		public static SpriteMaskInteraction GetSpriteMaskInteraction(this SkinnedMeshRenderer skinnedMeshRenderer)
		{
			return (SpriteMaskInteraction)0;
		}

		public static void SetSpriteMaskInteraction(this MeshRenderer meshRenderer, SpriteMaskInteraction maskInteraction)
		{
		}

		public static void SetSpriteMaskInteraction(this SkinnedMeshRenderer skinnedMeshRenderer, SpriteMaskInteraction maskInteraction)
		{
		}
	}
}
