using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class AssignMatIDCommand : UMXModelerCommandBase
	{
		[ValidationNotNull]
		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		public int MatID { get; set; }

		[field: SerializeField]
		public int[] originalMatIDs { get; private set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
