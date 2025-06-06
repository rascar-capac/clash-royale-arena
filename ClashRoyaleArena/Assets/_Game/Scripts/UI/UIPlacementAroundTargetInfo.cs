using System;
using UnityEngine;

[Serializable]
public struct UIPlacementAroundTargetInfo
{
    [SerializeField] private RectTransform _targetOverride;
    [SerializeField] private EPlacement _placementType;
    [SerializeField] private float _padding;
    [Tooltip("Ignored if placement type is set to center.")]
    [SerializeField] private Vector2 _offset;

    public readonly RectTransform TargetOverride => _targetOverride;
    public readonly EPlacement PlacementType => _placementType;
    public readonly float Padding => _padding;
    public readonly Vector2 Offset => _offset;

    public UIPlacementAroundTargetInfo(RectTransform targetOverride, EPlacement placementType, float padding, Vector2 offset)
    {
        _targetOverride = targetOverride;
        _placementType = placementType;
        _padding = padding;
        _offset = offset;
    }

    public readonly UIPlacementAroundTargetInfo GetPlacementFromVector(Vector3Int placementVector)
    {
        return new UIPlacementAroundTargetInfo(_targetOverride, GetPlacementTypeFromVector(placementVector), _padding, _offset);
    }

    public readonly Vector3Int GetPlacementVector()
    {
        return GetVectorFromPlacementType(PlacementType);
    }

    //:NOTE: x and y form the pivot position
    //if z == 0, the placement is on the side. If z = 1, it's above or below.
    public static Vector3Int GetVectorFromPlacementType(EPlacement placementType)
    {
        return placementType switch
        {
            EPlacement.Center => new Vector3Int(0, 0, 0),
            EPlacement.TopLeftSide => new Vector3Int(1, 1, 0),
            EPlacement.TopLeftAbove => new Vector3Int(-1, -1, 1),
            EPlacement.TopCenter => new Vector3Int(0, -1, 1),
            EPlacement.TopRightSide => new Vector3Int(-1, 1, 0),
            EPlacement.TopRightAbove => new Vector3Int(1, -1, 1),
            EPlacement.RightCenter => new Vector3Int(-1, 0, 0),
            EPlacement.BottomRightSide => new Vector3Int(-1, -1, 0),
            EPlacement.BottomRightBelow => new Vector3Int(1, 1, 1),
            EPlacement.BottomCenter => new Vector3Int(0, 1, 1),
            EPlacement.BottomLeftSide => new Vector3Int(1, -1, 0),
            EPlacement.BottomLeftBelow => new Vector3Int(-1, 1, 1),
            EPlacement.LeftCenter => new Vector3Int(1, 0, 0),
            _ => throw new NotImplementedException()
        };
    }

    private static EPlacement GetPlacementTypeFromVector(Vector3Int vector)
    {
        return vector switch
        {
            { x: 0, y: 0, z: 0 } => EPlacement.Center,
            { x: 1, y: 1, z: 0 } => EPlacement.TopLeftSide,
            { x: -1, y: -1, z: 1 } => EPlacement.TopLeftAbove,
            { x: 0, y: -1, z: 1 } => EPlacement.TopCenter,
            { x: -1, y: 1, z: 0 } => EPlacement.TopRightSide,
            { x: 1, y: -1, z: 1 } => EPlacement.TopRightAbove,
            { x: -1, y: 0, z: 0 } => EPlacement.RightCenter,
            { x: -1, y: -1, z: 0 } => EPlacement.BottomRightSide,
            { x: 1, y: 1, z: 1 } => EPlacement.BottomRightBelow,
            { x: 0, y: 1, z: 1 } => EPlacement.BottomCenter,
            { x: 1, y: -1, z: 0 } => EPlacement.BottomLeftSide,
            { x: -1, y: 1, z: 1 } => EPlacement.BottomLeftBelow,
            { x: 1, y: 0, z: 0 } => EPlacement.LeftCenter,
            _ => throw new NotImplementedException()
        };
    }
}

public enum EPlacement
{
    Center = 0,
    TopLeftSide = 1,
    TopLeftAbove = 2,
    TopCenter = 3,
    TopRightSide = 4,
    TopRightAbove = 5,
    RightCenter = 6,
    BottomRightSide = 7,
    BottomRightBelow = 8,
    BottomCenter = 9,
    BottomLeftSide = 10,
    BottomLeftBelow = 11,
    LeftCenter = 12,
}
