using DevToDev.Core.External.Modules.ABTests;

namespace DevToDev.Core.Internal.Domain.Entities.ABTests
{
	internal class RemoteConfigParametersEntity
	{
		public string Key { get; set; }

		public ERemoteConfigSource Source { get; set; }

		public object Value { get; set; }
	}
}
