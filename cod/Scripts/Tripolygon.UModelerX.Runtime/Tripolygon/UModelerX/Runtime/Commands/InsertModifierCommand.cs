using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.Commands
{
	[Serializable]
	public sealed class InsertModifierCommand : UMXModelerCommandBase
	{
		[SerializeField]
		private string modifierTypeName;

		[ValidationNotNull]
		public Type ModifierType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[field: SerializeField]
		public int NewIndex { get; set; }

		[field: SerializeField]
		public int OldIndex { get; private set; }

		[ValidationString(AllowEmpty = false)]
		[field: SerializeField]
		public string ModifierName { get; set; }

		[field: SerializeReference]
		public UMXModifier Modifier { get; private set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
