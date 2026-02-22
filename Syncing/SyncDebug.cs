using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DeveloperSample.Syncing
{
    public class SyncDebug
    {
        public async Task<List<string>> InitializeList(IEnumerable<string> items)
        {
            var bag = new ConcurrentBag<string>();
            await Task.Run(() =>
            {
                Parallel.ForEach(items, item =>
                {
                    bag.Add(item);
                });
            });
            return bag.ToList();
        }

        public async Task<Dictionary<int, string>> InitializeDictionary(Func<int, string> getItem)
        {
            var itemsToInitialize = Enumerable.Range(0, 100).ToList();
            var tasks = itemsToInitialize.Select(index => Task.Run(() => 
                new KeyValuePair<int, string>(index, getItem(index)))).ToList();
            var results = await Task.WhenAll(tasks);
            return results.ToDictionary(pair => pair.Key, pair => pair.Value);
        }
    }
}