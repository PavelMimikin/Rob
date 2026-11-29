namespace DevToDev.Core.External.Modules.AntiCheat;

internal class VerifyResponse
{
	public EReceiptStatus ReceiptStatus { get; }

	public string VerificationResult { get; }

	public VerifyResponse(EReceiptStatus receiptStatus, string verificationResult)
	{
	}
}
