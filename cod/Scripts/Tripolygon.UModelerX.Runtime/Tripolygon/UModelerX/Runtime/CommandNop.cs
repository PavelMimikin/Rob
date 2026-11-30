using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandNop : HistoryCommand
	{
		public override void Execute(TexturePaintData _)
		{
		}
	}
}
