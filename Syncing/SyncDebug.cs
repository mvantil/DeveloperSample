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
        public List<string> InitializeList(IEnumerable<string> items)
        {
            var bag = new ConcurrentBag<string>();

            Parallel.ForEach(items, item =>
            {
                bag.Add(item);
            });

            return bag.ToList();
        }

        public Dictionary<int, string> InitializeDictionary(Func<int, string> getItem)
        {
            var itemsToInitialize = Enumerable.Range(0, 100);
            var concurrentDictionary = new ConcurrentDictionary<int, Lazy<string>>();

            Parallel.ForEach(itemsToInitialize, item =>
            {
                concurrentDictionary.GetOrAdd(
                    item,
                    key => new Lazy<string>(() => getItem(key), LazyThreadSafetyMode.ExecutionAndPublication)
                );
            });

            return concurrentDictionary.ToDictionary(
                kv => kv.Key,
                kv => kv.Value.Value
            );
        }
    }
}