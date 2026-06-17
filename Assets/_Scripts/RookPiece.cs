using System.Collections.Generic;
using UnityEngine;

public class RookPiece : ChessPiece
{
    public override HashSet<Vector2Int> PieceMovement => new()
    {
        new(-1,  0), // N
        new( 0,  1), // E
        new( 1,  0), // S
        new( 0, -1), // W
    };
    public override bool IsMovementFinite => false;
}
