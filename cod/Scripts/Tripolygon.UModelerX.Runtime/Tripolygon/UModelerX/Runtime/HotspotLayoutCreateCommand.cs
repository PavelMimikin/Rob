using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotLayoutCreateCommand : HotspotCommand
	{
		[SerializeField]
		private HotspotLayout hotspotLayoutData;

		[field: SerializeField]
		public Vector2 Pos0 { get; internal set; }

		[field: SerializeField]
		public Vector2 Pos1 { get; internal set; }

		public int NewHostpotLayoutIndex
		{
			get
			{
				return 0;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public void UpdatePos()
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
