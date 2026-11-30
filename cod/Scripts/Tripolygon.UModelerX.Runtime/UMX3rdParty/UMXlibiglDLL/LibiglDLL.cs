using System.Runtime.InteropServices;
using UnityEngine;

namespace UMX3rdParty.UMXlibiglDLL
{
	public class LibiglDLL
	{
		static LibiglDLL()
		{
		}

		[PreserveSig]
		public static extern int LSCM(int vertCount, Vector3[] vertices, int triCount, int[] triangles, Vector2[] outUVs, bool outputDebug = false);
	}
}
