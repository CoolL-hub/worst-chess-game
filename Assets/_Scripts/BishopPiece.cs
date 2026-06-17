using System.Collections.Generic;
using UnityEngine;

public class BishopPiece : ChessPiece
{
    public override HashSet<Vector2Int> PieceMovement => new()
    {
        new(-1, -1), // NW
        new(-1,  1), // NE
        new( 1,  1), // SE
        new( 1, -1), // SW
    };
    public override bool IsMovementFinite => false;
}
