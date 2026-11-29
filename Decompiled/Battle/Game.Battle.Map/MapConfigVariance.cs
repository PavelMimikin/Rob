using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Map;

public class MapConfigVariance
{
	public Vector2 Position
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

	public float Rotation { get; set; }

	public float CameraSize { get; set; }

	public RectTransform ResizeContainer { get; set; }
}
