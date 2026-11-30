using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RenderableMesh
	{
		[SerializeField]
		private string name;

		[SerializeField]
		private bool skinnedMesh;

		[SerializeField]
		private Mesh sharedMesh;

		[SerializeField]
		private EdBuildVersion buidVersion;

		private GameObject gameObject;

		public static string UMX_MeshOperatedMeshString;

		private bool materialsInitialize;

		private List<Material> rendererMaterials;

		public Transform transform { get; private set; }

		public Renderer MeshRendererInst { get; private set; }

		public Mesh SharedMesh
		{
			get
			{
				return null;
			}
		}

		public int MaterialCount
		{
			get
			{
				return 0;
			}
		}

		public bool SkinnedMesh
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsInialize
		{
			get
			{
				return false;
			}
		}

		public bool EnableRenderer
		{
			set
			{
			}
		}

		public static event Action OnRenderableMeshUpdated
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

		public void SetSharedMesh(Mesh inSharedMesh)
		{
		}

		public RenderableMesh()
		{
		}

		public RenderableMesh(UModelerXEditableMesh modelerMesh, string guid)
		{
		}

		public void Init(UModelerXEditableMesh modelerMesh, string guid)
		{
		}

		public void Duplicate(UModelerXEditableMesh destModelerMesh, UModelerXEditableMesh sourceModelerMesh, string destGuid)
		{
		}

		private void DuplicateMesh(Mesh sourceSharedMesh)
		{
		}

		public void UpdateMeshRenderer(bool isColliderMode = false)
		{
		}

		public void SetMaterials(Material[] materials)
		{
		}

		public void SetMaterials(List<Material> materials)
		{
		}

		public bool IsValid()
		{
			return false;
		}

		public void Destroy(bool bImmediateDestroy)
		{
		}

		public void SetOldRenderableMesh(RenderableMesh source)
		{
		}

		public RenderableMesh Clone(RenderableMesh cloned)
		{
			return null;
		}

		public int GetSubmeshCount()
		{
			return 0;
		}
	}
}
