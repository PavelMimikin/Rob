using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class KillFacesMeshShelfCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		void IEdMeshShelfExecutor.InitailizeShelf()
		{
		}

		void IEdMeshShelfExecutor.KillElement()
		{
		}

		void IEdMeshShelfExecutor.CreateElement()
		{
		}

		void IEdMeshShelfExecutor.ModifyElement()
		{
		}

		public KillFacesMeshShelfCommand()
		{
		}

		public KillFacesMeshShelfCommand(IEnumerable<int> inFaceIDs)
		{
		}
	}
}
