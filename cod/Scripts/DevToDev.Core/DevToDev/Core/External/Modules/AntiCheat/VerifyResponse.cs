using System.Runtime.CompilerServices;

namespace DevToDev.Core.External.Modules.AntiCheat
{
	internal class VerifyResponse
	{
		[CompilerGenerated]
		private readonly EReceiptStatus _003CReceiptStatus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CVerificationResult_003Ek__BackingField;

		public EReceiptStatus ReceiptStatus
		{
			[CompilerGenerated]
			get
			{
				return _003CReceiptStatus_003Ek__BackingField;
			}
		}

		public string VerificationResult
		{
			[CompilerGenerated]
			get
			{
				return _003CVerificationResult_003Ek__BackingField;
			}
		}

		public VerifyResponse(EReceiptStatus receiptStatus, string verificationResult)
		{
		}
	}
}
