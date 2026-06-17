using System.Collections.Generic;
using UnityEngine;

public class PawnPiece : ChessPiece
{
    public override HashSet<Vector2Int> PieceMovement => new()
    {
        new(-1, 0),
        new(-2, 0),
    };
    public override bool IsMovementFinite => true;
}
