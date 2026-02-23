using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace DeveloperSample.Syncing
{
    public class SyncTest
    {
        [Fact]
        public async Task CanInitializeCollection()
        {
            var debug = new SyncDebug();
            var items = new List<string> { "one", "two" };
            var result = await debug.InitializeList(items);
            Assert.Equal(items.Count, result.Count);
        }

        [Fact]
        public async Task ItemsOnlyInitializeOnce()
        {
            var debug = new SyncDebug();
            var count = 0;

            var dictionary = await debug.InitializeDictionary(i =>
            {
                Thread.Sleep(1); // Simulate work
                Interlocked.Increment(ref count); // Increment once per item
                return i.ToString();
            });

            Assert.Equal(100, count);  // Expecting count to be 100 since each item is processed once
            Assert.Equal(100, dictionary.Count); // Expecting dictionary to have 100 unique items
        }
    }
}