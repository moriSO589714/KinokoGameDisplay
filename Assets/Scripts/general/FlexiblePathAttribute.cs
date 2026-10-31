using System;

/// <summary>
/// FlexiblePath、AllDirsでフィールド変数の種類を決定するための自作属性
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public class FlexiblePathAttribute : Attribute
{
    public FlexiblePathCategory Category { get; }
    public FlexiblePathAttribute(FlexiblePathCategory category)
    {
        Category = category;
    }
}

public enum FlexiblePathCategory 
{
    Unknown,
    Path,
}