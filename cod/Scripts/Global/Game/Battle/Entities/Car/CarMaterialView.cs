using System;
using System.Collections.Generic;
using Game.Global;
using LODGroupQuality;
using UnityEngine;
using UnityEngine.Rendering;
using Utils.LightProbesManager;

namespace Game.Battle.Entities.Car
{
	public class CarMaterialView : MonoBehaviour, ISharedRendererProvider
	{
		[Serializable]
		public class RendererGroup
		{
			private Material _cachedSolidMaterialInstance;

			private Material _cachedGlassMaterialInstance;

			[field: SerializeField]
			public Transform GroupParentTransform { get; private set; }

			[field: SerializeField]
			public List<Renderer> RenderersSolid { get; private set; }

			[field: SerializeField]
			public List<Renderer> RenderersGlass { get; private set; }

			public Material GetSolidMaterialInstance(MaterialInstanceProvider instanceProvider)
			{
				return null;
			}

			public Material GetGlassMaterialInstance(MaterialInstanceProvider instanceProvider)
			{
				return null;
			}

			private void RefreshMaterialInstance(MaterialInstanceProvider instanceProvider, List<Renderer> renderers, ref Material materialInstance)
			{
			}

			public RendererGroup(Transform groupParentTransform)
			{
			}
		}

		private static readonly int DustHeightProperty;

		private float _dustHeight;

		[field: SerializeField]
		public List<RendererGroup> RendererGroups { get; private set; }

		[field: SerializeField]
		public MaterialInstanceWrapper MaterialInstanceOwner { get; private set; }

		public List<Renderer> GetRenderers()
		{
			return null;
		}

		public void ChangeLightProbesMode(LightProbeUsage lightProbeUsage)
		{
		}

		public void SetDustHeight(float height)
		{
		}

		public void Reset()
		{
		}
	}
}
