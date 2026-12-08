// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

namespace Microsoft.Azure.Workflows.ServiceProvider.Extensions.CosmosDB
{
    using Microsoft.Azure.WebJobs.Description;
    using Microsoft.Azure.WebJobs.Host.Config;
    using Microsoft.Azure.Workflows.ServiceProviders.Abstractions;

    /// <summary>
    /// Service Provider class which injects all the service operation provider..
    /// </summary>
    [Extension("CosmosDBServiceProvider", configurationSection: "CosmosDBServiceProvider")]
    public class CosmosDBServiceProvider : IExtensionConfigProvider
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CosmosDBServiceProvider"/> class.
        /// </summary>
        /// <param name="serviceOperationsProvider">Service operations provider.</param>
        /// <param name="operationsProvider">Operation provider.</param>
        public CosmosDBServiceProvider(
            ServiceOperationsProvider serviceOperationsProvider,
            CosmosDBServiceOperationProvider operationsProvider)
        {
            serviceOperationsProvider.RegisterService(serviceName: CosmosDBServiceOperationProvider.ServiceName, serviceOperationsProviderId: CosmosDBServiceOperationProvider.ServiceId, serviceOperationsProviderInstance: operationsProvider);
        }

        /// <summary>
        /// You can add any custom implementation in Initialize method.
        /// </summary>
        /// <param name="context">Context.</param>
        public void Initialize(ExtensionConfigContext context)
        {
        }
    }
}
