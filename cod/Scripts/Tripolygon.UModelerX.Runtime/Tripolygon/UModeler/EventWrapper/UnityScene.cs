using System;
using System.Reflection;
using UnityEngine.SceneManagement;

namespace Tripolygon.UModeler.EventWrapper
{
	public class UnityScene
	{
		private static Func<Scene, int> getHandleIntFunc;

		private static PropertyInfo handleProp;

		private static MethodInfo implicitIntOp;

		public static int GetSceneHandleIndex(Scene? scene)
		{
			return 0;
		}

		public static int GetSceneHandleIndex(Scene scene)
		{
			return 0;
		}
	}
}
