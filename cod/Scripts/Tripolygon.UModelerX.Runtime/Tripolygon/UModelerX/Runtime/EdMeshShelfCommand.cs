using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdMeshShelfCommand : UMXModelerCommandBase
	{
		public static EdMeshShelf LastShelf;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public EdMeshShelf edMeshShelf { get; set; }

		[field: SerializeField]
		public EdMeshShelfCommand edMeshAfterShelfCommand { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		protected EdMeshShelf GetShelf()
		{
			return null;
		}

		public EdMeshShelf.ShelfStage GetShelfStageClear()
		{
			return EdMeshShelf.ShelfStage.Initailize;
		}

		public override void RestoreData()
		{
		}

		public void SetAfterShelfCommand(EdMeshShelfCommand edMeshAfterShelfCommand)
		{
		}

		protected virtual void SetShelfStageClear(EdMeshShelf.ShelfStage shelfStage)
		{
		}

		protected void StageClearAfterShelf()
		{
		}

		protected void ExecuteAfterShelf()
		{
		}

		public void UpdateMesh()
		{
		}
	}
}
