using System.Text.Json;
using Stigg.Client.Exceptions;
using Stigg.Client.Models.V1.Customers.Entities;
using Stigg.Client.Models.V1.Customers.PaymentMethod;
using Stigg.Client.Models.V1.Events;
using Stigg.Client.Models.V1.Events.Beta.Customers;
using Stigg.Client.Models.V1.Plans;
using Stigg.Client.Models.V2.Usage;
using Addons = Stigg.Client.Models.V1.Addons;
using AddonsEntitlements = Stigg.Client.Models.V1.Addons.Entitlements;
using Contracts = Stigg.Client.Models.V1.Contracts;
using Coupons = Stigg.Client.Models.V1.Coupons;
using Credits = Stigg.Client.Models.V1.Credits;
using CustomCurrencies = Stigg.Client.Models.V1.Credits.CustomCurrencies;
using Customers = Stigg.Client.Models.V1.Customers;
using CustomersEntitlements = Stigg.Client.Models.V1Beta.Customers.Entitlements;
using Entities = Stigg.Client.Models.V1Beta.Customers.Entities;
using Entitlements = Stigg.Client.Models.V1.Plans.Entitlements;
using EntityTypes = Stigg.Client.Models.V1.EntityTypes;
using Features = Stigg.Client.Models.V1.Features;
using Governance = Stigg.Client.Models.V1Beta.Customers.Governance;
using Grants = Stigg.Client.Models.V1.Credits.Grants;
using Integrations = Stigg.Client.Models.V1.Customers.Integrations;
using Products = Stigg.Client.Models.V1.Products;
using PromotionalEntitlements = Stigg.Client.Models.V1.Customers.PromotionalEntitlements;
using Reservations = Stigg.Client.Models.V1.Credits.Reservations;
using Subscriptions = Stigg.Client.Models.V1.Subscriptions;
using Usage = Stigg.Client.Models.V1.Usage;
using V1BetaEntityTypes = Stigg.Client.Models.V1Beta.EntityTypes;

namespace Stigg.Client.Core;

/// <summary>
/// The base class for all API objects with properties.
///
/// <para>API objects such as enums do not inherit from this class.</para>
/// </summary>
public abstract record class ModelBase
{
    protected ModelBase(ModelBase modelBase)
    {
        // Nothing to copy. Just so that subclasses can define copy constructors.
    }

    internal static readonly JsonSerializerOptions SerializerOptions = new()
    {
        Converters =
        {
            new FrozenDictionaryConverterFactory(),
            new ApiEnumConverter<string, DataDefaultTrialConfigUnits>(),
            new ApiEnumConverter<string, DataDefaultTrialConfigTrialEndBehavior>(),
            new ApiEnumConverter<string, Type>(),
            new ApiEnumConverter<string, DataPricingType>(),
            new ApiEnumConverter<string, DataStatus>(),
            new ApiEnumConverter<string, PlanListResponseDefaultTrialConfigUnits>(),
            new ApiEnumConverter<string, PlanListResponseDefaultTrialConfigTrialEndBehavior>(),
            new ApiEnumConverter<string, PlanListResponseEntitlementType>(),
            new ApiEnumConverter<string, PlanListResponsePricingType>(),
            new ApiEnumConverter<string, PlanListResponseStatus>(),
            new ApiEnumConverter<string, PlanListChargesResponseBillingCadence>(),
            new ApiEnumConverter<string, PlanListChargesResponseBillingModel>(),
            new ApiEnumConverter<string, PlanListChargesResponseBillingPeriod>(),
            new ApiEnumConverter<string, PlanListChargesResponseCreditGrantCadence>(),
            new ApiEnumConverter<string, PlanListChargesResponsePriceCurrency>(),
            new ApiEnumConverter<string, PlanListChargesResponseTierFlatPriceCurrency>(),
            new ApiEnumConverter<string, PlanListChargesResponseTierUnitPriceCurrency>(),
            new ApiEnumConverter<string, PlanListChargesResponseTiersMode>(),
            new ApiEnumConverter<string, PlanListOverageChargesResponseBillingCadence>(),
            new ApiEnumConverter<string, PlanListOverageChargesResponseBillingModel>(),
            new ApiEnumConverter<string, PlanListOverageChargesResponseBillingPeriod>(),
            new ApiEnumConverter<string, PlanListOverageChargesResponseCreditGrantCadence>(),
            new ApiEnumConverter<string, PlanListOverageChargesResponsePriceCurrency>(),
            new ApiEnumConverter<string, PlanListOverageChargesResponseTierFlatPriceCurrency>(),
            new ApiEnumConverter<string, PlanListOverageChargesResponseTierUnitPriceCurrency>(),
            new ApiEnumConverter<string, PlanListOverageChargesResponseTiersMode>(),
            new ApiEnumConverter<string, Units>(),
            new ApiEnumConverter<string, TrialEndBehavior>(),
            new ApiEnumConverter<string, PricingType>(),
            new ApiEnumConverter<string, Status>(),
            new ApiEnumConverter<string, ChargesPricingType>(),
            new ApiEnumConverter<string, BillingPeriod>(),
            new ApiEnumConverter<string, Currency>(),
            new ApiEnumConverter<string, OverageBillingPeriod>(),
            new ApiEnumConverter<string, PricePeriodBillingPeriod>(),
            new ApiEnumConverter<string, CreditGrantCadence>(),
            new ApiEnumConverter<string, PriceCurrency>(),
            new ApiEnumConverter<string, FlatPriceCurrency>(),
            new ApiEnumConverter<string, UnitPriceCurrency>(),
            new ApiEnumConverter<string, Cadence>(),
            new ApiEnumConverter<string, AccordingTo>(),
            new ApiEnumConverter<string, ResetPeriod>(),
            new ApiEnumConverter<string, WeeklyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, YearlyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, BillingModel>(),
            new ApiEnumConverter<string, PricingModelPricePeriodBillingPeriod>(),
            new ApiEnumConverter<string, PricingModelPricePeriodCreditGrantCadence>(),
            new ApiEnumConverter<string, PricingModelPricePeriodPriceCurrency>(),
            new ApiEnumConverter<string, PricingModelPricePeriodTierFlatPriceCurrency>(),
            new ApiEnumConverter<string, PricingModelPricePeriodTierUnitPriceCurrency>(),
            new ApiEnumConverter<string, BillingCadence>(),
            new ApiEnumConverter<string, PricingModelMonthlyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, PricingModelResetPeriod>(),
            new ApiEnumConverter<string, TiersMode>(),
            new ApiEnumConverter<string, PricingModelWeeklyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, PricingModelYearlyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, PlanUpdateParamsDefaultTrialConfigUnits>(),
            new ApiEnumConverter<string, PlanUpdateParamsDefaultTrialConfigTrialEndBehavior>(),
            new ApiEnumConverter<string, PlanListParamsStatus>(),
            new ApiEnumConverter<string, MigrationType>(),
            new ApiEnumConverter<string, Entitlements::DataFeatureBehavior>(),
            new ApiEnumConverter<string, Entitlements::DataFeatureHiddenFromWidget>(),
            new ApiEnumConverter<string, Entitlements::DataFeatureResetPeriod>(),
            new ApiEnumConverter<string, Entitlements::YearlyResetPeriodConfigAccordingTo>(),
            new ApiEnumConverter<string, Entitlements::MonthlyResetPeriodConfigAccordingTo>(),
            new ApiEnumConverter<string, Entitlements::WeeklyResetPeriodConfigAccordingTo>(),
            new ApiEnumConverter<string, Entitlements::DataCreditBehavior>(),
            new ApiEnumConverter<string, Entitlements::DataCreditCadence>(),
            new ApiEnumConverter<string, Entitlements::DataCreditHiddenFromWidget>(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementCreateResponseDataFeatureBehavior
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementCreateResponseDataFeatureHiddenFromWidget
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementCreateResponseDataFeatureResetPeriod
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementCreateResponseDataFeatureResetPeriodConfigurationYearlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementCreateResponseDataFeatureResetPeriodConfigurationMonthlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementCreateResponseDataFeatureResetPeriodConfigurationWeeklyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementCreateResponseDataCreditBehavior
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementCreateResponseDataCreditCadence
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementCreateResponseDataCreditHiddenFromWidget
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementListResponseDataFeatureBehavior
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementListResponseDataFeatureHiddenFromWidget
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementListResponseDataFeatureResetPeriod
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementListResponseDataFeatureResetPeriodConfigurationYearlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementListResponseDataFeatureResetPeriodConfigurationMonthlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementListResponseDataFeatureResetPeriodConfigurationWeeklyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<string, Entitlements::EntitlementListResponseDataCreditBehavior>(),
            new ApiEnumConverter<string, Entitlements::EntitlementListResponseDataCreditCadence>(),
            new ApiEnumConverter<
                string,
                Entitlements::EntitlementListResponseDataCreditHiddenFromWidget
            >(),
            new ApiEnumConverter<string, Entitlements::Behavior>(),
            new ApiEnumConverter<string, Entitlements::HiddenFromWidget>(),
            new ApiEnumConverter<string, Entitlements::AccordingTo>(),
            new ApiEnumConverter<string, Entitlements::ResetPeriod>(),
            new ApiEnumConverter<string, Entitlements::WeeklyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, Entitlements::YearlyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, Entitlements::Cadence>(),
            new ApiEnumConverter<string, Entitlements::CreditBehavior>(),
            new ApiEnumConverter<string, Entitlements::CreditHiddenFromWidget>(),
            new ApiEnumConverter<string, Entitlements::BodyFeatureBehavior>(),
            new ApiEnumConverter<string, Entitlements::BodyFeatureHiddenFromWidget>(),
            new ApiEnumConverter<
                string,
                Entitlements::BodyFeatureMonthlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<string, Entitlements::BodyFeatureResetPeriod>(),
            new ApiEnumConverter<
                string,
                Entitlements::BodyFeatureWeeklyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Entitlements::BodyFeatureYearlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<string, Entitlements::BodyCreditBehavior>(),
            new ApiEnumConverter<string, Entitlements::BodyCreditCadence>(),
            new ApiEnumConverter<string, Entitlements::BodyCreditHiddenFromWidget>(),
            new ApiEnumConverter<string, Customers::DataVendorIdentifier>(),
            new ApiEnumConverter<string, Customers::CustomerResponseDataBillingCurrency>(),
            new ApiEnumConverter<string, Customers::CustomerResponseDataCouponID>(),
            new ApiEnumConverter<string, Customers::CustomerResponseDataDefaultPaymentMethodType>(),
            new ApiEnumConverter<
                string,
                Customers::CustomerResponseDataIntegrationVendorIdentifier
            >(),
            new ApiEnumConverter<string, Customers::CustomerResponseDataPassthroughZuoraCurrency>(),
            new ApiEnumConverter<string, Customers::CustomerListResponseBillingCurrency>(),
            new ApiEnumConverter<string, Customers::CustomerListResponseCouponID>(),
            new ApiEnumConverter<string, Customers::CustomerListResponseDefaultPaymentMethodType>(),
            new ApiEnumConverter<
                string,
                Customers::CustomerListResponseIntegrationVendorIdentifier
            >(),
            new ApiEnumConverter<string, Customers::CustomerListResponsePassthroughZuoraCurrency>(),
            new ApiEnumConverter<string, Customers::AccessDeniedReason>(),
            new ApiEnumConverter<string, Customers::FeatureStatus>(),
            new ApiEnumConverter<string, Customers::FeatureType>(),
            new ApiEnumConverter<string, Customers::ResetPeriod>(),
            new ApiEnumConverter<string, Customers::CreditAccessDeniedReason>(),
            new ApiEnumConverter<string, Customers::Status>(),
            new ApiEnumConverter<string, Customers::BillingState>(),
            new ApiEnumConverter<string, Customers::LatestInvoiceStatus>(),
            new ApiEnumConverter<string, Customers::BillingReason>(),
            new ApiEnumConverter<string, Customers::AmountCurrency>(),
            new ApiEnumConverter<string, Customers::State>(),
            new ApiEnumConverter<string, Customers::CustomerListInvoicesResponseState>(),
            new ApiEnumConverter<
                string,
                Customers::CustomerRetrieveEntitlementsResponseDataAccessDeniedReason
            >(),
            new ApiEnumConverter<string, Customers::EntitlementFeatureAccessDeniedReason>(),
            new ApiEnumConverter<string, Customers::EntitlementFeatureFeatureFeatureStatus>(),
            new ApiEnumConverter<string, Customers::EntitlementFeatureFeatureFeatureType>(),
            new ApiEnumConverter<string, Customers::EntitlementFeatureResetPeriod>(),
            new ApiEnumConverter<string, Customers::EntitlementCreditAccessDeniedReason>(),
            new ApiEnumConverter<string, Customers::EntitlementCreditReservationStatus>(),
            new ApiEnumConverter<string, Customers::BillingCurrency>(),
            new ApiEnumConverter<string, Customers::CouponID>(),
            new ApiEnumConverter<string, Customers::VendorIdentifier>(),
            new ApiEnumConverter<string, Customers::Currency>(),
            new ApiEnumConverter<string, Customers::OrderBy>(),
            new ApiEnumConverter<string, Customers::OrderDir>(),
            new ApiEnumConverter<string, Customers::CustomerProvisionParamsBillingCurrency>(),
            new ApiEnumConverter<string, Customers::CustomerProvisionParamsCouponID>(),
            new ApiEnumConverter<string, Customers::Type>(),
            new ApiEnumConverter<
                string,
                Customers::CustomerProvisionParamsIntegrationVendorIdentifier
            >(),
            new ApiEnumConverter<
                string,
                Customers::CustomerProvisionParamsPassthroughZuoraCurrency
            >(),
            new ApiEnumConverter<string, VendorIdentifier>(),
            new ApiEnumConverter<string, BillingCurrency>(),
            new ApiEnumConverter<string, PromotionalEntitlements::DataPeriod>(),
            new ApiEnumConverter<string, PromotionalEntitlements::DataResetPeriod>(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::YearlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::MonthlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::WeeklyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<string, PromotionalEntitlements::DataStatus>(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementListResponsePeriod
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementListResponseResetPeriod
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementListResponseResetPeriodConfigurationYearlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementListResponseResetPeriodConfigurationMonthlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementListResponseResetPeriodConfigurationWeeklyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementListResponseStatus
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementRevokeResponseDataPeriod
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementRevokeResponseDataResetPeriod
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementRevokeResponseDataResetPeriodConfigurationYearlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementRevokeResponseDataResetPeriodConfigurationMonthlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementRevokeResponseDataResetPeriodConfigurationWeeklyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::PromotionalEntitlementRevokeResponseDataStatus
            >(),
            new ApiEnumConverter<string, PromotionalEntitlements::AccordingTo>(),
            new ApiEnumConverter<string, PromotionalEntitlements::Period>(),
            new ApiEnumConverter<string, PromotionalEntitlements::ResetPeriod>(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::WeeklyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                PromotionalEntitlements::YearlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<string, PromotionalEntitlements::Status>(),
            new ApiEnumConverter<string, Integrations::IntegrationListResponseVendorIdentifier>(),
            new ApiEnumConverter<string, Integrations::VendorIdentifier>(),
            new ApiEnumConverter<string, Integrations::IntegrationLinkParamsVendorIdentifier>(),
            new ApiEnumConverter<string, IncludeArchived>(),
            new ApiEnumConverter<string, Subscriptions::PaymentCollection>(),
            new ApiEnumConverter<string, Subscriptions::DataPricingType>(),
            new ApiEnumConverter<string, Subscriptions::DataStatus>(),
            new ApiEnumConverter<string, Subscriptions::CancelReason>(),
            new ApiEnumConverter<string, Subscriptions::CouponStatus>(),
            new ApiEnumConverter<string, Subscriptions::CouponAmountsOffCurrency>(),
            new ApiEnumConverter<string, Subscriptions::ScheduleStatus>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionScheduleType>(),
            new ApiEnumConverter<string, Subscriptions::LatestInvoiceStatus>(),
            new ApiEnumConverter<string, Subscriptions::BillingReason>(),
            new ApiEnumConverter<string, Subscriptions::DataMinimumSpendCurrency>(),
            new ApiEnumConverter<string, Subscriptions::DataPaymentCollectionMethod>(),
            new ApiEnumConverter<string, Subscriptions::PriceCurrency>(),
            new ApiEnumConverter<string, Subscriptions::PriceTierFlatPriceCurrency>(),
            new ApiEnumConverter<string, Subscriptions::PriceTierUnitPriceCurrency>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionEntitlementType>(),
            new ApiEnumConverter<string, Subscriptions::TrialTrialEndBehavior>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponsePaymentCollection
            >(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionListResponsePricingType>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionListResponseStatus>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionListResponseCancelReason>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionListResponseCouponStatus>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponseCouponAmountsOffCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponseFutureUpdateScheduleStatus
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponseFutureUpdateSubscriptionScheduleType
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponseLatestInvoiceStatus
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponseLatestInvoiceBillingReason
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponseMinimumSpendCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponsePaymentCollectionMethod
            >(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionListResponsePriceCurrency>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponsePriceTierFlatPriceCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponsePriceTierUnitPriceCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponseSubscriptionEntitlementType
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionListResponseTrialTrialEndBehavior
            >(),
            new ApiEnumConverter<string, Subscriptions::AccessDeniedReason>(),
            new ApiEnumConverter<string, Subscriptions::UnionObjectVariant0Type>(),
            new ApiEnumConverter<string, Subscriptions::FeatureStatus>(),
            new ApiEnumConverter<string, Subscriptions::FeatureType>(),
            new ApiEnumConverter<string, Subscriptions::UnionObjectVariant0ResetPeriod>(),
            new ApiEnumConverter<string, Subscriptions::UnionObjectVariant1AccessDeniedReason>(),
            new ApiEnumConverter<string, Subscriptions::UnionObjectVariant1Type>(),
            new ApiEnumConverter<string, Subscriptions::ReservationStatus>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionProvisionResponseDataStatus>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionPaymentCollection
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionPricingType
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionStatus
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionCancelReason
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionCouponStatus
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionCouponAmountsOffCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionFutureUpdateScheduleStatus
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionFutureUpdateSubscriptionScheduleType
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionLatestInvoiceStatus
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionLatestInvoiceBillingReason
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionMinimumSpendCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionPaymentCollectionMethod
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionPriceCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionPriceTierFlatPriceCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionPriceTierUnitPriceCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionSubscriptionEntitlementType
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionResponseDataSubscriptionTrialTrialEndBehavior
            >(),
            new ApiEnumConverter<string, Subscriptions::Currency>(),
            new ApiEnumConverter<string, Subscriptions::BillingCycleAnchor>(),
            new ApiEnumConverter<string, Subscriptions::ProrationBehavior>(),
            new ApiEnumConverter<string, Subscriptions::BillingPeriod>(),
            new ApiEnumConverter<string, Subscriptions::Type>(),
            new ApiEnumConverter<string, Subscriptions::AccordingTo>(),
            new ApiEnumConverter<string, Subscriptions::ResetPeriod>(),
            new ApiEnumConverter<
                string,
                Subscriptions::WeeklyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::YearlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<string, Subscriptions::Cadence>(),
            new ApiEnumConverter<string, Subscriptions::MinimumSpendCurrency>(),
            new ApiEnumConverter<string, Subscriptions::PriceOverrideCurrency>(),
            new ApiEnumConverter<string, Subscriptions::ScheduleStrategy>(),
            new ApiEnumConverter<string, Subscriptions::PricingType>(),
            new ApiEnumConverter<string, Subscriptions::Status>(),
            new ApiEnumConverter<string, Subscriptions::CancellationAction>(),
            new ApiEnumConverter<string, Subscriptions::CancellationTime>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionBillingPeriod>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionChargeType>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionMigrationTime>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionPreviewParamsAppliedCouponDiscountAmountsOffCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionPreviewParamsBillingCycleAnchor
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionPreviewParamsBillingInformationProrationBehavior
            >(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionPreviewParamsBillingPeriod>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionPreviewParamsChargeType>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionPreviewParamsScheduleStrategy
            >(),
            new ApiEnumConverter<string, Subscriptions::TrialEndBehavior>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsAppliedCouponDiscountAmountsOffCurrency
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsBillingCycleAnchor
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsBillingInformationProrationBehavior
            >(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionProvisionParamsBillingPeriod>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionProvisionParamsChargeType>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsEntitlementFeatureMonthlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsEntitlementFeatureResetPeriod
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsEntitlementFeatureWeeklyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsEntitlementFeatureYearlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsEntitlementCreditCadence
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsMinimumSpendCurrency
            >(),
            new ApiEnumConverter<string, Subscriptions::PaymentCollectionMethod>(),
            new ApiEnumConverter<string, Subscriptions::CreditGrantCadence>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsPriceOverrideCurrency
            >(),
            new ApiEnumConverter<string, Subscriptions::FlatPriceCurrency>(),
            new ApiEnumConverter<string, Subscriptions::UnitPriceCurrency>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsScheduleStrategy
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionProvisionParamsTrialOverrideConfigurationTrialEndBehavior
            >(),
            new ApiEnumConverter<string, Coupons::DataAmountsOffCurrency>(),
            new ApiEnumConverter<string, Coupons::Source>(),
            new ApiEnumConverter<string, Coupons::DataStatus>(),
            new ApiEnumConverter<string, Coupons::DataType>(),
            new ApiEnumConverter<string, Coupons::CouponListResponseAmountsOffCurrency>(),
            new ApiEnumConverter<string, Coupons::CouponListResponseSource>(),
            new ApiEnumConverter<string, Coupons::CouponListResponseStatus>(),
            new ApiEnumConverter<string, Coupons::CouponListResponseType>(),
            new ApiEnumConverter<string, Coupons::Currency>(),
            new ApiEnumConverter<string, Coupons::Status>(),
            new ApiEnumConverter<string, Coupons::Type>(),
            new ApiEnumConverter<string, WarningCode>(),
            new ApiEnumConverter<string, Warning>(),
            new ApiEnumConverter<string, Order>(),
            new ApiEnumConverter<string, Scope>(),
            new ApiEnumConverter<string, SortBy>(),
            new ApiEnumConverter<string, Credits::GrantExpirationPeriod>(),
            new ApiEnumConverter<string, Credits::ThresholdType>(),
            new ApiEnumConverter<string, Credits::EventType>(),
            new ApiEnumConverter<string, Credits::CreditListLedgerResponseEventType>(),
            new ApiEnumConverter<string, Credits::TimeRange>(),
            new ApiEnumConverter<string, Grants::DataGrantType>(),
            new ApiEnumConverter<string, Grants::BillingReason>(),
            new ApiEnumConverter<string, Grants::Status>(),
            new ApiEnumConverter<string, Grants::PaymentCollection>(),
            new ApiEnumConverter<string, Grants::SourceType>(),
            new ApiEnumConverter<string, Grants::DataStatus>(),
            new ApiEnumConverter<string, Grants::SyncStateStatus>(),
            new ApiEnumConverter<string, Grants::VendorIdentifier>(),
            new ApiEnumConverter<string, Grants::GrantListResponseGrantType>(),
            new ApiEnumConverter<string, Grants::GrantListResponseLatestInvoiceBillingReason>(),
            new ApiEnumConverter<string, Grants::GrantListResponseLatestInvoiceStatus>(),
            new ApiEnumConverter<string, Grants::GrantListResponsePaymentCollection>(),
            new ApiEnumConverter<string, Grants::GrantListResponseSourceType>(),
            new ApiEnumConverter<string, Grants::GrantListResponseStatus>(),
            new ApiEnumConverter<string, Grants::GrantListResponseSyncStateStatus>(),
            new ApiEnumConverter<string, Grants::GrantListResponseSyncStateVendorIdentifier>(),
            new ApiEnumConverter<string, Grants::GrantType>(),
            new ApiEnumConverter<string, Grants::Currency>(),
            new ApiEnumConverter<string, Grants::PaymentCollectionMethod>(),
            new ApiEnumConverter<string, CustomCurrencies::Status>(),
            new ApiEnumConverter<string, Reservations::Status>(),
            new ApiEnumConverter<string, Features::DataFeatureStatus>(),
            new ApiEnumConverter<string, Features::DataFeatureType>(),
            new ApiEnumConverter<string, Features::DataMeterAggregationFunction>(),
            new ApiEnumConverter<string, Features::DataMeterFilterConditionOperation>(),
            new ApiEnumConverter<string, Features::DataMeterType>(),
            new ApiEnumConverter<string, Features::DataUnitTransformationRound>(),
            new ApiEnumConverter<string, Features::FeatureListFeaturesResponseFeatureStatus>(),
            new ApiEnumConverter<string, Features::FeatureListFeaturesResponseFeatureType>(),
            new ApiEnumConverter<
                string,
                Features::FeatureListFeaturesResponseMeterAggregationFunction
            >(),
            new ApiEnumConverter<
                string,
                Features::FeatureListFeaturesResponseMeterFilterConditionOperation
            >(),
            new ApiEnumConverter<string, Features::FeatureListFeaturesResponseMeterType>(),
            new ApiEnumConverter<
                string,
                Features::FeatureListFeaturesResponseUnitTransformationRound
            >(),
            new ApiEnumConverter<string, Features::FeatureType>(),
            new ApiEnumConverter<string, Features::FeatureStatus>(),
            new ApiEnumConverter<string, Features::Function>(),
            new ApiEnumConverter<string, Features::Operation>(),
            new ApiEnumConverter<string, Features::MeterType>(),
            new ApiEnumConverter<string, Features::Round>(),
            new ApiEnumConverter<string, Features::FeatureListFeaturesParamsFeatureType>(),
            new ApiEnumConverter<string, Features::FeatureListFeaturesParamsMeterType>(),
            new ApiEnumConverter<string, Features::Status>(),
            new ApiEnumConverter<
                string,
                Features::FeatureUpdateFeatureParamsMeterAggregationFunction
            >(),
            new ApiEnumConverter<
                string,
                Features::FeatureUpdateFeatureParamsMeterFilterConditionOperation
            >(),
            new ApiEnumConverter<
                string,
                Features::FeatureUpdateFeatureParamsUnitTransformationRound
            >(),
            new ApiEnumConverter<string, Addons::Type>(),
            new ApiEnumConverter<string, Addons::DataPricingType>(),
            new ApiEnumConverter<string, Addons::DataStatus>(),
            new ApiEnumConverter<string, Addons::AddonListResponseEntitlementType>(),
            new ApiEnumConverter<string, Addons::AddonListResponsePricingType>(),
            new ApiEnumConverter<string, Addons::AddonListResponseStatus>(),
            new ApiEnumConverter<string, Addons::AddonListChargesResponseBillingCadence>(),
            new ApiEnumConverter<string, Addons::AddonListChargesResponseBillingModel>(),
            new ApiEnumConverter<string, Addons::AddonListChargesResponseBillingPeriod>(),
            new ApiEnumConverter<string, Addons::AddonListChargesResponseCreditGrantCadence>(),
            new ApiEnumConverter<string, Addons::AddonListChargesResponsePriceCurrency>(),
            new ApiEnumConverter<string, Addons::AddonListChargesResponseTierFlatPriceCurrency>(),
            new ApiEnumConverter<string, Addons::AddonListChargesResponseTierUnitPriceCurrency>(),
            new ApiEnumConverter<string, Addons::AddonListChargesResponseTiersMode>(),
            new ApiEnumConverter<string, Addons::PricingType>(),
            new ApiEnumConverter<string, Addons::Status>(),
            new ApiEnumConverter<string, Addons::ChargesPricingType>(),
            new ApiEnumConverter<string, Addons::BillingPeriod>(),
            new ApiEnumConverter<string, Addons::Currency>(),
            new ApiEnumConverter<string, Addons::OverageBillingPeriod>(),
            new ApiEnumConverter<string, Addons::PricePeriodBillingPeriod>(),
            new ApiEnumConverter<string, Addons::CreditGrantCadence>(),
            new ApiEnumConverter<string, Addons::PriceCurrency>(),
            new ApiEnumConverter<string, Addons::FlatPriceCurrency>(),
            new ApiEnumConverter<string, Addons::UnitPriceCurrency>(),
            new ApiEnumConverter<string, Addons::Cadence>(),
            new ApiEnumConverter<string, Addons::AccordingTo>(),
            new ApiEnumConverter<string, Addons::ResetPeriod>(),
            new ApiEnumConverter<string, Addons::WeeklyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, Addons::YearlyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, Addons::BillingModel>(),
            new ApiEnumConverter<string, Addons::PricingModelPricePeriodBillingPeriod>(),
            new ApiEnumConverter<string, Addons::PricingModelPricePeriodCreditGrantCadence>(),
            new ApiEnumConverter<string, Addons::PricingModelPricePeriodPriceCurrency>(),
            new ApiEnumConverter<string, Addons::PricingModelPricePeriodTierFlatPriceCurrency>(),
            new ApiEnumConverter<string, Addons::PricingModelPricePeriodTierUnitPriceCurrency>(),
            new ApiEnumConverter<string, Addons::BillingCadence>(),
            new ApiEnumConverter<
                string,
                Addons::PricingModelMonthlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<string, Addons::PricingModelResetPeriod>(),
            new ApiEnumConverter<string, Addons::TiersMode>(),
            new ApiEnumConverter<
                string,
                Addons::PricingModelWeeklyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                Addons::PricingModelYearlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<string, Addons::AddonUpdateParamsStatus>(),
            new ApiEnumConverter<string, Addons::AddonListParamsStatus>(),
            new ApiEnumConverter<string, Addons::MigrationType>(),
            new ApiEnumConverter<string, AddonsEntitlements::DataFeatureBehavior>(),
            new ApiEnumConverter<string, AddonsEntitlements::DataFeatureHiddenFromWidget>(),
            new ApiEnumConverter<string, AddonsEntitlements::DataFeatureResetPeriod>(),
            new ApiEnumConverter<string, AddonsEntitlements::YearlyResetPeriodConfigAccordingTo>(),
            new ApiEnumConverter<string, AddonsEntitlements::MonthlyResetPeriodConfigAccordingTo>(),
            new ApiEnumConverter<string, AddonsEntitlements::WeeklyResetPeriodConfigAccordingTo>(),
            new ApiEnumConverter<string, AddonsEntitlements::DataCreditBehavior>(),
            new ApiEnumConverter<string, AddonsEntitlements::DataCreditCadence>(),
            new ApiEnumConverter<string, AddonsEntitlements::DataCreditHiddenFromWidget>(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementCreateResponseDataFeatureBehavior
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementCreateResponseDataFeatureHiddenFromWidget
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementCreateResponseDataFeatureResetPeriod
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementCreateResponseDataFeatureResetPeriodConfigurationYearlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementCreateResponseDataFeatureResetPeriodConfigurationMonthlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementCreateResponseDataFeatureResetPeriodConfigurationWeeklyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementCreateResponseDataCreditBehavior
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementCreateResponseDataCreditCadence
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementCreateResponseDataCreditHiddenFromWidget
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementListResponseDataFeatureBehavior
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementListResponseDataFeatureHiddenFromWidget
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementListResponseDataFeatureResetPeriod
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementListResponseDataFeatureResetPeriodConfigurationYearlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementListResponseDataFeatureResetPeriodConfigurationMonthlyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementListResponseDataFeatureResetPeriodConfigurationWeeklyResetPeriodConfigAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementListResponseDataCreditBehavior
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementListResponseDataCreditCadence
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::EntitlementListResponseDataCreditHiddenFromWidget
            >(),
            new ApiEnumConverter<string, AddonsEntitlements::Behavior>(),
            new ApiEnumConverter<string, AddonsEntitlements::HiddenFromWidget>(),
            new ApiEnumConverter<string, AddonsEntitlements::AccordingTo>(),
            new ApiEnumConverter<string, AddonsEntitlements::ResetPeriod>(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::WeeklyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::YearlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<string, AddonsEntitlements::Cadence>(),
            new ApiEnumConverter<string, AddonsEntitlements::CreditBehavior>(),
            new ApiEnumConverter<string, AddonsEntitlements::CreditHiddenFromWidget>(),
            new ApiEnumConverter<string, AddonsEntitlements::BodyFeatureBehavior>(),
            new ApiEnumConverter<string, AddonsEntitlements::BodyFeatureHiddenFromWidget>(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::BodyFeatureMonthlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<string, AddonsEntitlements::BodyFeatureResetPeriod>(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::BodyFeatureWeeklyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<
                string,
                AddonsEntitlements::BodyFeatureYearlyResetPeriodConfigurationAccordingTo
            >(),
            new ApiEnumConverter<string, AddonsEntitlements::BodyCreditBehavior>(),
            new ApiEnumConverter<string, AddonsEntitlements::BodyCreditCadence>(),
            new ApiEnumConverter<string, AddonsEntitlements::BodyCreditHiddenFromWidget>(),
            new ApiEnumConverter<string, Usage::WarningCode>(),
            new ApiEnumConverter<string, Usage::Warning>(),
            new ApiEnumConverter<string, Usage::Type>(),
            new ApiEnumConverter<string, Usage::UpdateBehavior>(),
            new ApiEnumConverter<string, Usage::UsageReportParamsUsageUpdateBehavior>(),
            new ApiEnumConverter<string, Products::DataStatus>(),
            new ApiEnumConverter<
                string,
                Products::DataProductSettingsSubscriptionCancellationTime
            >(),
            new ApiEnumConverter<string, Products::DataProductSettingsSubscriptionEndSetup>(),
            new ApiEnumConverter<string, Products::DataProductSettingsSubscriptionStartSetup>(),
            new ApiEnumConverter<string, Products::ProductListProductsResponseStatus>(),
            new ApiEnumConverter<
                string,
                Products::ProductListProductsResponseProductSettingsSubscriptionCancellationTime
            >(),
            new ApiEnumConverter<
                string,
                Products::ProductListProductsResponseProductSettingsSubscriptionEndSetup
            >(),
            new ApiEnumConverter<
                string,
                Products::ProductListProductsResponseProductSettingsSubscriptionStartSetup
            >(),
            new ApiEnumConverter<string, Products::Status>(),
            new ApiEnumConverter<string, Products::SubscriptionCancellationTime>(),
            new ApiEnumConverter<string, Products::SubscriptionEndSetup>(),
            new ApiEnumConverter<string, Products::SubscriptionStartSetup>(),
            new ApiEnumConverter<string, Products::Behavior>(),
            new ApiEnumConverter<string, Contracts::BillingState>(),
            new ApiEnumConverter<string, Contracts::Status>(),
            new ApiEnumConverter<string, Contracts::BillingReason>(),
            new ApiEnumConverter<string, Contracts::AmountCurrency>(),
            new ApiEnumConverter<string, Contracts::State>(),
            new ApiEnumConverter<string, Contracts::ContractRetrieveResponseDataBillingState>(),
            new ApiEnumConverter<
                string,
                Contracts::ContractRetrieveResponseDataLatestInvoiceStatus
            >(),
            new ApiEnumConverter<
                string,
                Contracts::ContractRetrieveResponseDataLatestInvoiceBillingReason
            >(),
            new ApiEnumConverter<
                string,
                Contracts::ContractRetrieveResponseDataNextInvoiceAmountCurrency
            >(),
            new ApiEnumConverter<string, Contracts::ContractRetrieveResponseDataState>(),
            new ApiEnumConverter<string, Contracts::ContractUpdateResponseDataBillingState>(),
            new ApiEnumConverter<
                string,
                Contracts::ContractUpdateResponseDataLatestInvoiceStatus
            >(),
            new ApiEnumConverter<
                string,
                Contracts::ContractUpdateResponseDataLatestInvoiceBillingReason
            >(),
            new ApiEnumConverter<
                string,
                Contracts::ContractUpdateResponseDataNextInvoiceAmountCurrency
            >(),
            new ApiEnumConverter<string, Contracts::ContractUpdateResponseDataState>(),
            new ApiEnumConverter<string, Contracts::ContractListResponseBillingState>(),
            new ApiEnumConverter<string, Contracts::ContractListResponseLatestInvoiceStatus>(),
            new ApiEnumConverter<
                string,
                Contracts::ContractListResponseLatestInvoiceBillingReason
            >(),
            new ApiEnumConverter<
                string,
                Contracts::ContractListResponseNextInvoiceAmountCurrency
            >(),
            new ApiEnumConverter<string, Contracts::ContractListResponseState>(),
            new ApiEnumConverter<string, Contracts::ContractDeleteResponseDataBillingState>(),
            new ApiEnumConverter<
                string,
                Contracts::ContractDeleteResponseDataLatestInvoiceStatus
            >(),
            new ApiEnumConverter<
                string,
                Contracts::ContractDeleteResponseDataLatestInvoiceBillingReason
            >(),
            new ApiEnumConverter<
                string,
                Contracts::ContractDeleteResponseDataNextInvoiceAmountCurrency
            >(),
            new ApiEnumConverter<string, Contracts::ContractDeleteResponseDataState>(),
            new ApiEnumConverter<string, Contracts::Currency>(),
            new ApiEnumConverter<string, Contracts::BillingCycleAnchor>(),
            new ApiEnumConverter<string, Contracts::ProrationBehavior>(),
            new ApiEnumConverter<string, Contracts::BillingPeriod>(),
            new ApiEnumConverter<string, Contracts::Type>(),
            new ApiEnumConverter<string, Contracts::AccordingTo>(),
            new ApiEnumConverter<string, Contracts::ResetPeriod>(),
            new ApiEnumConverter<string, Contracts::WeeklyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, Contracts::YearlyResetPeriodConfigurationAccordingTo>(),
            new ApiEnumConverter<string, Contracts::Cadence>(),
            new ApiEnumConverter<string, Contracts::MinimumSpendCurrency>(),
            new ApiEnumConverter<string, Contracts::PaymentCollectionMethod>(),
            new ApiEnumConverter<string, Contracts::CreditGrantCadence>(),
            new ApiEnumConverter<string, Contracts::PriceOverrideCurrency>(),
            new ApiEnumConverter<string, Contracts::FlatPriceCurrency>(),
            new ApiEnumConverter<string, Contracts::UnitPriceCurrency>(),
            new ApiEnumConverter<string, Contracts::ScheduleStrategy>(),
            new ApiEnumConverter<string, Contracts::TrialEndBehavior>(),
            new ApiEnumConverter<string, EntityTypes::IncludeArchived>(),
            new ApiEnumConverter<string, CustomersEntitlements::AccessDeniedReason>(),
            new ApiEnumConverter<string, CustomersEntitlements::FeatureStatus>(),
            new ApiEnumConverter<string, CustomersEntitlements::FeatureType>(),
            new ApiEnumConverter<string, CustomersEntitlements::ResetPeriod>(),
            new ApiEnumConverter<string, CustomersEntitlements::CreditAccessDeniedReason>(),
            new ApiEnumConverter<string, CustomersEntitlements::Status>(),
            new ApiEnumConverter<string, Entities::IncludeArchived>(),
            new ApiEnumConverter<string, Governance::Order>(),
            new ApiEnumConverter<string, Governance::Scope>(),
            new ApiEnumConverter<string, Governance::SortBy>(),
            new ApiEnumConverter<string, V1BetaEntityTypes::IncludeArchived>(),
            new ApiEnumConverter<string, UpdateBehavior>(),
        },
    };

    internal static readonly JsonSerializerOptions ToStringSerializerOptions = new(
        SerializerOptions
    )
    {
        WriteIndented = true,
    };

    /// <summary>
    /// Validates that all required fields are set and that each field's value is of the expected type.
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="StiggInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public abstract void Validate();
}
