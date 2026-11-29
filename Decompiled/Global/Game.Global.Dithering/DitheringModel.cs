using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Global.Dithering;

public class DitheringModel
{
	private int _disableCounter;

	public bool IsActive { get; set; }

	public float Alpha { get; set; }

	public Vector3 OffsetByState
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

	public bool Enabled => false;

	public void SetDisabled()
	{
	}

	public void RemoveDisabled()
	{
	}
}
