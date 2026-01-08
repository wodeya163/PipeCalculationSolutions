using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.DependencyInjection;
using PipeCalcul.Data;
using Microsoft.VSDiagnostics;

namespace PipeCalcul.Benchmarks
{
    [CPUUsageDiagnoser]
    public class StartupBenchmarks
    {
        private ServiceCollection _services = null !;
        [GlobalSetup]
        public void Setup()
        {
            _services = new ServiceCollection();
            _services.AddSingleton<DatabaseContext>();
        // register minimal services required by DatabaseContext
        }

        [Benchmark]
        public void BuildServiceProvider()
        {
            using var sp = _services.BuildServiceProvider();
        }

        [Benchmark]
        public async Task InitializeDatabaseAsyncBenchmark()
        {
            using var sp = _services.BuildServiceProvider();
            var db = sp.GetRequiredService<DatabaseContext>();
            await db.InitializeDatabaseAsync();
        }
    }
}