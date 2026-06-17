using System;
using UnityEngine;

public class MMove
{
    private BoardCellEnum _chessPiece;
    private Vector2Int _from;
    private Vector2Int _to;

    public BoardCellEnum ChessPiece { get => _chessPiece; set => _chessPiece = value; }
    public Vector2Int From { get => _from; set => _from = value; }
    public Vector2Int To { get => _to; set => _to = value; }

    public MMove(){}
    public MMove(BoardCellEnum chessPiece, Vector2Int from, Vector2Int to)
    {
        Set(chessPiece, from, to);
    }

    public void Set(BoardCellEnum chessPiece, Vector2Int from, Vector2Int to)
    {
        _chessPiece = chessPiece;
        _from = from;
        _to = to;
    }

    public int GetXAbsDiff()
    {
        if (_from == null && _to == null)
        {
            return 0;
        }

        return Math.Abs(_from.x - _to.x);
    }

    public int GetYAbsDiff()
    {
        if (_from == null && _to == null)
        {
            return 0;
        }

        return Math.Abs(_from.y - _to.y);
    }
}
