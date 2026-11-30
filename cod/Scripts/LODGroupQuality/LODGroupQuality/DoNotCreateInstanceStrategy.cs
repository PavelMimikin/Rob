using UnityEngine;

namespace LODGroupQuality
{
	internal class DoNotCreateInstanceStrategy : MaterialStrategy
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
