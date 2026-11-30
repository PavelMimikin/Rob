using System;
using System.Collections.Generic;
using LODGroupQuality;
using UnityEngine;
using Utils.LightProbesManager;

namespace Game.Global
{
	[Serializable]
	public class MaterialInstanceWrapper : ISharedMaterialsProvider
	{
		[field: SerializeField]
		public MaterialInstanceProvider MaterialInstanceProvider { get; private set; }

		public event Action MaterialsUpdated
		{
			add
			{
			}
			remove
			{
			}
		}

		public List<Material> GetMaterials()
		{
			return null;
		}
	}
}
