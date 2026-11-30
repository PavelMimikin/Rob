using DevToDev.Core.Internal.Backends.Responses;
using DevToDev.Core.Internal.Backends.Responses.Certificate;
using DevToDev.Core.Internal.Backends.Responses.Config;
using DevToDev.Core.Internal.Backends.Responses.ReceiptValidation;
using DevToDev.Core.Internal.Backends.Responses.Report;
using DevToDev.Core.Internal.Networks;

namespace DevToDev.Core.Internal.Backends.Json
{
	internal interface IJsonParser
	{
		BaseReportResult ParseReportResponse(Response response);

		BaseConfig ParseConfigResponse(Response response);

		BaseResponse ParseIdentificationResponse(Response response);

		BaseReceiptValidationResponse ParseReceiptValidationResponse(Response response);

		BaseCertificateResponse ParseCertificateResponse(Response response);

		BaseResponse ParseGenericResponse<TJson>(Response response);
	}
}
