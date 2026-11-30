using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.Commands
{
	[Serializable]
	public sealed class RemoveModifierCommand : UMXModifierCommandBase
	{
		[field: SerializeField]
		public int OldCurrentIndex { get; private set; }

		[field: SerializeField]
		public int OldIndex { get; private set; }

		[ValidationNotNull]
		[field: SerializeReference]
		public UMXModifier Modifier { get; set; }

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
