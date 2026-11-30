using System;
using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	[Serializable]
	public class Boolean2DKillVerticesCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		private List<int> vertexList;

		private List<int> uvList;

		[SerializeReference]
		public Boolean2DCommand boolean2DCommand;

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

		protected override void SetShelfStageClear(EdMeshShelf.ShelfStage inShelfStage)
		{
		}

		public void Assign(Boolean2DCommand boolean2DCommand)
		{
		}
	}
}
