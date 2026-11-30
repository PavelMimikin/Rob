using System;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	[Serializable]
	public class MarkSharpEdgeCommand : EdgeFlagCommand
	{
		[SerializeField]
		public bool isMarkSharpEdge;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}
	}
}
