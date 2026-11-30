using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public class UMXCommandEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly ICommand _003CCommand_003Ek__BackingField;

		[CompilerGenerated]
		private readonly object _003CCommandObject_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CCommandName_003Ek__BackingField;

		public ICommand Command
		{
			[CompilerGenerated]
			get
			{
				return _003CCommand_003Ek__BackingField;
			}
		}

		public object CommandObject
		{
			[CompilerGenerated]
			get
			{
				return _003CCommandObject_003Ek__BackingField;
			}
		}

		public string CommandName
		{
			[CompilerGenerated]
			get
			{
				return _003CCommandName_003Ek__BackingField;
			}
		}

		public UMXCommandEventArgs(object commandObject, string commandName)
		{
		}
	}
}
