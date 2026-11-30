using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Migrations
{
	internal interface ISdkMigration : IReleasable
	{
		Task TryMigrateSdk(string appKey);
	}
}
