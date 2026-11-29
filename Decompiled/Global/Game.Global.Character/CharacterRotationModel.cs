using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Global.Character;

public class CharacterRotationModel : IRotationModel
{
	public Quaternion LookRotation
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

	public float LookYaw { get; set; }

	public float Yaw { get; set; }

	public float Pitch { get; set; }

	public float Roll { get; set; }
}
