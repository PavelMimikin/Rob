using System;
using System.ComponentModel;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier(DocumentUrl = "modeling/ffd-modifier")]
	[Priority(40)]
	[DisplayName("FFD 3x3x3")]
	[UMPropertyGroup]
	public class FFD3x3x3Modifier : FFDModifier
	{
		public override int CageSegment
		{
			get
			{
				return 0;
			}
		}
	}
}
