using System;
using UnityEngine;

public class Holder : PausableBehaviour
{
    public Direction Direction { get; set; } = Direction.Zero;
    public bool ReleaseOnHold { get; set; } = true;

    public Holdable HeldItem { get; private set; }
    public bool IsHolding => HeldItem != null;
        

    public event Action<Holder, Holdable> OnHold;
    public event Action<Holder, Holdable> OnRelease;

    protected override void UnpausedUpdate()
    {
        if (!IsHolding)
            return;

        transform.rotation = Quaternion.Euler(0, 0, Direction.Degrees);
        HeldItem.SetHoldDirection(Direction);
    }

    public bool TryHold(Holdable item)
    {
        if (item == null)
            return false;

        if (!item.CanBeHeldByHolder)
            return false;

        if (HeldItem == item)
            return false;

        if (IsHolding && !ReleaseOnHold)
            return false;

        if (HeldItem != null)
            if (!TryRelease())
                return false;

        if (!item.TryHold(this))
            return false;

        HeldItem = item;
        OnHold?.Invoke(this, HeldItem);
        return true;
    }

    public bool TryRelease()
    {
        if (!IsHolding)
            return false;

        var item = HeldItem;

        if (!HeldItem.TryRelease())
            return false;

        HeldItem = null;
        OnRelease?.Invoke(this, item);
        return true;
    }
}