using System.Collections.Generic;
using UnityEngine;

// [CreateAssetMenu(menuName = "ScriptableObjects/ChessPieceSO")]
public abstract class ChessPiece: MonoBehaviour, IChessPiece
{
    public abstract HashSet<Vector2Int> PieceMovement { get; }
    public abstract bool IsMovementFinite { get; }
    private bool _bHasMoved = false;
    public bool HasMoved
    {
        get => _bHasMoved;
        set => _bHasMoved = value;
    }


    public void TakePiece()
    {
        var gm = BoardManager.Instance;
        if (gm == null) return;

        var fx = gm.particleOnPieceTake;
        if (fx == null) return;

        fx.transform.position = transform.position;
        fx.Play();

        Destroy(gameObject);
    }
}
