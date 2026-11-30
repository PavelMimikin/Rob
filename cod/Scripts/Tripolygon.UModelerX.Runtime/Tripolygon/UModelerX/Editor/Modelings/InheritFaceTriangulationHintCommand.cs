using System;
using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	[Serializable]
	public class InheritFaceTriangulationHintCommand : FaceTriangulationCommand
	{
		[SerializeField]
		public List<TriangulationHint> TriangulationHints;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}
	}
}
