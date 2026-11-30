using System;
using System.Runtime.CompilerServices;
using Cinemachine;

namespace CinemachineTPSO
{
	public class MixingCameraBlendModel
	{
		[TupleElementNames(new string[] { "camera", "needBlend" })]
		[field: TupleElementNames(new string[] { "camera", "needBlend" })]
		public ValueTuple<CinemachineVirtualCameraBase, bool> ActiveCamera
		{
			get; [param: TupleElementNames(new string[] { "camera", "needBlend" })]
			set;
		}

		public bool IsBlending { get; set; }
	}
}
