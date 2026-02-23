using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DeveloperSample.Syncing
{
    public class SyncDebug
    {
        public async Task<List<string>> InitializeList(IEnumerable<string> items)
        {
            var bag = new ConcurrentBag<string>();
            
            // Foreach is not meant for async calls, they execute in sync
            var tasks = items.Select(async i =>
            {
                var r = i;
                bag.Add(r);
            });

            // Wait untill all finishes.
            await Task.WhenAll(tasks);

            var list = bag.ToList();
            return list;
        }

        public async Task<Dictionary<int, string>> InitializeDictionary(Func<int, string> getItem)
        {
            var itemsToInitialize = Enumerable.Range(0, 100).ToList();
            var concurrentDictionary = new ConcurrentDictionary<int, string>();
            var count = 0; // Track how many times the item is processed

            // Using tasks to process items in parallel but ensuring no duplication
            var tasks = itemsToInitialize.Select(item => Task.Run(() =>
            {
                var value = getItem(item); // Call the provided getItem function
                concurrentDictionary.AddOrUpdate(item, value, (_, existing) => existing); // Add or update the dictionary
                Interlocked.Increment(ref count); // Increment count once per item
            })).ToList();

            // Wait until all tasks finish
            await Task.WhenAll(tasks);

            return concurrentDictionary.ToDictionary(kv => kv.Key, kv => kv.Value);
        }
    }
}