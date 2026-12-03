using UnityEngine;

public static class Utils
{
    public static Vector2 GetCollisionNormal(Collider2D collision, Transform obj)
    {
        Bounds bounds = collision.bounds;
        Vector2 position = obj.position;

        float leftDistance = Mathf.Abs(position.x - bounds.min.x);
        float rightDistance = Mathf.Abs(position.x - bounds.max.x);
        float bottomDistance = Mathf.Abs(position.y - bounds.min.y);
        float topDistance = Mathf.Abs(position.y - bounds.max.y);

        float min = Mathf.Min(
            leftDistance,
            rightDistance,
            bottomDistance,
            topDistance
        );

        if (min == leftDistance)
            return Vector2.left;

        if (min == rightDistance)
            return Vector2.right;

        if (min == bottomDistance)
            return Vector2.down;

        return Vector2.up;
    }
}