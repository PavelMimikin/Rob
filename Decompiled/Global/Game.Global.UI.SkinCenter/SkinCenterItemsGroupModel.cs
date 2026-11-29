using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.SkinCenter.Context;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.UI.SkinCenter;

public class SkinCenterItemsGroupModel
{
	public LocalizedString Title { get; set; }

	public Vector2 CellSize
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

	public List<ISkinCenterItemContext> Contexts { get; set; }
}
