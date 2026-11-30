using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.Commands
{
	[Serializable]
	public sealed class MoveModifierCommand : UMXModifierCommandBase
	{
		[ValidationNotNull]
		[field: SerializeReference]
		public UMXModifier Modifier { get; set; }

		[field: SerializeField]
		public int NewIndex { get; set; }

		[field: SerializeField]
		public int OldIndex { get; private set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
