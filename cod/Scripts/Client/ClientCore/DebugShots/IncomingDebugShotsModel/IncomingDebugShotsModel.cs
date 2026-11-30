using System.Collections.Generic;
using Models.Models.ShotDebugInfoModel;

namespace ClientCore.DebugShots.IncomingDebugShotsModel
{
	public class IncomingDebugShotsModel : IIncomingDebugShotsModel
	{
		private readonly List<ShotDebugInfo> _shots;

		public void Add(ShotDebugInfo shotDebugInfo)
		{
		}

		public IEnumerable<ShotDebugInfo> Get()
		{
			return null;
		}

		public void Clear()
		{
		}
	}
}
