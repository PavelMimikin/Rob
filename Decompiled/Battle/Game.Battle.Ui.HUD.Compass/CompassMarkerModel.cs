using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Ui.HUD.Compass;

public abstract class CompassMarkerModel
{
	public float NormalizedPosition { get; set; }

	public Vector3 WorldPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		protected set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float SqrDistance { get; set; }
}
