using System.Collections.Generic;

namespace ClientCore.UrlSelectors
{
	public class RoundUrlSelector : IUrlSelector
	{
		private readonly IReadOnlyList<string> _urls;

		private int _currentIndex;

		public RoundUrlSelector(IReadOnlyList<string> urls)
		{
		}

		public string Get()
		{
			return null;
		}

		public void Next()
		{
		}
	}
}
