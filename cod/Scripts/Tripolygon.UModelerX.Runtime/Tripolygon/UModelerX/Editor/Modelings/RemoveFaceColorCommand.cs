using System;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	[Serializable]
	public class RemoveFaceColorCommand : FaceColorCommand
	{
		[SerializeField]
		public Color32 Color;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}
	}
}
