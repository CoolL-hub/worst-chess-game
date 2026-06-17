using BCE = BoardCellEnum;
static public class BoardInitialStateMasks
{

    static public BCE[,] defaultBoardMask = {
        { BCE.Rook, BCE.Knight, BCE.Bishop, BCE.Queen, BCE.King, BCE.Bishop, BCE.Knight, BCE.Rook },
        { BCE.Pawn, BCE.Pawn, BCE.Pawn, BCE.Pawn, BCE.Pawn, BCE.Pawn, BCE.Pawn, BCE.Pawn },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Pawn, BCE.Pawn, BCE.Pawn, BCE.Pawn, BCE.Pawn, BCE.Pawn, BCE.Pawn, BCE.Pawn },
        { BCE.Rook, BCE.Knight, BCE.Bishop, BCE.Queen, BCE.King, BCE.Bishop, BCE.Knight, BCE.Rook }
    };

    static public BCE[,] pawnTestBoardMask = {
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.King,  BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Pawn,  BCE.Pawn,  BCE.Pawn,  BCE.Pawn,  BCE.Pawn,  BCE.Pawn,  BCE.Pawn,  BCE.Pawn },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Pawn,  BCE.Pawn,  BCE.Pawn,  BCE.Pawn,  BCE.Pawn,  BCE.Pawn,  BCE.Pawn,  BCE.Pawn },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.King,  BCE.Empty, BCE.Empty, BCE.Empty },
    };

    static public BCE[,] kingTestBoardMask = {
        { BCE.Rook, BCE.Empty, BCE.Empty, BCE.Empty, BCE.King, BCE.Empty, BCE.Empty, BCE.Rook },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty, BCE.Empty },
        { BCE.Empty, BCE.Knight, BCE.Bishop, BCE.Queen, BCE.King, BCE.Bishop, BCE.Knight, BCE.Empty },
    };
    static public BCE[,] kingTest1_BoardMask =
    {
    };
}