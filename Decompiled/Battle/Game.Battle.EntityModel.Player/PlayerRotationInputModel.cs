using System.Runtime.CompilerServices;
using Game.Global.Character;
using UnityEngine;

namespace Game.Battle.EntityModel.Player;

public class PlayerRotationInputModel : IRotationModel
{
	private float _yaw;

	private float _pitch;

	private float _roll;

	public float Pitch => 0f;

	public float Roll => 0f;

	public float Yaw => 0f;

	float IRotationModel.Yaw
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	float IRotationModel.Pitch
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	float IRotationModel.Roll
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Quaternion Rotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector2 Look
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

	public void SetRotation(float yaw, float pitch, float roll = 0f)
	{
	}

	public void SetRotation(Quaternion rotation)
	{
	}
}
