using System;
using System.ComponentModel;

namespace Tripolygon.UModelerX.Runtime.Commands
{
	[Serializable]
	public abstract class UMXModifierCommandBase : UMXModelerCommandBase
	{
		[Browsable(false)]
		public UMXModifierCollection Modifiers
		{
			get
			{
				return null;
			}
		}
	}
}
