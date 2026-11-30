using System;
using UnityEngine;

namespace Utils.ShinySSRR.Runtime.Extension.AdditionalProperties
{
	[Serializable]
	public class ReflectionMaterialProperty
	{
		public string OriginalName;

		public string TargetName;

		public ReflectionMaterialPropertyType Type;

		public void ApplyToMaterial(Material originalMaterial, Material reflectionMaterial)
		{
		}
	}
}
