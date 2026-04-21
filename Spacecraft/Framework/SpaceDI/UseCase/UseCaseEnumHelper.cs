// Author Oxe

namespace Spacecraft.Framework.SpaceDI.UseCase;

public static class UseCaseEnumHelper<T> where T : struct, Enum
{
    private enum ResultType
    {
        Ok, Error, Warning
    }

    private static readonly Dictionary<T, ResultType> _statuses = new();

    static UseCaseEnumHelper()
    {
        foreach (T value in Enum.GetValues<T>())
        {
            var name = value.ToString();
            var resultType = name.StartsWith("Ok") ? ResultType.Ok :
                name.StartsWith("Warn") ? ResultType.Warning :
                name.StartsWith("Error") ? ResultType.Error :
                throw new InvalidOperationException();
            _statuses[value] = resultType;
        }
    }

    public static bool IsOK(T status) => _statuses[status] == ResultType.Ok;
    public static bool IsError(T status) => _statuses[status] == ResultType.Error;
    public static bool IsWarning(T status) => _statuses[status] == ResultType.Warning;
}
