using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Dependencies.Providers;

namespace DevToDev.Analytics.Providers
{
	internal class DisplayProvider : IDisplayProvider
	{
		private enum SystemMetric
		{
			VirtualScreenWidth = 78,
			VirtualScreenHeight = 79
		}

		[PreserveSig]
		private static extern int GetSystemMetrics(SystemMetric metric);

		public Task<long> GetDisplayPpi()
		{
			return null;
		}

		public Task<long> GetDisplayWidthInPixels()
		{
			return null;
		}

		public Task<long> GetDisplayHeightInPixels()
		{
			return null;
		}

		public Task<double> GetDisplayDiagonal()
		{
			return null;
		}
	}
}
