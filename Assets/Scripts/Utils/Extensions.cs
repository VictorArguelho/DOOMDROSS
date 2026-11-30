public static class Extensions
{
    public static string DirectionCodeToString(this DirectionCode directionCode)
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
}