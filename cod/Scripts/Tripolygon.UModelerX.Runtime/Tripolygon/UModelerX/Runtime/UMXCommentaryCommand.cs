using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UMXCommentaryCommand : UMXModelerCommandBase, IUMXCommandUndoLabel
	{
		[SerializeField]
		private string label;

		public string UndoRedoLabel
		{
			get
			{
				return null;
			}
		}

		protected override bool ModelerRequired
		{
			get
			{
				return false;
			}
		}

		public UMXCommentaryCommand()
		{
		}

		public UMXCommentaryCommand(string label)
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
