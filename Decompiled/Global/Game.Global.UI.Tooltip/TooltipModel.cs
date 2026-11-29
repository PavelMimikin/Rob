using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Global.UI.Tooltip;

public class TooltipModel
{
	public enum ScreenIntention
	{
		None,
		Open,
		Close
	}

	public Vector2 Position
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

	public Vector2 ItemSize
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

	public bool IsOpen { get; set; }

	public bool IsActionsOpen { get; private set; }

	public bool IsDescriptionOpen { get; private set; }

	public ScreenIntention Intention { get; set; }

	public ITooltipContext Context { get; private set; }

	public void Open(ITooltipContext context, Vector2 position, Vector2 itemSize, bool isDescriptionOpen, bool isActionsOpen)
	{
	}

	public void Clear()
	{
	}
}
