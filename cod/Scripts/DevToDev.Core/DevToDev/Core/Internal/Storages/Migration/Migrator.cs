using System.Collections.Generic;
using DevToDev.Core.External.Dependencies.Database;

namespace DevToDev.Core.Internal.Storages.Migration
{
	internal sealed class Migrator : IMigrator
	{
		private readonly IDatabase database;

		private readonly Dictionary<long, string> updates;

		private const long CURRENT_VERSION = 9L;

		private const string VERSION_9 = "\nalter table remoteConfigParameters add column isInvalidated integer default 0 not null;\n";

		private const string VERSION_8 = "\nalter table projects add column reportMemorySize integer;\n";

		private const string VERSION_7 = "\ncreate table remoteConfigParameters\n(\n    id             integer not null\n            primary key autoincrement,\n    projectId      integer,\n    userId         integer,\n    remoteVersion  integer,\n    defaults       text,\n    parameters     text\n);\n\nalter table abTestProject rename column version to experimentsVersion;\n";

		private const string VERSION_6 = "\ncreate table sdkTools\n(\n    id             integer not null\n            primary key autoincrement,\n    metadata text default '[]'\n);\n";

		private const string VERSION_5 = "\nalter table projects add column devtodevIdTimeout integer;\n";

		private const string VERSION_4 = "\nalter table projects add column numberOfCurrencies integer;\nalter table projects add column userCardKeysCount integer;\n";

		private const string VERSION_3 = "\ncreate table abTestProject\n(\n    id             integer not null\n        constraint abTestProject_pk\n            primary key autoincrement,\n    projectId      integer not null\n        references projects,\n    version        integer default 0 not null,\n    userProperties text\n);\n\ncreate table abTestExperiments\n(\n    id             integer not null\n        constraint abTestExperiments_pk\n            primary key autoincrement,\n    projectId      integer not null\n        references projects,\n    experimentId   integer,\n    creationDate   integer,\n    updateDate     integer,\n    completionDate integer,\n    isTesting      integer default 0 not null,\n    parameters     text,\n    conditions     text\n);\n\ncreate table abTestExperimentsState\n(\n    id           integer not null\n        constraint abTestExperimentsState_pk\n            primary key autoincrement,\n    userId       integer not null\n        references users,\n    experimentId integer not null,\n    runAbility   integer,\n    involvement  text\n);\n";

		private const string VERSION_2 = "\nalter table users\nadd column devtodevIdTimestamp integer;\n";

		private const string VERSION_1 = "\ncreate table deviceIdentifiers\n(\n    id integer not null\n\t\tconstraint device_pk\n\t\t\tprimary key autoincrement,\n\tuuid text,\n\tdeviceId text,\n\tpreviousDeviceId text\n);\n\ncreate table projects\n(\n\tid integer not null\n\t\tconstraint project_pk\n\t\t\tprimary key autoincrement,\n\tapplicationId text,\n\ttrackingAvailable integer,\n\tsessionTimeout integer,\n\taliveTimeout integer,\n\tcurrencyAggregationTimeout integer,\n\tcountForRequest integer,\n\teventParamsCount integer,\n\tserverTime integer,\n\tsavedTime integer,\n\ttimeForRequest integer,\n\tisUserCounting integer,\n\tisReferralSent integer,\n\tappVersion text,\n\tappBuildVersion text,\n\texcludeJson text,\n\tactiveUserId integer\n);\n\ncreate table users\n(\n\tid integer not null\n\t\tconstraint user_pk\n\t\t\tprimary key autoincrement,\n\tprojectId integer\n\t\treferences projects,\n\tisDefault integer,\n\tisLevelResourcesSuspended integer,\n\tlevel integer,\n\tregistered integer,\n\tlastForeground integer,\n\tlastBackground integer,\n    devtodevId integer,\n\tcrossPlatformDevtodevId integer,\n\tcrossPlatformId text,\n\tpreviousCrossPlatformId text,\n\tsessionId integer\n);\n\n\ncreate table realCurrencyPaymentMarks\n(\n\tid integer not null\n\t\tconstraint user_pk\n\t\t\tprimary key autoincrement,\n\tprojectId integer\n\t\treferences projects,\n\torderId text\n);\n\ncreate table events\n(\n\tid integer not null\n\t\tconstraint event_pk\n\t\t\tprimary key autoincrement,\n\tuserId integer\n\t\treferences users,\n\tcode text,\n\tjson text\n);\n\ncreate table packages\n(\n\tid integer not null\n\t\tconstraint request_pk\n\t\t\tprimary key autoincrement,\n\tuserId integer\n\t\treferences users,\n\tjson text,\n    uuid text\n);\n\ncreate table tutorialStepMarks\n(\n\tid integer not null\n\t\tconstraint level_resource_pk\n\t\t\tprimary key autoincrement,\n\tuserId integer\n\t\treferences users,\n\tstep integer\n);\n\ncreate table levelResources\n(\n\tid integer not null\n\t\tconstraint level_resource_pk\n\t\t\tprimary key autoincrement,\n\tuserId integer\n\t\treferences users,\n\ttype integer,\n\tname text,\n\tamount integer\n);\n\ncreate table currencyAccrualsInfo\n(\n\tid integer not null\n\t\tconstraint currency_accrual_info_pk\n\t\t\tprimary key autoincrement,\n\tuserId integer\n\t\treferences users,\n\tupdateTimestamp integer,\n    updateSessionId integer\n);\n\ncreate table currencyAccruals\n(\n\tid integer not null\n\t\tconstraint currency_accrual_pk\n\t\t\tprimary key autoincrement,\n\tuserId integer\n\t\treferences users,\n\ttype integer,\n\tsource text,\n\tname text,\n\tamount integer\n);\n\n\ncreate table userParameters\n(\n\tid integer not null\n\t\tconstraint currency_accrual_pk\n\t\t\tprimary key autoincrement,\n\tuserId integer\n\t\treferences users,\n\tkey text,\n\tupdated integer,\n\tboolValue integer,\n\tlongValue integer,\n\tdoubleValue real,\n\tstringValue text\n);\n\n\ncreate table userParametersInfo\n(\n\tid integer not null\n\t\tconstraint currency_accrual_pk\n\t\t\tprimary key autoincrement,\n\tuserId integer\n\t\treferences users,\n\tkey text,\n\tclearMark integer\n);\n";

		public Migrator(IDatabase database)
		{
		}

		public void Migrate()
		{
		}
	}
}
