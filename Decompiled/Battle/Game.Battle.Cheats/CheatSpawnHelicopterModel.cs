using System.Runtime.CompilerServices;
using Models.Cheats;
using Models.References.Helicopter;
using UnityEngine;

namespace Game.Battle.Cheats;

public class CheatSpawnHelicopterModel
{
	private bool _isNeedSpawn;

	private bool _isRequested;

	public bool IsNeedSpawn => false;

	public bool IsRequested => false;

	public HelicopterDescription Description { get; set; }

	public CheatSpawnVehicleTransformType TransformType { get; set; }

	public Vector3 CustomPosition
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

	public Quaternion CustomOrientation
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

	public void Spawn()
	{
	}

	public void SetRequested()
	{
	}

	public void Clear()
	{
	}
}
