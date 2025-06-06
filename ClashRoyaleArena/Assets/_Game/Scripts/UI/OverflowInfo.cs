using UnityEngine;

public readonly struct OverflowInfo
{
    public float Left { get; }
    public float Right { get; }
    public float Bottom { get; }
    public float Top { get; }

    public OverflowInfo(float left, float right, float bottom, float top)
    {
        Left = left;
        Right = right;
        Bottom = bottom;
        Top = top;
    }

    public bool HasOverflow()
    {
        return Left > 0 || Right > 0 || Bottom > 0 || Top > 0;
    }

    public static OverflowInfo ComputeScreenOverflow(RectTransform transform, RectTransform context)
    {
        Vector3 worldTransformMin = transform.TransformPoint(transform.rect.min);
        Vector3 worldTransformMax = transform.TransformPoint(transform.rect.max);

        Vector3 transformInContextSpaceMin = context.InverseTransformPoint(worldTransformMin);
        Vector3 transformInContextSpaceMax = context.InverseTransformPoint(worldTransformMax);

        float leftOverflow = context.rect.xMin - transformInContextSpaceMin.x;
        float rightOverflow = transformInContextSpaceMax.x - context.rect.xMax;
        float bottomOverflow = context.rect.yMin - transformInContextSpaceMin.y;
        float topOverflow = transformInContextSpaceMax.y - context.rect.yMax;

        return new OverflowInfo(leftOverflow, rightOverflow, bottomOverflow, topOverflow);
    }
}
