using System.Collections.Generic;
using UnityEngine;

public class QueenPiece : ChessPiece
{
    public override HashSet<Vector2Int> PieceMovement => new()
    {
        new( -1, -1), // NW
        new( -1,  0), // N
        new( -1,  1), // NE
        new(  0,  1), // E
        new(  1,  1), // SE
        new(  1,  0), // S
        new(  1, -1), // SW
        new(  0, -1), // W
    };
    public override bool IsMovementFinite => false;
}
