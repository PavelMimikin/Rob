using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	internal class FFDModifierCommand : UMXModelerCommandBase
	{
		[field: SerializeField]
		public FFDModifier.Properties PropertiesAsExecution { get; private set; }

		[field: SerializeField]
		public EdMesh CageMeshAsExecution { get; private set; }

		[field: SerializeField]
		public EdMesh CageMeshAsUndo { get; private set; }

		[ValidationNotNull]
		[field: SerializeField]
		public FFDModifier Modifier { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
