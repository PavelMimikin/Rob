using System.Collections.Generic;

namespace DevToDev.Analytics.UnityWrapper.Windows
{
	internal sealed class DTDFinishProgressionEventParameters
	{
		public bool SuccessfulCompletion { get; set; }

		public int Duration { get; set; }

		public IDictionary<string, long> Spent { get; set; }

		public IDictionary<string, long> Earned { get; set; }

		internal DTDFinishProgressionEventParameters Clone()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		internal IReadOnlyDictionary<string, long> GetSpent()
		{
			return null;
		}

		internal IReadOnlyDictionary<string, long> GetEarned()
		{
			return null;
		}
	}
}
