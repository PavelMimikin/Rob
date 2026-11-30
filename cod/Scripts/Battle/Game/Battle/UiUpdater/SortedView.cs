using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class SortedView
	{
		public readonly Transform Transform;

		[CompilerGenerated]
		private readonly HudSortedPriority _003CPriority_003Ek__BackingField;

		public HudSortedPriority Priority
		{
			[CompilerGenerated]
			get
			{
				return _003CPriority_003Ek__BackingField;
			}
		}

		public float Distance { get; set; }

		public SortedView(Transform transform, HudSortedPriority priority)
		{
		}
	}
}
