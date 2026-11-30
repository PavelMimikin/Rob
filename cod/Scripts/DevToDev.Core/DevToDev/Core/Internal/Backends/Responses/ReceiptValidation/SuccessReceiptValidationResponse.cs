namespace DevToDev.Core.Internal.Backends.Responses.ReceiptValidation
{
	internal class SuccessReceiptValidationResponse : BaseReceiptValidationResponse
	{
		public int Status { get; set; }

		public string VerificationResult { get; set; }
	}
}
