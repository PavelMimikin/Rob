using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime
{
	public static class UModelerXEditableMeshEvents
	{
		public static UModelerXEditableMesh ActiveCurrent;

		public static event EventHandler ElementSelectionChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		internal static void ElementSelectionChange(UModelerXEditableMesh editableMesh)
		{
		}
	}
}
