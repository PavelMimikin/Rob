using System;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	[Serializable]
	public class SetUVParamCommand : UVParamCommand
	{
		[SerializeField]
		public FaceUVParam UVParam;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public void UpdateFaceUVParam(FaceUVParam uvParam, bool isRedoing = false)
		{
		}
	}
}
