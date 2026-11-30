using System.Threading.Tasks;

namespace DevToDev.Core.External.Dependencies.Providers
{
	internal interface IDisplayProvider
	{
		Task<long> GetDisplayPpi();

		Task<long> GetDisplayWidthInPixels();

		Task<long> GetDisplayHeightInPixels();

		Task<double> GetDisplayDiagonal();
	}
}
