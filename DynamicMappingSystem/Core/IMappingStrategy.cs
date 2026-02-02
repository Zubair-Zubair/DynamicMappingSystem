
namespace DynamicMappingSystem.Core
{
    public interface IMappingStrategy
    {
        string SourceType { get; }
        string TargetType { get; }
        object Map(object source);
    }
}
