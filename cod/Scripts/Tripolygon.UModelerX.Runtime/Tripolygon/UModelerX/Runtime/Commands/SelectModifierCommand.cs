using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.Commands
{
	[Serializable]
	public sealed class SelectModifierCommand : UMXModelerCommandBase
	{
		public override UMXCommandModificationType ModificationType
		{
			get
			{
				return UMXCommandModificationType.None;
			}
		}

		[field: SerializeField]
		public UMXModifier NewModifier { get; set; }

		[field: SerializeField]
		public UMXModifier OldModifier { get; private set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
