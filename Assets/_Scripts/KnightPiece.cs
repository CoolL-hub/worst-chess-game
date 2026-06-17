using System.Collections.Generic;
using UnityEngine;

public class KnightPiece : ChessPiece
{
    public override HashSet<Vector2Int> PieceMovement => new()
    {
        new(-2, -1),
        new(-2,  1),
        new(-1, -2),
        new(-1,  2),
        new( 2,  1),
        new( 2, -1),
        new( 1,  2),
        new( 1, -2),
    };
    public override bool IsMovementFinite => true;
}
