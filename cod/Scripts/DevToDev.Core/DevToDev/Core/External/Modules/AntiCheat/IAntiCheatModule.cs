using System.Threading.Tasks;

namespace DevToDev.Core.External.Modules.AntiCheat
{
	internal interface IAntiCheatModule
	{
		Task<VerifyResponse> VerifyReceipt(string receipt);
	}
}
