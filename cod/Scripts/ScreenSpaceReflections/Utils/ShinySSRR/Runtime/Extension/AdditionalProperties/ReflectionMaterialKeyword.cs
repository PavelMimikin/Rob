using System;
using UnityEngine;

namespace Utils.ShinySSRR.Runtime.Extension.AdditionalProperties
{
	[Serializable]
	public class ReflectionMaterialKeyword
	{
		public string Name;

		public bool Enable;

		public void ApplyToMaterial(Material reflectionMaterial)
		{
		}
	}
}
