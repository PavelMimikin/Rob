using System;
using System.ComponentModel;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier(DocumentUrl = "modeling/ffd-modifier")]
	[Priority(30)]
	[DisplayName("FFD 2x2x2")]
	[UMPropertyGroup]
	public class FFD2x2x2Modifier : FFDModifier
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
