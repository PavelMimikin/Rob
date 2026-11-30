using System.Collections.Generic;
using UnityEngine;

namespace Kefir.LayoutWrap
{
	[DefaultExecutionOrder(-1000)]
	public class ResetWrappers : MonoBehaviour
	{
		private readonly List<IResetWrap> _wraps;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		public void Reset()
		{
		}
	}
}
