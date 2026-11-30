using System;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	[Serializable]
	public class SetFaceColorCommand : FaceColorCommand
	{
		[SerializeField]
		public Color32 Color;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}
	}
}
