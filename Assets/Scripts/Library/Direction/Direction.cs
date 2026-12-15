using System;
using UnityEngine;

public readonly struct Direction
{
    public readonly Vector2 Vector { get; }
    public readonly float Radians { get; }
    public readonly float Degrees { get; }

    public static Direction Up => new(Vector2.up);
    public static Direction Down => new(Vector2.down);
    public static Direction Left => new(Vector2.left);
    public static Direction Right => new(Vector2.right);
    public static Direction Zero => new(Vector2.zero);
    public static Direction Random => new(UnityEngine.Random.insideUnitCircle);

    public Direction(Vector2 vector)
    {
        Vector = vector.normalized;
        Radians = Mathf.Atan2(Vector.y, Vector.x);
        Degrees = Radians * Mathf.Rad2Deg;
    }

    public Direction(float angle, AngleCode angleCode = AngleCode.Degrees)
    {
        switch (angleCode)
        {
            case AngleCode.Degrees:
                Degrees = angle;
                Radians = angle * Mathf.Deg2Rad;
                Vector = new Vector2(Mathf.Cos(Radians), Mathf.Sin(Radians));
                break;
            case AngleCode.Radians:
                Radians = angle;
                Degrees = angle * Mathf.Rad2Deg;
                Vector = new Vector2(Mathf.Cos(Radians), Mathf.Sin(Radians));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(angleCode), angleCode, null);
        }
    }

    public Direction(DirectionCode directionCode)
    {
        Vector = directionCode switch
        {
            DirectionCode.Up => Vector2.up,
            DirectionCode.Down => Vector2.down,
            DirectionCode.Left => Vector2.left,
            DirectionCode.Right => Vector2.right,
            DirectionCode.None => Vector2.zero,
            _ => throw new ArgumentOutOfRangeException(nameof(directionCode), directionCode, null),
        };
        Radians = Mathf.Atan2(Vector.y, Vector.x);
        Degrees = Radians * Mathf.Rad2Deg;
    }

    public static implicit operator Vector2(Direction direction) => direction.Vector;

    public static Vector2 operator +(Direction a, Direction b) =>
        a.Vector + b.Vector;

    public static Vector2 operator -(Direction a, Direction b) =>
        a.Vector - b.Vector;

    public static Vector2 operator *(Direction direction, float scalar) =>
        direction.Vector * scalar;

    public static Vector2 operator *(float scalar, Direction direction) =>
        direction * scalar;

    public static Vector2 operator /(Direction direction, float scalar) =>
        direction.Vector / scalar;

    public static Direction operator -(Direction direction) =>
        new(-direction.Vector);
}