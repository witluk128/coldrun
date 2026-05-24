using codingTask.Enums;

namespace codingTask.Helper;

public class TruckStatusConstraint : IRouteConstraint
{
    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
    {
        var value = values[routeKey]?.ToString();
        return Enum.TryParse(value, true, out TruckStatus _);
    }
}
