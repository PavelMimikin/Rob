using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public interface ICapsuleMethod
	{
		bool IsDisplay { get; }

		Matrix4x4 BoneMatrix { get; }

		Vector3 CapsuleStart { get; set; }

		Vector3 CapsuleEnd { get; set; }

		float RadiusStart { get; set; }

		float RadiusEnd { get; set; }

		float RadiusInnerStart { get; set; }

		float RadiusInnerEnd { get; set; }

		void CapsuleSelectedCallback(int selectedPoint, bool isEnter);

		void CapsuleChangedCallback();
	}
}
