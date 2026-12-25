using ScioChess.Chess;

namespace ScioChess;

public class ScioChess
{
	public static void Main(string[] args)
	{
		Board board = new();
		board.SetPosition(Board.startPos);
		board.DrawBoard();

		/*List<int> legalMoves = board.GenerateLegalMoves();
		Console.WriteLine(legalMoves.Count);
		foreach (int m in legalMoves) board.PrintMove(m);*/
		int d = 2;
		Console.WriteLine($"depth {d} n {board.Perft(d)}");
	}
}