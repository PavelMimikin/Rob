using System.Runtime.CompilerServices;
using UnityEngine;

namespace IK;

internal readonly struct CinemachineOffsetBuffer
{
	public Vector3 Offset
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

	public Modified Modified { get; set; }
}
