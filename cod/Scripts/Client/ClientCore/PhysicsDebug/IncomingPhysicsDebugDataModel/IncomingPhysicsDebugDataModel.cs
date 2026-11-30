using System.Collections.Generic;
using Models.Models.PhysicsDebug.Data;

namespace ClientCore.PhysicsDebug.IncomingPhysicsDebugDataModel
{
	public class IncomingPhysicsDebugDataModel : IIncomingPhysicsDebugDataModel
	{
		private readonly List<PhysicsDebugTickData> _dataList;

		public void Add(PhysicsDebugTickData data)
		{
		}

		public IEnumerable<PhysicsDebugTickData> Get()
		{
			return null;
		}

		public void Clear()
		{
		}
	}
}
