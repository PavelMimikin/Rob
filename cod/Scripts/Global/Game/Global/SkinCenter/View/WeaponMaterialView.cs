using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LODGroupQuality;
using UnityEngine;
using Utils.LightProbesManager;

namespace Game.Global.SkinCenter.View
{
	public class WeaponMaterialView : MonoBehaviour, ISharedMaterialsProvider
	{
		[SerializeField]
		private MaterialInstanceProvider _materialsInstanceProvider;

		private readonly List<Material> _materialInstances;

		private readonly List<Material> _skinMaterials;

		private MaterialsOverride _materialsOverride;

		[field: SerializeField]
		[field: HideInInspector]
		public List<Renderer> RenderersToSkin { get; private set; }

		[field: SerializeField]
		[field: HideInInspector]
		public List<int> MaterialApplyIndices { get; private set; }

		public event Action MaterialsUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void SetSkinMaterial(Material material, int index)
		{
		}

		public void UnsetSkinMaterials()
		{
		}

		private void SetSkinMaterialStraightforward(Material material, int index)
		{
		}

		private void SetSkinMaterialViaMaterialInstanceProvider(Material material, int index)
		{
		}

		private void ApplyMaterialsOverride()
		{
		}

		private void PutMaterial(Material material, int index, out Material materialInstance)
		{
			materialInstance = null;
		}

		private void EnsureCapacity<T>(List<T> list, int count)
		{
		}

		private Range GetRange(int index)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Range);
		}

		private void ReapplyMaterials()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void DestroyMaterialInstances()
		{
		}

		public List<Material> GetMaterials()
		{
			return null;
		}
	}
}
