using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace project_heelmeesters.Server.Utilities;

public static class TypeUtilities
{
    public static string ToStringValue(Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        if (field == null) throw new ArgumentException("Invalid enum value", nameof(value));
        var attr = field.GetCustomAttribute<DisplayAttribute>();
        return attr?.Name ?? value.ToString();
    }
}