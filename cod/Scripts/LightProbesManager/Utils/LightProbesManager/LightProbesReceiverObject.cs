using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LODGroupQuality;
using UnityEngine;
using Utils.Geometry;

namespace Utils.LightProbesManager
{
	[ExecuteAlways]
	[RequireComponent(typeof(LightProbeReceiver))]
	public class LightProbesReceiverObject : MonoBehaviour, ISharedMaterialsProvider, ISharedRendererProvider
	{
		[SerializeField]
		private OrientedBoundingBoxData _boundingBoxData;

		[SerializeField]
		private LightProbeReceiver _lightProbeReceiver;

		[SerializeField]
		private List<MeshRenderer> _meshRenderers;

		[SerializeField]
		private bool _twoSidedMode;

		[SerializeField]
		private Vector3 _planePosition;

		[SerializeField]
		private Vector3 _planeNormal;

		[SerializeField]
		[Range(-1f, 1f)]
		private float _blendStart;

		[SerializeField]
		[Range(-1f, 1f)]
		private float _blendEnd;

		private List<MeshRenderer> _previousMeshRenderers;

		[field: SerializeField]
		public MaterialInstanceProvider MaterialInstanceProvider { get; private set; }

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

		public List<Material> GetMaterials()
		{
			return null;
		}

		public List<Renderer> GetRenderers()
		{
			return null;
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnMaterialsUpdated()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Register()
		{
		}

		private void Unregister()
		{
		}

		private static Bounds TransformBounds(Bounds bounds, Matrix4x4 matrix)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}
	}
}
