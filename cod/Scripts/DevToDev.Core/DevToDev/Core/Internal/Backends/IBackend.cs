using System.Threading.Tasks;
using DevToDev.Core.Internal.Backends.Responses;
using DevToDev.Core.Internal.Backends.Responses.Certificate;
using DevToDev.Core.Internal.Backends.Responses.Config;
using DevToDev.Core.Internal.Backends.Responses.ReceiptValidation;
using DevToDev.Core.Internal.Backends.Responses.Report;

namespace DevToDev.Core.Internal.Backends
{
	internal interface IBackend
	{
		Task<BaseReportResult> SendReport(string appKey, Identifiers identifiers, Package package);

		Task<BaseConfig> RequestConfig(string appKey, Identifiers identifiers, Versions versions);

		Task<BaseResponse> RequestIdentification(string appKey, int attempt, Identifiers identifiers);

		Task<BaseReceiptValidationResponse> RequestReceiptValidation(string receipt, string certificate, string applicationId, string deviceId);

		Task<BaseCertificateResponse> RequestCertificate(string certificateId);

		Task<BaseResponse> RequestABTestConfig(string appKey, Identifiers identifiers, Versions versions, BackendUserCard userCard);

		Task<BaseResponse> RequestABTestsInvolvedExperiments(string appKey, Identifiers identifiers, ABTestsSuitableExperiment[] suitableExperiments);
	}
}
