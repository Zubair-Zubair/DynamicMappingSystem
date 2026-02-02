using System;
using System.Collections.Generic;
using System.Linq;

namespace DynamicMappingSystem.Core
{
    public class MapHandler
    {
        private readonly Dictionary<(string, string), IMappingStrategy> _mappings;

        public MapHandler(IEnumerable<IMappingStrategy> strategies)
        {
            _mappings = strategies.ToDictionary(
                s => (s.SourceType, s.TargetType),
                s => s
            );
        }

        public object Map(object data, string sourceType, string targetType)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (string.IsNullOrWhiteSpace(sourceType))
                throw new ArgumentException("Source type must be provided.", nameof(sourceType));

            if (string.IsNullOrWhiteSpace(targetType))
                throw new ArgumentException("Target type must be provided.", nameof(targetType));


            var key = (sourceType, targetType);

            if (!_mappings.TryGetValue(key, out var strategy))
                throw new InvalidOperationException(
                    $"No mapping found from {sourceType} to {targetType}"
                );

            return strategy.Map(data);
        }
    }
}
