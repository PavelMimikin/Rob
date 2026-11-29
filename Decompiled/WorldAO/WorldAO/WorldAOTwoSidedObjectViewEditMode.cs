using System.Collections.Generic;
using LODGroupQuality;
using UnityEngine;

namespace WorldAO;

[ExecuteInEditMode]
[RequireComponent(typeof(MaterialInstanceProvider))]
public class WorldAOTwoSidedObjectViewEditMode : MonoBehaviour
{
	private static MaterialPropertyBlock _mpb;

	[SerializeField]
	private List<MeshRenderer> _meshRenderers;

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

	[SerializeField]
	[Range(0f, 1f)]
	private float _intensity;

	[field: SerializeField]
	public MaterialInstanceProvider MaterialInstanceProvider { get; private set; }

	public List<MeshRenderer> MeshRenderers => null;

	public float Intensity => 0f;

	public (Vector4, Vector4) GetShaderData()
	{
		return default;
	}

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}

	private void SetupDataUsingMPB()
	{
	}
}
