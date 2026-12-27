using ScioChess.Chess;
using System.Linq;using System;

namespace ScioChess;

public class ScioChess
{
	public static void Main(string[] args)
	{
		Board board = new();
		board.SetPosition("r3k2r/p1ppqpb1/bn2pnp1/3PN3/1p2P3/2N2Q1p/PPPBBPPP/R3K2R w KQkq - 0 1");
		board.DrawBoard();
		board.MakeMove(board.StrToMove("d5e6"));
		board.DrawBoard();

		List<int> legalMoves = board.GenerateLegalMoves(board.boardState.playerToMove);
		Console.WriteLine(legalMoves.Count);
		foreach (int move in legalMoves)
		{
			board.PrintMove(move);
			int[] originalBoard = (int[]) board.board.Clone();
			BoardState originalState = board.boardState;

			board.MakeMove(move);
			board.UnmakeMove(move);

			bool boardRestored = originalBoard.SequenceEqual(board.board);
			bool stateRestored = originalState.Equals(board.boardState);

			if (!boardRestored)
			{
				Console.WriteLine("board restoration error");
				board.PrintMove(move);
				board.DrawBoard(originalBoard);
				board.DrawBoard();
			}
			if (!stateRestored)
			{
				Console.WriteLine("state restoration error");
				board.PrintMove(move);
			}
		}
		//for (int d = 1; d < 6; d++) Console.WriteLine($"depth {d} n {board.Perft(d)}");
		//int d = 2; board.PerftDivide(d);
	}
}
