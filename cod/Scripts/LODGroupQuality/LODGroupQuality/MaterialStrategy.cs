using UnityEngine;

namespace LODGroupQuality
{
	public abstract class MaterialStrategy
	{
		public abstract Material CreateInstance(Material material);

		public abstract void DestroyInstance(Material material);
	}
}
