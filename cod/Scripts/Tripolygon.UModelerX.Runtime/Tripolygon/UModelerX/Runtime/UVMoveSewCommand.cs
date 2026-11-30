using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVMoveSewCommand : UVEditorCompositeCommand
	{
		[field: SerializeField]
		public int[] MoveLoopIDs { get; set; }

		[field: SerializeField]
		public int[] TargetLoopIDs { get; set; }

		[field: SerializeField]
		public int UVChannel { get; set; }

		private bool IsCheckValidLoops()
		{
			return false;
		}

		protected override void ExecuteCommandsImpl()
		{
		}

		public static ValueTuple<Vector2, Vector2, float, Vector2> GetMatchingVector(Vector2 vectorMove0, Vector2 vectorMove1, Vector2 vectorTarget0, Vector2 vectorTarget1)
		{
			return default(ValueTuple<Vector2, Vector2, float, Vector2>);
		}

		public UVMoveSewCommand()
		{
		}

		public UVMoveSewCommand(IEnumerable<int> inMoveLoop, IEnumerable<int> inTargetLoop, int uvChannel)
		{
		}
	}
}
