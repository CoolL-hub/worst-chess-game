using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.InputSystem;


[Flags]
public enum BoardCellEnum
{
    Empty = 0,
    Pawn = 1,
    Bishop = 1 << 1,
    Knight = 1 << 2,
    Rook = 1 << 3,
    Queen = 1 << 4,
    King = 1 << 5,

    White = 1 << 6,
    Black = 1 << 7
}

public class BoardManager : Singleton<BoardManager>
{
    const BoardCellEnum PieceMask =
        BoardCellEnum.Pawn |
        BoardCellEnum.Rook |
        BoardCellEnum.Bishop |
        BoardCellEnum.Knight |
        BoardCellEnum.Queen |
        BoardCellEnum.King;
    const BoardCellEnum PlayerOrderMask =
        BoardCellEnum.White |
        BoardCellEnum.Black;

    private float screenHeight;
    private float tileSize;
    private const int BOARD_SIZE = 8;
    // private BoardCell[,] boardState = new BoardCell[8, 8];
    [SerializeField] private BoardCellEnum[,] boardMask;
    private BoardCellEnum[,] boardAttackMask;
    private GameObject[,] boardState;
    private BoardCellEnum currentPlayer = BoardCellEnum.White;
    private MMove _lastMove = new();

    private HashSet<Vector2Int> possibleMoves = new();

    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private GameObject pawn;
    [SerializeField] private GameObject rook;
    [SerializeField] private GameObject bishop;
    [SerializeField] private GameObject knight;
    [SerializeField] private GameObject queen;
    [SerializeField] private GameObject king;

    [SerializeField] private InputActionReference tileClick;
    [SerializeField] private LayerMask boardLayerMask;
    [SerializeField] private PromotionPanel promotionPanel;

    public ParticleSystem particleOnPieceTake;

    public event Action OnGameEnd = delegate { };


    private Tile selectedTile = null;


    protected override void Awake()
    {
        base.Awake();

        tileClick.action.performed += OnTileClick;

        Assert.IsTrue(boardLayerMask.value > 0);
    }

    void OnEnable()
    {
        EnableEvents();
    }

    void Start()
    {
        Debug.Log("Reload");
        boardMask = (BoardCellEnum[,])BoardInitialStateMasks.pawnTestBoardMask.Clone();

        screenHeight = Camera.main.orthographicSize * 2;
        tileSize = screenHeight / BOARD_SIZE;

        boardState = new GameObject[BOARD_SIZE, BOARD_SIZE];
        GenerateBoard();

        boardAttackMask = new BoardCellEnum[BOARD_SIZE, BOARD_SIZE];
        UpdateAttackBoardMask();
    }

    void Update()
    {

    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (tileClick != null)
        {
            tileClick.action.performed -= OnTileClick;
        }
    }

    private void EndGame()
    {
        DisableEvents();
        Debug.Log("Invoke");
        OnGameEnd?.Invoke();
    }

    public void EnableEvents()
    {
        tileClick.action.Enable();
    }
    public void DisableEvents()
    {
        tileClick.action.Disable();
    }

    private void ResetAttackBoardMask()
    {
        for (int x = 0; x < BOARD_SIZE; x++)
        {
            for (int y = 0; y < BOARD_SIZE; y++)
            {
                boardAttackMask[x,y] = BoardCellEnum.Empty;
            }
        }
    }

    private void UpdateAttackBoardMask()
    {
        ResetAttackBoardMask();

        for (int x = 0; x < BOARD_SIZE; x++)
        {
            for (int y = 0; y < BOARD_SIZE; y++)
            {
                if( boardMask[x,y] != BoardCellEnum.Empty && (boardMask[x,y] & PlayerOrderMask) != currentPlayer )
                {
                    ChessPiece chessPiece = boardState[x,y].GetComponent<Tile>().GetChessPiece().GetComponent<ChessPiece>();
                    HashSet<Vector2Int> pseudoMoves = GetPseudoMoves(boardMask, new(x, y), chessPiece);
                    HashSet<Vector2Int> pseudoAttackMoves = GetPseudoAttackMoves(boardMask, new(x, y), chessPiece);
                    HashSet<Vector2Int> allMoves = new();
                    allMoves.AddRange(pseudoMoves);
                    allMoves.AddRange(pseudoAttackMoves);

                    foreach( Vector2Int move in allMoves )
                    {
                        boardAttackMask[move.x, move.y] |= boardMask[x, y];
                    }
                }
            }
        }
    }

    private void GenerateBoard()
    {
        for (int x = 0; x < BOARD_SIZE; x++)
        {
            for (int y = 0; y < BOARD_SIZE; y++)
            {
                GameObject tileGO = Instantiate(tilePrefab, transform);

                // Draw tiles on screen
                tileGO.transform.localScale = Vector3.one * tileSize;
                Vector2 pos = GetScreenPosByCoord(x, y);
                tileGO.transform.position = pos;

                Tile tile = tileGO.GetComponent<Tile>();
                tile.indexes = new Vector2Int(x, y);

                var sr = tileGO.GetComponent<SpriteRenderer>();
                sr.color = (x + y) % 2 == 0 ? Color.darkGray : Color.beige;

                GameObject chessPiece = GetChessPieceGO(boardMask[x, y]);
                if (chessPiece)
                {
                    tile.SetChessPiece(Instantiate(chessPiece, tileGO.transform));
                }

                if (tile.GetChessPiece())
                {
                    tile.GetChessPiece().transform.localScale = Vector3.one * 0.9f;
                    tile.GetChessPiece().transform.position = new Vector3(pos.x, pos.y, -1.0f);

                    if (x <= 3)
                    {
                        if( (boardMask[x, y] & PlayerOrderMask) == BoardCellEnum.Empty )
                        {
                            boardMask[x, y] |= BoardCellEnum.White;
                        }
                    }
                    if (x >= 4)
                    {
                        if( (boardMask[x, y] & PlayerOrderMask) == BoardCellEnum.Empty )
                        {
                            boardMask[x, y] |= BoardCellEnum.Black;
                        }
                    }
                    if( (boardMask[x, y] & PlayerOrderMask) == BoardCellEnum.White )
                    {
                        var pieceSr = tile.GetChessPiece().GetComponent<SpriteRenderer>();
                        if (pieceSr)
                        {
                            pieceSr.color = Color.darkGray;
                        }
                    }
                }

                boardState[x, y] = tileGO;
            }
        }
    }

    async void OnTileClick(InputAction.CallbackContext clickAction)
    {
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mouseWorldPos, boardLayerMask);

        if (hit)
        {
            foreach (GameObject tileGO in boardState)
            {
                tileGO.GetComponent<Tile>().isTileSelected = false;
            }

            Tile tile = hit.transform.GetComponent<Tile>();

            // Piece move
            if (possibleMoves.Count() != 0 && possibleMoves.Contains(tile.indexes))
            {
                if (!IsTileEmpty(tile.indexes, boardMask))
                {
                    ChessPiece beatenPiece = tile.GetChessPiece().GetComponent<ChessPiece>();

                    beatenPiece.TakePiece();

                    tile.SetChessPiece(null);
                }
                
                // en passant clear option
                if( IsTileEmpty(tile.indexes, boardMask) && CanDoEnPassant(tile.indexes, currentPlayer) )
                {
                    Tile enPassantTile = boardState[_lastMove.To.x, _lastMove.To.y].GetComponent<Tile>();
                    enPassantTile.GetChessPiece().GetComponent<ChessPiece>().TakePiece();
                    enPassantTile.SetChessPiece(null);

                    boardMask[_lastMove.To.x, _lastMove.To.y] = BoardCellEnum.Empty;
                }

                MMove newMove = new(boardMask[selectedTile.indexes.x, selectedTile.indexes.y], selectedTile.indexes, tile.indexes);


                // king castling
                if( (newMove.ChessPiece & PieceMask) == BoardCellEnum.King && newMove.GetYAbsDiff() == 2 && newMove.To.y < 4 )
                {
                    MovePiece(new(boardMask[newMove.From.x, 0], new(newMove.From.x, 0), new(newMove.To.x, newMove.To.y+1)));
                }
                if( (newMove.ChessPiece & PieceMask) == BoardCellEnum.King && newMove.GetYAbsDiff() == 2 && newMove.To.y > 4 )
                {
                    MovePiece(new(boardMask[newMove.From.x, BOARD_SIZE-1], new(newMove.From.x, BOARD_SIZE-1), new(newMove.To.x, newMove.To.y-1)));
                }

                // Main piece movement logic
                MovePiece(newMove);


                // Pawn promotion after move
                if( (newMove.ChessPiece & PieceMask) == BoardCellEnum.Pawn && (newMove.To.x == 0 || newMove.To.x == BOARD_SIZE - 1) )
                {
                    BoardCellEnum piece = await promotionPanel.ShowAsync();

                    ChessPiece pieceToReplace = tile.GetChessPiece().GetComponent<ChessPiece>();
                    pieceToReplace.TakePiece();

                    tile.SetChessPiece(Instantiate(GetChessPieceGO(piece), tile.gameObject.transform));

                    boardMask[newMove.To.x, newMove.To.y] = newMove.ChessPiece & PlayerOrderMask | piece;

                    Vector2 newPos = GetScreenPosByCoord(newMove.To.x, newMove.To.y);
                    tile.GetChessPiece().transform.localScale = Vector3.one * 0.9f;
                    tile.GetChessPiece().transform.position = new Vector3(newPos.x, newPos.y, -1);

                    if( currentPlayer == BoardCellEnum.White )
                    {
                        var pieceSr = tile.GetChessPiece().GetComponent<SpriteRenderer>();
                        if (pieceSr)
                        {
                            pieceSr.color = Color.darkGray;
                        }
                    }
                }

                // update last move info
                _lastMove = newMove;

                // clear state
                selectedTile = null;
                possibleMoves.Clear();

                // update player turn
                currentPlayer ^= PlayerOrderMask;

                // update full attack board
                UpdateAttackBoardMask();

                if( IsCheckAndMate() )
                {
                    EndGame();
                    Debug.Log($"{currentPlayer ^ PlayerOrderMask} has won!");
                }

                return;
            }

            // Piece pick
            if (tile.indexes != null && !IsTileEmpty(tile.indexes, boardMask) && IsPieceOfPlayer(boardMask[tile.indexes.x, tile.indexes.y], currentPlayer))
            {
                selectedTile = tile;
                selectedTile.isTileSelected = true;

                possibleMoves.Clear();

                ChessPiece chessPiece = selectedTile.GetChessPiece().GetComponent<ChessPiece>();
                var moves = GetLegalMoves(selectedTile.indexes, chessPiece);
                var attackMoves = GetLegalAttackMoves(selectedTile.indexes, chessPiece);
                possibleMoves.AddRange(moves);
                possibleMoves.AddRange(attackMoves);

                // visuals
                DrawPieceMovement(moves.ToList());
                DrawPieceMovement(attackMoves.ToList());
            }
        }
    }

    private GameObject GetChessPieceGO(BoardCellEnum piece)
    {
        piece &= PieceMask;
        return piece switch
        {
            BoardCellEnum.Pawn => pawn,
            BoardCellEnum.Rook => rook,
            BoardCellEnum.Bishop => bishop,
            BoardCellEnum.Knight => knight,
            BoardCellEnum.King => king,
            BoardCellEnum.Queen => queen,
            _ => null,
        };
    }

// MOVEMENT
    private HashSet<Vector2Int> GetPseudoMoves(BoardCellEnum[,] boardMaskToCheck, Vector2Int selectedPos, ChessPiece chessPiece)
    {
        HashSet<Vector2Int> moves = new();

        foreach (Vector2Int movement in chessPiece.PieceMovement)
        {
            Vector2Int currMovement = movement;
            int dir = 1;
            if (IsPieceOfPlayer(boardMaskToCheck[selectedPos.x, selectedPos.y], BoardCellEnum.Black))
            {
                dir = -1;
            }
            currMovement *= dir;

            Vector2Int newPos = selectedPos - currMovement;

            if (chessPiece is PawnPiece)
            {
                if (!IsTileEmpty(newPos, boardMaskToCheck))
                {
                    break;
                }

                // check if Pawn already has moved once
                if (chessPiece.HasMoved && Math.Abs(movement.x) == 2)
                {
                    continue;
                }
            }

            if( chessPiece is KingPiece )
            {
                if(CanKingCastle(selectedPos) && CanCastleQueenSide(selectedPos))
                {
                    moves.Add(new Vector2Int(selectedPos.x, selectedPos.y-2));
                }
                if(CanKingCastle(selectedPos) && CanCastleKingSide(selectedPos))
                {
                    moves.Add(new Vector2Int(selectedPos.x, selectedPos.y+2));
                }
            }

            while (IsCoordOnBoard(newPos) && IsTileEmpty(newPos, boardMaskToCheck))
            {
                moves.Add(newPos);

                if (chessPiece.IsMovementFinite)
                {
                    break;
                }

                newPos -= currMovement;
            }
        }

        return moves;
    }
    private List<Vector2Int> GetLegalMoves(Vector2Int selectedPos, ChessPiece chessPiece)
    {
        List<Vector2Int> legalMoves = GetPseudoMoves(boardMask, selectedPos, chessPiece).Where((move) => 
            !LeavesKingInCheck(new MMove(boardMask[selectedPos.x, selectedPos.y], selectedPos, move))
        ).ToList();

        return legalMoves;
    }

// ATTACKS
    private HashSet<Vector2Int> GetPseudoAttackMoves(BoardCellEnum[,] boardMaskToCheck, Vector2Int selectedPos, ChessPiece chessPiece)
    {
        if( boardMaskToCheck[selectedPos.x, selectedPos.y] == BoardCellEnum.Empty )
        {
            return new HashSet<Vector2Int>();
        }

        HashSet<Vector2Int> attackMoves = new ();
        BoardCellEnum pieceOfPlayer = boardMaskToCheck[selectedPos.x, selectedPos.y] & PlayerOrderMask;

        foreach (Vector2Int movement in chessPiece.PieceMovement)
        {
            Vector2Int currMovement = movement;
            int dir = 1;
            if (IsPieceOfPlayer(boardMaskToCheck[selectedPos.x, selectedPos.y], BoardCellEnum.Black))
            {
                dir = -1;
            }
            currMovement *= dir;

            Vector2Int newPos = selectedPos - currMovement;
            BoardCellEnum oppositePlayer = pieceOfPlayer ^ PlayerOrderMask;

            if (chessPiece is PawnPiece)
            {
                if( Math.Abs(movement.x) == 2 )
                {
                    continue;
                }

                attackMoves.AddRange(PawnAttackSquares(movement, selectedPos, boardMaskToCheck, dir));

                return attackMoves;
            }

            while (IsCoordOnBoard(newPos) && (IsTileEmpty(newPos, boardMaskToCheck) || CanPieceBeTaken(newPos, pieceOfPlayer, boardMaskToCheck)))
            {
                if (IsPieceOfPlayer(boardMaskToCheck[newPos.x, newPos.y], oppositePlayer))
                {
                    attackMoves.Add(newPos);
                    break;
                }
                if (chessPiece.IsMovementFinite)
                {
                    break;
                }

                newPos -= currMovement;
            }
        }

        return attackMoves;
    }
    private List<Vector2Int> GetLegalAttackMoves(Vector2Int selectedPos, ChessPiece chessPiece)
    {
        List<Vector2Int> legalAttackMoves = GetPseudoAttackMoves(boardMask, selectedPos, chessPiece).Where((move) => 
            (boardMask[move.x, move.y] & PieceMask) != BoardCellEnum.King
                && !LeavesKingInCheck(new MMove(boardMask[selectedPos.x, selectedPos.y], selectedPos, move))
        ).ToList();

        return legalAttackMoves;
    }
    private HashSet<Vector2Int> GenerateFuturePseudoAttack(BoardCellEnum[,] futureBoardMask)
    {
        HashSet<Vector2Int> futureAttacks = new();

        for(int x = 0; x < BOARD_SIZE; x++)
        {
            for(int y = 0; y < BOARD_SIZE; y++)
            {
                if( futureBoardMask[x, y] != BoardCellEnum.Empty && ( futureBoardMask[x, y] & PlayerOrderMask) != currentPlayer )
                {
                    ChessPiece pieceType = boardState[x, y].GetComponent<Tile>().GetChessPiece().GetComponent<ChessPiece>();
                    foreach( Vector2Int attackMove in GetPseudoAttackMoves(futureBoardMask, new Vector2Int(x, y), pieceType) )
                    {
                        futureAttacks.Add(attackMove);
                    }
                }
            }
        }

        return futureAttacks;
    }

    private bool IsTileEmpty(Vector2Int coord, BoardCellEnum[,] boardMaskToCheck)
    {
        return IsCoordOnBoard(coord) && boardMaskToCheck[coord.x, coord.y] == BoardCellEnum.Empty;
    }

    private bool IsCoordOnBoard(Vector2Int coord)
    {
        return coord.x >= 0 && coord.x < BOARD_SIZE && coord.y >= 0 && coord.y < BOARD_SIZE;
    }

    private bool IsPieceOfPlayer(BoardCellEnum boardCell, BoardCellEnum player)
    {
        return (boardCell & PlayerOrderMask) == player;
    }

    private Vector2 GetScreenPosByCoord(int x, int y)
    {
        float boardWorldSize = BOARD_SIZE * tileSize;
        Vector2 origin = new(-boardWorldSize / 2f + tileSize / 2f, -boardWorldSize / 2f + tileSize / 2f);

        return new(origin.y + y * tileSize, origin.x + x * tileSize);
    }

    private void DrawPieceMovement(List<Vector2Int> moves)
    {
        foreach( Vector2Int move in moves )
        {
            Tile tile = boardState[move.x, move.y].GetComponent<Tile>();
            tile.isTileSelected = true;
        }
    }

    private bool CanPieceBeTaken(Vector2Int boardPos, BoardCellEnum ofPlayer, BoardCellEnum[,] boardMaskToCheck)
    {
        BoardCellEnum oppositePlayer = ofPlayer ^ PlayerOrderMask;

        return IsPieceOfPlayer(boardMaskToCheck[boardPos.x, boardPos.y], oppositePlayer);
    }

    private bool IsPosUnderAttack(Vector2Int pos)
    {
        if( (boardAttackMask[pos.x, pos.y] & PlayerOrderMask) == ( currentPlayer ^ PlayerOrderMask ) )
        {
            return true;
        }

        return false;
    }

    private bool IsCheckAndMate()
    {
        for(int x = 0; x < BOARD_SIZE; x++)
        {
            for(int y = 0; y < BOARD_SIZE; y++)
            {
                if( boardMask[x, y] != BoardCellEnum.Empty && ( boardMask[x, y] & PlayerOrderMask) == currentPlayer )
                {
                    ChessPiece pieceType = boardState[x, y].GetComponent<Tile>().GetChessPiece().GetComponent<ChessPiece>();
                    if( GetLegalMoves(new(x, y), pieceType).Count != 0 )
                    {
                        return false;
                    }
                    if( GetLegalAttackMoves(new(x, y), pieceType).Count != 0 )
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

// KING SPECIALS
    private bool CanKingCastle(Vector2Int pos)
    {
        if( (boardMask[pos.x, pos.y] & PieceMask) != BoardCellEnum.King )
        {
            return false;
        }

        ChessPiece king = boardState[pos.x, pos.y].GetComponent<Tile>().GetChessPiece().GetComponent<ChessPiece>();
        if( king.HasMoved == true )
        {
            return false;
        }

        return true;
    }
    private bool CanCastleQueenSide(Vector2Int pos)
    {
        if( (boardMask[pos.x, 0] & PieceMask) != BoardCellEnum.Rook )
        {
            return false;
        }

        ChessPiece queenSideRook = boardState[pos.x, 0].GetComponent<Tile>().GetChessPiece().GetComponent<ChessPiece>();

        if( queenSideRook.HasMoved == true )
        {
            return false;
        }

        for( int col = pos.y - 1; col > 0; col-- )
        {
            if( boardMask[pos.x, col] != BoardCellEnum.Empty )
            {
                return false;
            }
        }

        if( IsPosUnderAttack(new Vector2Int(pos.x, 0))
            || IsPosUnderAttack(new Vector2Int(pos.x, pos.y))
            || IsPosUnderAttack(new Vector2Int(pos.x, pos.y-1)) 
            || IsPosUnderAttack(new Vector2Int(pos.x, pos.y-2)) )
        {
            return false;
        }
        
        return true;
    }
    private bool CanCastleKingSide(Vector2Int pos)
    {
        if( (boardMask[pos.x, BOARD_SIZE-1] & PieceMask) != BoardCellEnum.Rook )
        {
            return false;
        }

        ChessPiece kingSideRook = boardState[pos.x, BOARD_SIZE-1].GetComponent<Tile>().GetChessPiece().GetComponent<ChessPiece>();

        if( kingSideRook.HasMoved == true )
        {
            return false;
        }

        for( int col = pos.y + 1; col < BOARD_SIZE - 1; col++ )
        {
            if( boardMask[pos.x, col] != BoardCellEnum.Empty )
            {
                return false;
            }
        }

        if( IsPosUnderAttack(new Vector2Int(pos.x, BOARD_SIZE-1))
            || IsPosUnderAttack(new Vector2Int(pos.x, pos.y))
            || IsPosUnderAttack(new Vector2Int(pos.x, pos.y+1)) 
            || IsPosUnderAttack(new Vector2Int(pos.x, pos.y+2)) )
        {
            return false;
        }
        
        return true;
    }
    private bool LeavesKingInCheck(MMove futureMove)
    {
        BoardCellEnum[,] futureBoardAttackMask = new BoardCellEnum[BOARD_SIZE, BOARD_SIZE];
        Array.Copy(boardMask, futureBoardAttackMask, boardMask.Length);

        futureBoardAttackMask[futureMove.To.x, futureMove.To.y] = futureMove.ChessPiece;
        futureBoardAttackMask[futureMove.From.x, futureMove.From.y] = BoardCellEnum.Empty;

        for(int x = 0; x < BOARD_SIZE; x++)
        {
            for(int y = 0; y < BOARD_SIZE; y++)
            {
                if( (futureBoardAttackMask[x, y] & PieceMask) == BoardCellEnum.King && (futureBoardAttackMask[x, y] & PlayerOrderMask) == (futureMove.ChessPiece & PlayerOrderMask) )
                {
                    if( GenerateFuturePseudoAttack(futureBoardAttackMask).Contains(new(x, y)) )
                    {
                        return true;
                    }

                    return false;
                }
            }
        }

        return false;
    }

    private void MovePiece(MMove move)
    {
        boardMask[move.To.x, move.To.y] = move.ChessPiece;
        boardMask[move.From.x, move.From.y] = BoardCellEnum.Empty;

        Vector2 newPos = GetScreenPosByCoord(move.To.x, move.To.y);
        Tile oldParentTile = boardState[move.From.x, move.From.y].GetComponent<Tile>();
        Tile newParentTile = boardState[move.To.x, move.To.y].GetComponent<Tile>();
        GameObject piece = oldParentTile.GetChessPiece();
        piece.GetComponent<ChessPiece>().HasMoved = true;
        piece.transform.position = new Vector3(newPos.x, newPos.y, -1);

        // change tile parent
        piece.transform.SetParent(null);
        piece.transform.SetParent(newParentTile.transform);

        oldParentTile.SetChessPiece(null);
        newParentTile.SetChessPiece(piece);
    }
// PAWN SPECIALS
    private List<Vector2Int> PawnAttackSquares(Vector2Int movement, Vector2Int selectedPos, BoardCellEnum[,] boardMaskToCheck, int dir = 1)
    {
        List<Vector2Int> attackMoves = new();

        if (Math.Abs(movement.x) == 1)
        {
            Vector2Int newLeftTile = new(selectedPos.x + (1 * dir), selectedPos.y - 1);
            Vector2Int newRightTile = new(selectedPos.x + (1 * dir), selectedPos.y + 1);
            BoardCellEnum pieceOfPlayer = boardMask[selectedPos.x, selectedPos.y] & PlayerOrderMask;
            if (IsCoordOnBoard(newLeftTile) && (CanDoEnPassant(newLeftTile, pieceOfPlayer) || !IsTileEmpty(newLeftTile, boardMaskToCheck) && CanPieceBeTaken(newLeftTile, pieceOfPlayer, boardMaskToCheck)))
            {
                attackMoves.Add(newLeftTile);
            }
            if (IsCoordOnBoard(newRightTile) && (CanDoEnPassant(newRightTile, pieceOfPlayer) || !IsTileEmpty(newRightTile, boardMaskToCheck) && CanPieceBeTaken(newRightTile, pieceOfPlayer, boardMaskToCheck)))
            {
                attackMoves.Add(newRightTile);
            }
        }

        return attackMoves;
    }
    private bool CanDoEnPassant(Vector2Int newPos, BoardCellEnum ofPlayer)
    {
        Vector2Int mid = Vector2Int.RoundToInt((_lastMove.From + _lastMove.To) / 2);

        return ((_lastMove.ChessPiece & PlayerOrderMask) ^ PlayerOrderMask) == ofPlayer
            && (_lastMove.ChessPiece & PieceMask) == BoardCellEnum.Pawn
            &&  _lastMove.GetXAbsDiff() == 2
            && newPos == mid;
    }
}
