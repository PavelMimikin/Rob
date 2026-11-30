using System;
using System.ComponentModel;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier(DocumentUrl = "modeling/ffd-modifier")]
	[Priority(50)]
	[DisplayName("FFD 4x4x4")]
	[UMPropertyGroup]
	public class FFD4x4x4Modifier : FFDModifier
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
