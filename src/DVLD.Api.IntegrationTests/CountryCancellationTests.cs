using DVLD.Api.Data.Interfaces;
using DVLD.Shared;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace DVLD.Api.IntegrationTests
{
    public class CountryCancellationTests
    {
        [Fact]
        public async Task CanceledRequestToken_ReachesCountryRepository()
        {
            using var factory = new BlockingCountryWebApplicationFactory();
            using var client = factory.CreateClient();
            var repository = factory.Services.GetRequiredService<BlockingCountryRepository>();

            using var cts = new CancellationTokenSource();
            var sendTask = client.GetAsync("/api/Country", cts.Token);

            var requestToken = await repository.Entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.False(requestToken.IsCancellationRequested);

            cts.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => sendTask);
            Assert.True(requestToken.IsCancellationRequested);
        }

        private sealed class BlockingCountryWebApplicationFactory : CustomWebApplicationFactory
        {
            protected override void ConfigureWebHost(IWebHostBuilder builder)
            {
                base.ConfigureWebHost(builder);

                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(ICountryRepository));

                    if (descriptor is not null)
                    {
                        services.Remove(descriptor);
                    }

                    services.AddSingleton<BlockingCountryRepository>();
                    services.AddSingleton<ICountryRepository>(
                        sp => sp.GetRequiredService<BlockingCountryRepository>());
                });
            }
        }

        private sealed class BlockingCountryRepository : ICountryRepository
        {
            public TaskCompletionSource<CancellationToken> Entered { get; } =
                new(TaskCreationOptions.RunContinuationsAsynchronously);

            public async Task<List<CountryDto>> GetAllAsync(CancellationToken cancellationToken = default)
            {
                Entered.TrySetResult(cancellationToken);
                await Task.Delay(Timeout.Infinite, cancellationToken);
                return [];
            }

            public Task<CountryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            {
                Entered.TrySetResult(cancellationToken);
                return Task.FromCanceled<CountryDto?>(cancellationToken);
            }
        }
    }
}
