using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Migrations
{
	internal sealed class SdkMigrationWriter : ISdkMigrationWriter
	{
		private readonly IRepository<DeviceIdentifiersEntry> deviceIdentifiersRepository;

		private readonly IRepository<ProjectEntry> projectRepository;

		private readonly IRepository<UserEntry> userRepository;

		private readonly IRepository<UserParameterEntry> userParameterRepository;

		private readonly IRepository<UserParametersInfoEntry> userParametersInfoRepository;

		private readonly IRepository<TutorialStepMarkEntry> tutorialStepMarkRepository;

		private readonly IRepository<RealCurrencyPaymentMarkEntry> realCurrencyPaymentMarkRepository;

		public SdkMigrationWriter(IRepository<DeviceIdentifiersEntry> deviceIdentifiersRepository, IRepository<ProjectEntry> projectRepository, IRepository<UserEntry> userRepository, IRepository<UserParameterEntry> userParameterRepository, IRepository<UserParametersInfoEntry> userParametersInfoRepository, IRepository<TutorialStepMarkEntry> tutorialStepMarkRepository, IRepository<RealCurrencyPaymentMarkEntry> realCurrencyPaymentMarkRepository)
		{
		}

		public bool IsReadyToWrite(string projectId)
		{
			return false;
		}

		public bool TryWrite(string projectId, DeviceMigrationData deviceMigrationData)
		{
			return false;
		}

		private void Write(string projectId, DeviceMigrationData deviceMigrationData)
		{
		}
	}
}
