using System;
using System.Collections.Generic;

namespace UnityEngine.AdaptivePerformance
{
	[Serializable]
	public class AdaptivePerformanceScalerProfile : AdaptivePerformanceScalerSettings
	{
		[SerializeField]
		private List<AdaptivePerformanceScaler> m_AddedScalers;

		[SerializeField]
		[Tooltip("Name of the scaler profile.")]
		private string m_Name;

		public string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public List<AdaptivePerformanceScaler> AddedScalers
		{
			get
			{
				return null;
			}
		}

		internal void EnableAddedScalers()
		{
		}

		internal void RemoveAllAddedScalersFromIndexer()
		{
		}
	}
}
