using Microsoft.Extensions.DependencyInjection;
using WayBill.Integration.Models;

namespace WayBill.Integration;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers WayBillServiceClient with the DI container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Configuration action for WayBillServiceOptions.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddWayBillService(this IServiceCollection services,
        Action<WayBillServiceOptions> configure)
    {
        services.Configure(configure);

        services.AddHttpClient<SoapClient>();
        services.AddTransient<WayBillServiceClient>();

        return services;
    }

    /// <summary>
    /// Registers InvoiceServiceClient (NTOS Invoice service) with the DI container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Configuration action for InvoiceServiceOptions.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddInvoiceService(this IServiceCollection services,
        Action<InvoiceServiceOptions> configure)
    {
        services.Configure(configure);

        services.AddHttpClient<InvoiceSoapClient>();
        services.AddTransient<InvoiceServiceClient>();

        return services;
    }
}
