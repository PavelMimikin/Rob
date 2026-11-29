using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LODGroupQuality;
using UnityEngine;
using Utils.LightProbesManager;

namespace Game.Battle.EntityModel.Cargo;

[RequireComponent(typeof(MaterialInstanceProvider))]
public class CargoHandView : MonoBehaviour, ISharedMaterialsProvider
{
	private static readonly List<Material> _materialInstances;

	[SerializeField]
	private MaterialInstanceProvider _materialInstanceProvider;

	[CompilerGenerated]
	private Action m_MaterialsUpdated;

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

	private void Reset()
	{
	}

	private void Awake()
	{
	}

	private void OnMaterialsUpdated()
	{
	}

	private void OnDestroy()
	{
	}

	public List<Material> GetMaterials()
	{
		return null;
	}
}
