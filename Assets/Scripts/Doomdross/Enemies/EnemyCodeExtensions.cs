using System;

public static class EnemyCodeExtensions
{
    public static bool TryParse(string value, out EnemyCode enemyCode)
    {
        return Enum.TryParse(value, true, out enemyCode)
            && Enum.IsDefined(typeof(EnemyCode), enemyCode);
    }
}