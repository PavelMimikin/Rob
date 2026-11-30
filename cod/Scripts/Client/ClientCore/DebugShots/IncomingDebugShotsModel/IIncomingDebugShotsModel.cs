using System.Collections.Generic;
using Models.Models.ShotDebugInfoModel;

namespace ClientCore.DebugShots.IncomingDebugShotsModel
{
	public interface IIncomingDebugShotsModel
	{
		void Add(ShotDebugInfo shotDebugInfo);

		IEnumerable<ShotDebugInfo> Get();

		void Clear();
	}
}
