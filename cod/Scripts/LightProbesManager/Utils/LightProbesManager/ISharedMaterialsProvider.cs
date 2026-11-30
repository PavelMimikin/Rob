using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.LightProbesManager
{
	public interface ISharedMaterialsProvider
	{
		static readonly List<Material> ReusedMaterialsList;

		event Action MaterialsUpdated;

		List<Material> GetMaterials();

		static ISharedMaterialsProvider()
		{
		}
	}
}
