using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.Commands
{
	[Serializable]
	public sealed class CollapseModifiersCommand : UMXModifierCommandBase
	{
		[SerializeReference]
		private UMXModifier[] oldModifiers;

		[SerializeField]
		private int[] oldModifiersIndices;

		[SerializeField]
		private int oldCurrentIndex;

		[SerializeField]
		public EdMesh oldMesh;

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

		private static EdMesh CloneMesh(UModelerXEditableMesh modelerMesh)
		{
			return null;
		}
	}
}
