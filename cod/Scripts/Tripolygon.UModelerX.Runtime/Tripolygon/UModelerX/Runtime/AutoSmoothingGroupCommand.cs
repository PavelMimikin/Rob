using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class AutoSmoothingGroupCommand : SmoothingGroupCommand
	{
		[field: SerializeField]
		public float Angle { get; set; }

		protected override void SetSmoothingMask()
		{
		}

		public AutoSmoothingGroupCommand()
		{
		}

		public AutoSmoothingGroupCommand(RenderableElemIDs inDeselectedElems, float inAngle)
		{
		}
	}
}
