using System.Collections.Generic;
using UnityEngine;

public interface IChessPiece
{
    HashSet<Vector2Int> PieceMovement { get; }
    bool IsMovementFinite { get; }
    bool HasMoved { get; set; }
}
