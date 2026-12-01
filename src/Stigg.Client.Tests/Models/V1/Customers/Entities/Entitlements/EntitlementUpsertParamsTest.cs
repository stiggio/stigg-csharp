using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using Stigg.Client.Core;
using Stigg.Client.Models.V1.Customers.Entities.Entitlements;

namespace Stigg.Client.Tests.Models.V1.Customers.Entities.Entitlements;

public class EntitlementUpsertParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new EntitlementUpsertParams
        {
            ID = "id",
            EntityEntitlements =
            [
                new()
                {
                    EntityID = "workspace-001",
                    Cadence = "P1M",
                    CurrencyID = "currencyId",
                    FeatureID = "compute-minutes",
                    HasSoftLimit = true,
                    ParentID = "parentId",
                    ScopeEntityIds = ["NxI"],
                    UsageLimit = 1000,
                },
                new()
                {
                    EntityID = "workspace-002",
                    Cadence = "P1M",
                    CurrencyID = "cred-type-tokens",
                    FeatureID = "featureId",
                    HasSoftLimit = true,
                    ParentID = "workspace-001",
                    ScopeEntityIds = ["user-1"],
                    UsageLimit = 2000,
                },
            ],
            ResourceID = "resourceId",
            XAccountID = "X-ACCOUNT-ID",
            XEnvironmentID = "X-ENVIRONMENT-ID",
        };

        string expectedID = "id";
        List<EntityEntitlement> expectedEntityEntitlements =
        [
            new()
            {
                EntityID = "workspace-001",
                Cadence = "P1M",
                CurrencyID = "currencyId",
                FeatureID = "compute-minutes",
                HasSoftLimit = true,
                ParentID = "parentId",
                ScopeEntityIds = ["NxI"],
                UsageLimit = 1000,
            },
            new()
            {
                EntityID = "workspace-002",
                Cadence = "P1M",
                CurrencyID = "cred-type-tokens",
                FeatureID = "featureId",
                HasSoftLimit = true,
                ParentID = "workspace-001",
                ScopeEntityIds = ["user-1"],
                UsageLimit = 2000,
            },
        ];
        string expectedResourceID = "resourceId";
        string expectedXAccountID = "X-ACCOUNT-ID";
        string expectedXEnvironmentID = "X-ENVIRONMENT-ID";

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedEntityEntitlements.Count, parameters.EntityEntitlements.Count);
        for (int i = 0; i < expectedEntityEntitlements.Count; i++)
        {
            Assert.Equal(expectedEntityEntitlements[i], parameters.EntityEntitlements[i]);
        }
        Assert.Equal(expectedResourceID, parameters.ResourceID);
        Assert.Equal(expectedXAccountID, parameters.XAccountID);
        Assert.Equal(expectedXEnvironmentID, parameters.XEnvironmentID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new EntitlementUpsertParams
        {
            ID = "id",
            EntityEntitlements =
            [
                new()
                {
                    EntityID = "workspace-001",
                    Cadence = "P1M",
                    CurrencyID = "currencyId",
                    FeatureID = "compute-minutes",
                    HasSoftLimit = true,
                    ParentID = "parentId",
                    ScopeEntityIds = ["NxI"],
                    UsageLimit = 1000,
                },
                new()
                {
                    EntityID = "workspace-002",
                    Cadence = "P1M",
                    CurrencyID = "cred-type-tokens",
                    FeatureID = "featureId",
                    HasSoftLimit = true,
                    ParentID = "workspace-001",
                    ScopeEntityIds = ["user-1"],
                    UsageLimit = 2000,
                },
            ],
        };

        Assert.Null(parameters.ResourceID);
        Assert.False(parameters.RawQueryData.ContainsKey("resourceId"));
        Assert.Null(parameters.XAccountID);
        Assert.False(parameters.RawHeaderData.ContainsKey("X-ACCOUNT-ID"));
        Assert.Null(parameters.XEnvironmentID);
        Assert.False(parameters.RawHeaderData.ContainsKey("X-ENVIRONMENT-ID"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new EntitlementUpsertParams
        {
            ID = "id",
            EntityEntitlements =
            [
                new()
                {
                    EntityID = "workspace-001",
                    Cadence = "P1M",
                    CurrencyID = "currencyId",
                    FeatureID = "compute-minutes",
                    HasSoftLimit = true,
                    ParentID = "parentId",
                    ScopeEntityIds = ["NxI"],
                    UsageLimit = 1000,
                },
                new()
                {
                    EntityID = "workspace-002",
                    Cadence = "P1M",
                    CurrencyID = "cred-type-tokens",
                    FeatureID = "featureId",
                    HasSoftLimit = true,
                    ParentID = "workspace-001",
                    ScopeEntityIds = ["user-1"],
                    UsageLimit = 2000,
                },
            ],

            // Null should be interpreted as omitted for these properties
            ResourceID = null,
            XAccountID = null,
            XEnvironmentID = null,
        };

        Assert.Null(parameters.ResourceID);
        Assert.False(parameters.RawQueryData.ContainsKey("resourceId"));
        Assert.Null(parameters.XAccountID);
        Assert.False(parameters.RawHeaderData.ContainsKey("X-ACCOUNT-ID"));
        Assert.Null(parameters.XEnvironmentID);
        Assert.False(parameters.RawHeaderData.ContainsKey("X-ENVIRONMENT-ID"));
    }

    [Fact]
    public void Url_Works()
    {
        EntitlementUpsertParams parameters = new()
        {
            ID = "id",
            EntityEntitlements =
            [
                new()
                {
                    EntityID = "workspace-001",
                    Cadence = "P1M",
                    CurrencyID = "currencyId",
                    FeatureID = "compute-minutes",
                    HasSoftLimit = true,
                    ParentID = "parentId",
                    ScopeEntityIds = ["NxI"],
                    UsageLimit = 1000,
                },
                new()
                {
                    EntityID = "workspace-002",
                    Cadence = "P1M",
                    CurrencyID = "cred-type-tokens",
                    FeatureID = "featureId",
                    HasSoftLimit = true,
                    ParentID = "workspace-001",
                    ScopeEntityIds = ["user-1"],
                    UsageLimit = 2000,
                },
            ],
            ResourceID = "resourceId",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://edge.api.stigg.io/api/v1/customers/id/entities/entitlements?resourceId=resourceId"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        EntitlementUpsertParams parameters = new()
        {
            ID = "id",
            EntityEntitlements =
            [
                new()
                {
                    EntityID = "workspace-001",
                    Cadence = "P1M",
                    CurrencyID = "currencyId",
                    FeatureID = "compute-minutes",
                    HasSoftLimit = true,
                    ParentID = "parentId",
                    ScopeEntityIds = ["NxI"],
                    UsageLimit = 1000,
                },
                new()
                {
                    EntityID = "workspace-002",
                    Cadence = "P1M",
                    CurrencyID = "cred-type-tokens",
                    FeatureID = "featureId",
                    HasSoftLimit = true,
                    ParentID = "workspace-001",
                    ScopeEntityIds = ["user-1"],
                    UsageLimit = 2000,
                },
            ],
            XAccountID = "X-ACCOUNT-ID",
            XEnvironmentID = "X-ENVIRONMENT-ID",
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "My API Key" });

        Assert.Equal(["X-ACCOUNT-ID"], requestMessage.Headers.GetValues("X-ACCOUNT-ID"));
        Assert.Equal(["X-ENVIRONMENT-ID"], requestMessage.Headers.GetValues("X-ENVIRONMENT-ID"));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new EntitlementUpsertParams
        {
            ID = "id",
            EntityEntitlements =
            [
                new()
                {
                    EntityID = "workspace-001",
                    Cadence = "P1M",
                    CurrencyID = "currencyId",
                    FeatureID = "compute-minutes",
                    HasSoftLimit = true,
                    ParentID = "parentId",
                    ScopeEntityIds = ["NxI"],
                    UsageLimit = 1000,
                },
                new()
                {
                    EntityID = "workspace-002",
                    Cadence = "P1M",
                    CurrencyID = "cred-type-tokens",
                    FeatureID = "featureId",
                    HasSoftLimit = true,
                    ParentID = "workspace-001",
                    ScopeEntityIds = ["user-1"],
                    UsageLimit = 2000,
                },
            ],
            ResourceID = "resourceId",
            XAccountID = "X-ACCOUNT-ID",
            XEnvironmentID = "X-ENVIRONMENT-ID",
        };

        EntitlementUpsertParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class EntityEntitlementTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            Cadence = "PT869S",
            CurrencyID = "currencyId",
            FeatureID = "featureId",
            HasSoftLimit = true,
            ParentID = "parentId",
            ScopeEntityIds = ["NxI"],
            UsageLimit = 0,
        };

        string expectedEntityID = "entityId";
        string expectedCadence = "PT869S";
        string expectedCurrencyID = "currencyId";
        string expectedFeatureID = "featureId";
        bool expectedHasSoftLimit = true;
        string expectedParentID = "parentId";
        List<string> expectedScopeEntityIds = ["NxI"];
        double expectedUsageLimit = 0;

        Assert.Equal(expectedEntityID, model.EntityID);
        Assert.Equal(expectedCadence, model.Cadence);
        Assert.Equal(expectedCurrencyID, model.CurrencyID);
        Assert.Equal(expectedFeatureID, model.FeatureID);
        Assert.Equal(expectedHasSoftLimit, model.HasSoftLimit);
        Assert.Equal(expectedParentID, model.ParentID);
        Assert.NotNull(model.ScopeEntityIds);
        Assert.Equal(expectedScopeEntityIds.Count, model.ScopeEntityIds.Count);
        for (int i = 0; i < expectedScopeEntityIds.Count; i++)
        {
            Assert.Equal(expectedScopeEntityIds[i], model.ScopeEntityIds[i]);
        }
        Assert.Equal(expectedUsageLimit, model.UsageLimit);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            Cadence = "PT869S",
            CurrencyID = "currencyId",
            FeatureID = "featureId",
            HasSoftLimit = true,
            ParentID = "parentId",
            ScopeEntityIds = ["NxI"],
            UsageLimit = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EntityEntitlement>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            Cadence = "PT869S",
            CurrencyID = "currencyId",
            FeatureID = "featureId",
            HasSoftLimit = true,
            ParentID = "parentId",
            ScopeEntityIds = ["NxI"],
            UsageLimit = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EntityEntitlement>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedEntityID = "entityId";
        string expectedCadence = "PT869S";
        string expectedCurrencyID = "currencyId";
        string expectedFeatureID = "featureId";
        bool expectedHasSoftLimit = true;
        string expectedParentID = "parentId";
        List<string> expectedScopeEntityIds = ["NxI"];
        double expectedUsageLimit = 0;

        Assert.Equal(expectedEntityID, deserialized.EntityID);
        Assert.Equal(expectedCadence, deserialized.Cadence);
        Assert.Equal(expectedCurrencyID, deserialized.CurrencyID);
        Assert.Equal(expectedFeatureID, deserialized.FeatureID);
        Assert.Equal(expectedHasSoftLimit, deserialized.HasSoftLimit);
        Assert.Equal(expectedParentID, deserialized.ParentID);
        Assert.NotNull(deserialized.ScopeEntityIds);
        Assert.Equal(expectedScopeEntityIds.Count, deserialized.ScopeEntityIds.Count);
        for (int i = 0; i < expectedScopeEntityIds.Count; i++)
        {
            Assert.Equal(expectedScopeEntityIds[i], deserialized.ScopeEntityIds[i]);
        }
        Assert.Equal(expectedUsageLimit, deserialized.UsageLimit);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            Cadence = "PT869S",
            CurrencyID = "currencyId",
            FeatureID = "featureId",
            HasSoftLimit = true,
            ParentID = "parentId",
            ScopeEntityIds = ["NxI"],
            UsageLimit = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            ParentID = "parentId",
            UsageLimit = 0,
        };

        Assert.Null(model.Cadence);
        Assert.False(model.RawData.ContainsKey("cadence"));
        Assert.Null(model.CurrencyID);
        Assert.False(model.RawData.ContainsKey("currencyId"));
        Assert.Null(model.FeatureID);
        Assert.False(model.RawData.ContainsKey("featureId"));
        Assert.Null(model.HasSoftLimit);
        Assert.False(model.RawData.ContainsKey("hasSoftLimit"));
        Assert.Null(model.ScopeEntityIds);
        Assert.False(model.RawData.ContainsKey("scopeEntityIds"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            ParentID = "parentId",
            UsageLimit = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            ParentID = "parentId",
            UsageLimit = 0,

            // Null should be interpreted as omitted for these properties
            Cadence = null,
            CurrencyID = null,
            FeatureID = null,
            HasSoftLimit = null,
            ScopeEntityIds = null,
        };

        Assert.Null(model.Cadence);
        Assert.False(model.RawData.ContainsKey("cadence"));
        Assert.Null(model.CurrencyID);
        Assert.False(model.RawData.ContainsKey("currencyId"));
        Assert.Null(model.FeatureID);
        Assert.False(model.RawData.ContainsKey("featureId"));
        Assert.Null(model.HasSoftLimit);
        Assert.False(model.RawData.ContainsKey("hasSoftLimit"));
        Assert.Null(model.ScopeEntityIds);
        Assert.False(model.RawData.ContainsKey("scopeEntityIds"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            ParentID = "parentId",
            UsageLimit = 0,

            // Null should be interpreted as omitted for these properties
            Cadence = null,
            CurrencyID = null,
            FeatureID = null,
            HasSoftLimit = null,
            ScopeEntityIds = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            Cadence = "PT869S",
            CurrencyID = "currencyId",
            FeatureID = "featureId",
            HasSoftLimit = true,
            ScopeEntityIds = ["NxI"],
        };

        Assert.Null(model.ParentID);
        Assert.False(model.RawData.ContainsKey("parentId"));
        Assert.Null(model.UsageLimit);
        Assert.False(model.RawData.ContainsKey("usageLimit"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            Cadence = "PT869S",
            CurrencyID = "currencyId",
            FeatureID = "featureId",
            HasSoftLimit = true,
            ScopeEntityIds = ["NxI"],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            Cadence = "PT869S",
            CurrencyID = "currencyId",
            FeatureID = "featureId",
            HasSoftLimit = true,
            ScopeEntityIds = ["NxI"],

            ParentID = null,
            UsageLimit = null,
        };

        Assert.Null(model.ParentID);
        Assert.True(model.RawData.ContainsKey("parentId"));
        Assert.Null(model.UsageLimit);
        Assert.True(model.RawData.ContainsKey("usageLimit"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            Cadence = "PT869S",
            CurrencyID = "currencyId",
            FeatureID = "featureId",
            HasSoftLimit = true,
            ScopeEntityIds = ["NxI"],

            ParentID = null,
            UsageLimit = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EntityEntitlement
        {
            EntityID = "entityId",
            Cadence = "PT869S",
            CurrencyID = "currencyId",
            FeatureID = "featureId",
            HasSoftLimit = true,
            ParentID = "parentId",
            ScopeEntityIds = ["NxI"],
            UsageLimit = 0,
        };

        EntityEntitlement copied = new(model);

        Assert.Equal(model, copied);
    }
}
