using UnityEngine;

namespace Game.Battle.UiUpdater;

public class SortedView
{
	public readonly Transform Transform;

	public HudSortedPriority Priority { get; }

	public float Distance { get; set; }

	public SortedView(Transform transform, HudSortedPriority priority)
	{
	}
}
