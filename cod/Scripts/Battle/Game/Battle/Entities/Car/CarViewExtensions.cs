using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	public static class CarViewExtensions
	{
		public static void SetWheelTransformDataToView(CarEntityView view, bool isForward, bool isLeft, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public static void SetWheelBrakeSupportTransformDataToView(CarEntityView view, bool isForward, bool isLeft, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}
	}
}
