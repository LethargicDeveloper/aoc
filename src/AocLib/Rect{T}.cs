using System.Numerics;

namespace AocLib;

public readonly record struct Rect<T>
    where T : INumber<T>
{
    public Rect(Point<T> corner1, Point<T> corner2)
    {
        Left = MathEx.Min(corner1.X, corner2.X);
        Right = MathEx.Max(corner1.X, corner2.X);
        Top = MathEx.Min(corner1.Y, corner2.Y);
        Bottom = MathEx.Max(corner1.Y, corner2.Y);
    }
    
    public T Left { get; }
    public T Right { get; }
    public T Top { get; }
    public T Bottom { get; }

    public Point<T> TopLeft => (Left, Top);
    public Point<T> TopRight => (Right, Top);
    public Point<T> BottomLeft => (Left, Bottom);
    public Point<T> BottomRight => (Right, Bottom);

    public bool ContainsScreenPoint(Point<T> p)
        => p.X >= Left && p.X <= Right && p.Y >= Top && p.Y <= Bottom;

    public bool ContainsCartesianPoint(Point<T> p)
        => p.X >= Left && p.X <= Right && p.Y <= Top && p.Y >= Bottom;
    
    public T Area => (Right - Left + T.One) * (Bottom - Top + T.One);

    public static bool IsRectangle(Point<T> p1, Point<T> p2, Point<T> p3, Point<T> p4)
    {
        return IsDiagonalPair(p1, p2, p3, p4) || 
               IsDiagonalPair(p1, p3, p2, p4) || 
               IsDiagonalPair(p1, p4, p2, p3);
    }

    public static bool IsSquare(Point<T> p1, Point<T> p2, Point<T> p3, Point<T> p4)
    {
        if (IsDiagonalPair(p1, p2, p3, p4))
            return p1.DistanceSquared(p3) == p1.DistanceSquared(p4);
        else if (IsDiagonalPair(p1, p3, p2, p4))
            return p1.DistanceSquared(p2) == p1.DistanceSquared(p4);
        else if (IsDiagonalPair(p1, p4, p2, p3))
            return p1.DistanceSquared(p2) == p1.DistanceSquared(p3);
        
        return false;
    }
    
    private static bool SameMidpoint(Point<T> a, Point<T> b, Point<T> c, Point<T> d) =>
        a.X + b.X == c.X + d.X &&
        a.Y + b.Y == c.Y + d.Y;

    private static bool IsDiagonalPair(Point<T> a, Point<T> b, Point<T> c, Point<T> d)
    {
        var d1 = a.DistanceSquared(b);
        var d2 = c.DistanceSquared(d);
            
        return d1 > T.Zero && d1 == d2 && SameMidpoint(a, b, c, d);
    }
    
    public override string ToString() => $"[({Left}, {Top}) -> ({Right}, {Bottom})]";
}