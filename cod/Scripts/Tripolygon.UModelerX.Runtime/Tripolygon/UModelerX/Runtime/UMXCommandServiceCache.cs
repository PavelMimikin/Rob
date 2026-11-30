using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	internal class UMXCommandServiceCache : MonoBehaviour
	{
		[SerializeField]
		private int counter;

		[SerializeField]
		private List<object> nonCommandObjects;

		[SerializeField]
		private UMXCommandObject[] commandObjects;

		public int Counter
		{
			get
			{
				return 0;
			}
		}

		public void Backup(int counter, UMXCommandCollection commands)
		{
		}

		public void PushNonCommandObject(object nonCommand)
		{
		}

		public void Restore(Dictionary<string, UMXCommandObject> commandByName)
		{
		}

		public static UMXCommandServiceCache Create()
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
