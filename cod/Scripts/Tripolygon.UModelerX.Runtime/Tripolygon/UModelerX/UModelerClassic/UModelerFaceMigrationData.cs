using System;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public class UModelerFaceMigrationData
	{
		public LoopMigration triangulationDatas;

		public LoopMigration outLoop;

		public LoopMigration[] innerLoops;

		public int faceMaterialIDs;

		public bool faceOpen;

		public bool faceUnwrappeds;

		public int faceSmoothingGroupIDs;
	}
}
