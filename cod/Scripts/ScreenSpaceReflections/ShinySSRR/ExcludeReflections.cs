using System;
using UnityEngine;

namespace ShinySSRR
{
	[ExecuteAlways]
	public class ExcludeReflections : MonoBehaviour
	{
		[NonSerialized]
		public Renderer[] renderers;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Refresh()
		{
		}
	}
}
