using System;
using Rascar.Toolbox.Extensions;
using UnityEngine;

public static class RectTransformExtensions
{
    public static void SetPlacementAroundTarget(this RectTransform rectTransform, UIPlacementAroundTargetInfo placementInfo, RectTransform target, RectTransform context, EOverflowCorrectionStrategy overflowCorrectionStrategy)
    {
        rectTransform.position = target.position;
        rectTransform.localPosition += GetTranslationToPlacement(rectTransform, placementInfo, target, context).ToVector3();
        rectTransform.localPosition += GetOverflowCorrection(rectTransform, placementInfo, target, context, overflowCorrectionStrategy).ToVector3();
    }

    private static Vector2 GetTranslationToPlacement(RectTransform rectTransform, UIPlacementAroundTargetInfo placementInfo, RectTransform target, RectTransform context)
    {
        float placementXOffset = placementInfo.PlacementType switch
        {
            EPlacement.Center or EPlacement.TopCenter or EPlacement.BottomCenter => target.rect.center.x,
            EPlacement.LeftCenter or EPlacement.TopLeftSide or EPlacement.TopLeftAbove or EPlacement.BottomLeftSide or EPlacement.BottomLeftBelow => target.rect.xMin,
            EPlacement.RightCenter or EPlacement.TopRightSide or EPlacement.TopRightAbove or EPlacement.BottomRightSide or EPlacement.BottomRightBelow => target.rect.xMax,
            _ => throw new NotImplementedException()
        };

        float placementYOffset = placementInfo.PlacementType switch
        {
            EPlacement.Center or EPlacement.LeftCenter or EPlacement.RightCenter => target.rect.center.y,
            EPlacement.TopCenter or EPlacement.TopLeftSide or EPlacement.TopLeftAbove or EPlacement.TopRightSide or EPlacement.TopRightAbove => target.rect.yMax,
            EPlacement.BottomCenter or EPlacement.BottomLeftSide or EPlacement.BottomLeftBelow or EPlacement.BottomRightSide or EPlacement.BottomRightBelow => target.rect.yMin,
            _ => throw new NotImplementedException()
        };

        Vector2 padding = placementInfo.PlacementType switch
        {
            EPlacement.Center => Vector2.zero,
            EPlacement.TopCenter or EPlacement.TopLeftAbove or EPlacement.TopRightAbove => new(0f, placementInfo.Padding),
            EPlacement.BottomCenter or EPlacement.BottomLeftBelow or EPlacement.BottomRightBelow => new(0f, -placementInfo.Padding),
            EPlacement.LeftCenter or EPlacement.TopLeftSide or EPlacement.BottomLeftSide => new(-placementInfo.Padding, 0f),
            EPlacement.RightCenter or EPlacement.TopRightSide or EPlacement.BottomRightSide => new(placementInfo.Padding, 0f),
            _ => throw new NotImplementedException()
        };

        Vector2 pivotPosition = ((Vector3)placementInfo.GetPlacementVector()).ToVector2();

        Vector2 pivotToCenterOffset = -pivotPosition * rectTransform.rect.size / 2;

        Vector2 offset = (context.InverseTransformPoint(target.position) - context.InverseTransformPoint(rectTransform.position)).ToVector2() + new Vector2(placementXOffset, placementYOffset) + padding + placementInfo.Offset + pivotToCenterOffset;

        return offset;
    }

    private static Vector2 GetOverflowCorrection(RectTransform transform, UIPlacementAroundTargetInfo placementInfo, RectTransform target, RectTransform context, EOverflowCorrectionStrategy overflowCorrectStrategy)
    {
        switch (overflowCorrectStrategy)
        {
            case EOverflowCorrectionStrategy.None:

                return Vector2.zero;

            case EOverflowCorrectionStrategy.Simple:

                OverflowInfo overflow = transform.ComputeScreenOverflow(context);

                return GetManualOverflowCorrection(overflow);

            case EOverflowCorrectionStrategy.Mirroring:

                overflow = ComputeScreenOverflow(transform, context);

                if (target.HasOverflow(context))
                {
                    Debug.LogWarning("Target is overflowing, correction strategy falling back to Simple.", target);

                    return GetManualOverflowCorrection(overflow);
                }

                if (TryAvoidOverflowWithMirroring(placementInfo, overflow, out UIPlacementAroundTargetInfo mirrored_placement_info))
                {
                    return GetTranslationToPlacement(transform, mirrored_placement_info, target, context);
                }

                return Vector2.zero;

            default:

                throw new NotImplementedException();
        }
    }

    public static OverflowInfo ComputeScreenOverflow(this RectTransform transform, RectTransform context)
    {
        return OverflowInfo.ComputeScreenOverflow(transform, context);
    }

    public static bool HasOverflow(this RectTransform transform, RectTransform context)
    {
        return OverflowInfo.ComputeScreenOverflow(transform, context).HasOverflow();
    }

    private static Vector2 GetManualOverflowCorrection(OverflowInfo overflow)
    {
        Vector2 correction = Vector2.zero;

        if (overflow.Left > 0)
        {
            correction += new Vector2(overflow.Left, 0f);
        }
        else if (overflow.Right > 0)
        {
            correction -= new Vector2(overflow.Right, 0f);
        }

        if (overflow.Top > 0)
        {
            correction -= new Vector2(0f, overflow.Top);
        }
        else if (overflow.Bottom > 0)
        {
            correction += new Vector2(0f, overflow.Bottom);
        }

        return correction;
    }

    private static bool TryAvoidOverflowWithMirroring(UIPlacementAroundTargetInfo placementInfo, OverflowInfo overflow, out UIPlacementAroundTargetInfo mirroredPlacementInfo)
    {
        if (!overflow.HasOverflow())
        {
            mirroredPlacementInfo = placementInfo;

            return false;
        }

        Vector2Int overflowVector = new
        (
            overflow.Left > 0 ? -1 : overflow.Right > 0 ? 1 : 0,
            overflow.Bottom > 0 ? -1 : overflow.Top > 0 ? 1 : 0
        );
        Vector3Int placementVector = placementInfo.GetPlacementVector();

        int mirroredX = GetMirroredCoord(placementVector.x, overflowVector.x);
        int mirroredY = GetMirroredCoord(placementVector.y, overflowVector.y);
        int mirroredZ = placementVector.z;

        //:HACK: change the z when center placement has vertical overflow
        if (placementInfo.PlacementType == EPlacement.Center && mirroredY != 0)
        {
            mirroredZ = 1;
        }

        Vector3Int mirroredPlacementVector = new(mirroredX, mirroredY, mirroredZ);
        mirroredPlacementInfo = placementInfo.GetPlacementFromVector(mirroredPlacementVector);

        return true;
    }

    private static int GetMirroredCoord(int placementCoord, int overflowCoord)
    {
        int mirroredCoord;

        if (placementCoord == 0 || overflowCoord == 0)
        {
            mirroredCoord = placementCoord + overflowCoord;
        }
        else
        {
            mirroredCoord = -placementCoord;
        }

        return mirroredCoord;
    }
}