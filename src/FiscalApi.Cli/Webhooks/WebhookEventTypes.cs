namespace FiscalApi.Cli.Webhooks;

public static class WebhookEventTypes
{
    public const string InvoiceCancellationRequested = "invoice.cancellation_requested";

    public const string InvoiceCanceled = "invoice.canceled";

    public const string InvoiceCancellationRejected = "invoice.cancellation_rejected";

    public const string InvoiceRecovered = "invoice.recovered";

    public const string DownloadRequestCompleted = "download_request.completed";

    public const string DownloadRequestAbandoned = "download_request.abandoned";

    public const string DownloadRuleSuspended = "download_rule.suspended";

    public const string CreditBalanceLow = "credit_balance.low";

    public const string CreditBalanceCritical = "credit_balance.critical";

    public const string CreditBalanceDepleted = "credit_balance.depleted";

    public const string UsageOrderOpen = "usage_order.open";

    public const string UsageOrderPaid = "usage_order.paid";

    public const string UsageOrderWaived = "usage_order.waived";

    public const string UsageOrderUncollectible = "usage_order.uncollectible";

    public const string BillingSchemePayAsYouGo = "billing_scheme.pay_as_you_go";

    public const string BillingSchemePrepaid = "billing_scheme.prepaid";

    public static IReadOnlyList<string> Subscribable { get; } =
    [
        InvoiceCancellationRequested,
        InvoiceCanceled,
        InvoiceCancellationRejected,
        InvoiceRecovered,
        DownloadRequestCompleted,
        DownloadRequestAbandoned,
        DownloadRuleSuspended,
        CreditBalanceLow,
        CreditBalanceCritical,
        CreditBalanceDepleted,
        UsageOrderOpen,
        UsageOrderPaid,
        UsageOrderWaived,
        UsageOrderUncollectible,
        BillingSchemePayAsYouGo,
        BillingSchemePrepaid
    ];
}
