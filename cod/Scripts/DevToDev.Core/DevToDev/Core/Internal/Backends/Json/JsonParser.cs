using DevToDev.Core.Internal.Backends.Responses;
using DevToDev.Core.Internal.Backends.Responses.Certificate;
using DevToDev.Core.Internal.Backends.Responses.Config;
using DevToDev.Core.Internal.Backends.Responses.ReceiptValidation;
using DevToDev.Core.Internal.Backends.Responses.Report;
using DevToDev.Core.Internal.Networks;

namespace DevToDev.Core.Internal.Backends.Json
{
	internal sealed class JsonParser : IJsonParser
	{
		private const string TIMER_FOR_REQUEST = "timeForRequest";

		private const string COUNT_FOR_REQUEST = "countForRequest";

		private const string EVENT_PARAMS_COUNT = "eventParamsCount";

		private const string SESSION_TIMEOUT = "sessionTimeout";

		private const string DEVTODEV_ID_TIMEOUT = "devtodevIdTimeout";

		private const string SERVER_TIME = "serverTime";

		private const string ALIVE_TIMEOUT = "aliveTimeout";

		private const string CURRENCY_AGGREGATION_TIMEOUT = "currencyAggregationTimeout";

		private const string NUMBER_OF_CURRENCIES = "numberOfCurrencies";

		private const string USER_CARD_KEY_COUNT = "userCardKeyCount";

		private const string EXCLUDE = "exclude";

		private const string EXCLUDE_EVENTS = "excludeEvents";

		private const string EXCLUDE_VERSION = "version";

		private const string EXCLUDE_ALL = "all";

		private const string USER_COUNTING = "userCounting";

		private const string USER_PROPERTIES = "userProperties";

		private const string REPORT_MEMORY_SIZE = "reportMemorySize";

		private const string IDENTIFICATION_RETRY = "retryAfter";

		private const string IDENTIFICATION_DEVICE_ID = "devtodevId";

		private const string IDENTIFICATION_CROSS_PLATFORM_ID = "crossPlatformDevtodevId";

		private const string DEVTODEV_ID_TIMESTAMP = "devtodevIdTimestamp";

		public BaseReportResult ParseReportResponse(Response response)
		{
			return null;
		}

		public BaseConfig ParseConfigResponse(Response response)
		{
			return null;
		}

		public BaseResponse ParseIdentificationResponse(Response response)
		{
			return null;
		}

		public BaseReceiptValidationResponse ParseReceiptValidationResponse(Response response)
		{
			return null;
		}

		public BaseCertificateResponse ParseCertificateResponse(Response response)
		{
			return null;
		}

		public BaseResponse ParseGenericResponse<TJson>(Response response)
		{
			return null;
		}

		private bool TryGetError(Response response, out ErrorResponse errorResponse)
		{
			errorResponse = null;
			return false;
		}
	}
}
