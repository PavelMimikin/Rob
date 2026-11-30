using UnityEngine;

namespace LODGroupQuality
{
	internal class CreateMaterialStrategy : MaterialStrategy
	{
		public override Material CreateInstance(Material material)
		{
			return null;
		}

		public override void DestroyInstance(Material material)
		{
		}
	}
}
