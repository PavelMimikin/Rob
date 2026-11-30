using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public class EdgeSharpnessManager
	{
		[FormerlySerializedAs("edgeSharpnesses")]
		public List<EdgeSharpness> edgeSharpnesses_;
	}
}
