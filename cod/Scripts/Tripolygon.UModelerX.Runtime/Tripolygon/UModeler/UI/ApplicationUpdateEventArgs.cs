using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.UI
{
	public sealed class ApplicationUpdateEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly float _003CDeltaTime_003Ek__BackingField;

		public float DeltaTime
		{
			[CompilerGenerated]
			get
			{
				return _003CDeltaTime_003Ek__BackingField;
			}
		}

		public ApplicationUpdateEventArgs(float deltaTime)
		{
		}
	}
}
