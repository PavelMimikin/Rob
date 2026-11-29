using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug;

public class RecoilDebugModel
{
	public Vector2 ShotKick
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

	public Vector2 Accumulated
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

	public int ShotIndex { get; private set; }

	[Conditional("DEVELOP")]
	public void SetShot(Vector2 shotKick, int shotIndex)
	{
	}

	[Conditional("DEVELOP")]
	public void SetSeries(Vector2 accumulated, bool isSeriesActive)
	{
	}
}
