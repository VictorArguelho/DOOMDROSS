public static class Extensions
{
    public static string ToString(this DirectionCode directionCode)
    {
        return directionCode switch
        {
            DirectionCode.Down => "Down",
            DirectionCode.Left => "Left",
            DirectionCode.Up => "Up",
            DirectionCode.Right => "Right",
            _ => throw new System.ArgumentOutOfRangeException(nameof(directionCode), directionCode, null)
        };
    }

    public static Direction ToDirection(this DirectionCode directionCode) =>
        new(directionCode);
}