using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CombineFaceCommand : UMXCompositeCommand
	{
		[field: SerializeField]
		public List<int> FaceIDList { get; set; }

		[field: SerializeField]
		public List<int> createdFaceIDList { get; private set; }

		[field: SerializeField]
		public Dictionary<int, int> combineLists { get; private set; }

		protected override void ExecuteCommandsImpl()
		{
		}

		private List<List<int>> GetCombineFaceLists()
		{
			return null;
		}

		public CombineFaceCommand()
		{
		}

		public CombineFaceCommand(List<int> inFaceIDList)
		{
		}

		public override void BackupData()
		{
		}
	}
}
