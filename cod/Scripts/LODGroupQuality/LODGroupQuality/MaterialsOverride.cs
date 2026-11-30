using System.Collections.Generic;
using UnityEngine;

namespace LODGroupQuality
{
	public class MaterialsOverride
	{
		private readonly Dictionary<MaterialInstanceProvider.MaterialIndex, Material> _materialOverrides;

		internal MaterialsOverride(Dictionary<MaterialInstanceProvider.MaterialIndex, Material> materialOverrides)
		{
		}

		public bool TryGetOverride(MaterialInstanceProvider.MaterialIndex materialIndex, out Material material)
		{
			material = null;
			return false;
		}
	}
}
