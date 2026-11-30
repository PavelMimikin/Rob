using System.Collections.Generic;
using Models.Models.PhysicsDebug.Data;

namespace ClientCore.PhysicsDebug.IncomingPhysicsDebugDataModel
{
	public interface IIncomingPhysicsDebugDataModel
	{
		void Add(PhysicsDebugTickData data);

		IEnumerable<PhysicsDebugTickData> Get();

		void Clear();
	}
}
