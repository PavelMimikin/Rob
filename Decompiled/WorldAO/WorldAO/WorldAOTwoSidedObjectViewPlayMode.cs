using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace WorldAO;

public class WorldAOTwoSidedObjectViewPlayMode : MonoBehaviour
{
	private static readonly List<Material> _reusedSharedMaterialsBuffer;

	[field: SerializeField]
	public WorldAOTwoSidedObjectRuntimeData RuntimeData { get; set; }

	[field: SerializeField]
	public Vector4 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector4 Normal
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public float Intensity { get; set; }

	private void Awake()
	{
	}

	private void SetupMaterialProperties(Renderer renderer)
	{
	}

	private void SetupShaderData(Material material)
	{
	}

	private void OnDestroy()
	{
	}
}
