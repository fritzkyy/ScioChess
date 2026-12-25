using ScioChess.Chess;

namespace ScioChess;

public class ScioChess
{
	public static void Main(string[] args)
	{
		Board board = new();
		board.SetPosition("8/8/2b5/8/n3R3/8/6P1/8 w - - 0 1");
		board.DrawBoard();

		/*List<int> legalMoves = board.GenerateLegalMoves();
		Console.WriteLine(legalMoves.Count);
		foreach (int m in legalMoves) board.PrintMove(m);*/
		/*int d = 1;
		Console.WriteLine($"depth {d} n {board.Perft(d)}");*/
	}
}