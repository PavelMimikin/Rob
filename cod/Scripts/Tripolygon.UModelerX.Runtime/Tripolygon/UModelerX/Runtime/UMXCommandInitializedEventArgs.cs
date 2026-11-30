using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public class UMXCommandInitializedEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly string[] _003CUndoItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string[] _003CRedoItems_003Ek__BackingField;

		public string[] UndoItems
		{
			[CompilerGenerated]
			get
			{
				return _003CUndoItems_003Ek__BackingField;
			}
		}

		public string[] RedoItems
		{
			[CompilerGenerated]
			get
			{
				return _003CRedoItems_003Ek__BackingField;
			}
		}

		public UMXCommandInitializedEventArgs(string[] undoItems, string[] redoItems)
		{
		}
	}
}
