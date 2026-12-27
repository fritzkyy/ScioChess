using System.Collections.Generic;

namespace ScioChess.Chess;

public struct BoardState
{
	public int playerToMove;
	public int enPassantSquare;
	public int hmSincePawn, numMoves;
	public bool canCastleKW, canCastleQW, canCastleKB, canCastleQB;
}

public class Board
{
	//pieces
	const int EMPTY = 0;
	const int PAWN = 1;
	const int KNIGHT = 2;
	const int BISHOP = 3;
	const int ROOK = 4;
	const int QUEEN = 5;
	const int KING = 6;

	public const int WHITE = 1;
	public const int BLACK = -1;

	//squares
	const int W_KINGPOS = 95;
	const int W_KCSQ = 97;
	const int W_QCSQ = 93;
	const int B_KINGPOS = 25;
	const int B_KCSQ = 27;
	const int B_QCSQ = 23;
	const int A1 = 91;
	const int H1 = 98;
	const int A8 = 21;
	const int H8 = 28;

	//castles
	const int W_KCAST = (W_KINGPOS & 0xFF) << 24 | (W_KCSQ & 0xFF) << 16;
	const int W_QCAST = (W_KINGPOS & 0xFF) << 24 | (W_QCSQ & 0xFF) << 16;
	const int B_KCAST = (B_KINGPOS & 0xFF) << 24 | (B_KCSQ & 0xFF) << 16;
	const int B_QCAST = (B_KINGPOS & 0xFF) << 24 | (B_QCSQ & 0xFF) << 16;

	//move flags
	const int F_EP = 0x4000;
	const int F_CP = 0x3C00;
	const int F_WKC = 0x200;
	const int F_WQC = 0x100;
	const int F_BKC = 0x80;
	const int F_BQC = 0x40;
	const int F_MK = 0x20;
	const int F_PDM = 0x8;
	const int F_PP = 0x7;

	public const string startPos = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

	public int[] board;
	public BoardState boardState;
	public Stack<BoardState> boardStates;

	/*
		move structure
		0 - 7 start square
		8 - 15 target square
		17 en passant
		18 - 21 captured piece
		22 - 26 0
		28 P double move
		29 - 31 promoted piece
	*/

	public Board()
	{
		board = new int[120];
		boardStates = new();
	}

	public int SquareToIndex(int i) => (i / 8 + 2) * 10 + i % 8 + 1;
	int IndexToSquare(int s) => s / 10 * 8 + s % 10 - 17; //h1 h2 ... h8 g1 g2 ...
	public string SquareToStr(int s) => $"{(char) ('a' + (s % 8))}{8 - s / 8}";
	public int StrToSquareIndex(string s) => SquareToIndex((s[0] - 'a') + (8 - (s[1] - '0')) * 8);
	bool IsFriendlyPiece(int s, int p) => (p == WHITE && s > 0) || (p == BLACK && p < 0);
	bool IsEnemyPiece(int s, int p) => (p == WHITE && s < 0) || (p == BLACK && p > 0);

	public void SetPosition(string fen)
	{
		string[] tokens = fen.Split(' ');
		string[] boardRanks = tokens[0].Split('/');

		if (tokens.Length != 6 || boardRanks.Length != 8)
		{
			Console.WriteLine("Invalid FEN");
			return;
		}

		int iCurrent = 0;

		for (int i = 0; i < 120; i++) board[i] = 9;
		for (int i = 0; i < 64; i++) board[SquareToIndex(i)] = 0;
		for (int i = 0; i < 8; i++)
		{			
			iCurrent = i * 8;
			foreach (char c in boardRanks[i])
			{
				if (char.IsDigit(c))
				{
					iCurrent += c - '0';
				}

				switch (c)
				{
					case 'p':
						board[SquareToIndex(iCurrent++)] = -PAWN;
						break;
					case 'P':
						board[SquareToIndex(iCurrent++)] = PAWN;
						break;
					case 'n':
						board[SquareToIndex(iCurrent++)] = -KNIGHT;
						break;
					case 'N':
						board[SquareToIndex(iCurrent++)] = KNIGHT;
						break;
					case 'b':
						board[SquareToIndex(iCurrent++)] = -BISHOP;
						break;
					case 'B':
						board[SquareToIndex(iCurrent++)] = BISHOP;
						break;
					case 'r':
						board[SquareToIndex(iCurrent++)] = -ROOK;
						break;
					case 'R':
						board[SquareToIndex(iCurrent++)] = ROOK;
						break;
					case 'q':
						board[SquareToIndex(iCurrent++)] = -QUEEN;
						break;
					case 'Q':
						board[SquareToIndex(iCurrent++)] = QUEEN;
						break;
					case 'k':
						board[SquareToIndex(iCurrent++)] = -KING;
						break;
					case 'K':
						board[SquareToIndex(iCurrent++)] = KING;
						break;
				}
			}
		}

		boardState.playerToMove = tokens[1] == "b" ? BLACK : WHITE;

		foreach (char c in tokens[2])
		{
			if (c == '-')
			{
				boardState.canCastleKW = false;
				boardState.canCastleQW = false;
				boardState.canCastleKB = false;
				boardState.canCastleQB = false;
				break;
			}

			if (c == 'K') boardState.canCastleKW = true;
			if (c == 'Q') boardState.canCastleQW = true;
			if (c == 'k') boardState.canCastleKB = true;
			if (c == 'q') boardState.canCastleQB = true;
		}

		//boardState.enPassantSquare =
	}

	public void DrawBoard()
	{
		/*for (int i = 2; i < 10; i++)
		{
			for (int j = 1; j < 9; j++)
			{
				switch (board[i * 10 + j])
				{
					case 0:
						Console.Write('.');
						break;
					case PAWN:
						Console.Write('P');
						break;
					case -PAWN:
						Console.Write('p');
						break;
					case KNIGHT:
						Console.Write('N');
						break;
					case -KNIGHT:
						Console.Write('n');
						break;
					case BISHOP:
						Console.Write('B');
						break;
					case -BISHOP:
						Console.Write('b');
						break;
					case ROOK:
						Console.Write('R');
						break;
					case -ROOK:
						Console.Write('r');
						break;
					case QUEEN:
						Console.Write('Q');
						break;
					case -QUEEN:
						Console.Write('q');
						break;
					case KING:
						Console.Write('K');
						break;
					case -KING:
						Console.Write('k');
						break;
				}
			}
			Console.Write('\n');
		}
		Console.WriteLine($"cw {boardState.canCastleKW} {boardState.canCastleQW}");
		Console.WriteLine($"cb {boardState.canCastleKB} {boardState.canCastleQB}");*/

		for (int i = 0; i < 12; i++)
		{
			for (int j = 0; j < 10; j++)
			{
				switch (board[i * 10 + j])
				{
					case 0:
						Console.Write('.');
						break;
					case PAWN:
						Console.Write('P');
						break;
					case -PAWN:
						Console.Write('p');
						break;
					case KNIGHT:
						Console.Write('N');
						break;
					case -KNIGHT:
						Console.Write('n');
						break;
					case BISHOP:
						Console.Write('B');
						break;
					case -BISHOP:
						Console.Write('b');
						break;
					case ROOK:
						Console.Write('R');
						break;
					case -ROOK:
						Console.Write('r');
						break;
					case QUEEN:
						Console.Write('Q');
						break;
					case -QUEEN:
						Console.Write('q');
						break;
					case KING:
						Console.Write('K');
						break;
					case -KING:
						Console.Write('k');
						break;
					case 9:
						Console.Write("_");
						break;
				}
			}
			Console.WriteLine();
		}
		Console.WriteLine();
	}

	public void DrawBoard(int[] sq)
	{
		for (int i = 2; i < 10; i++)
		{
			for (int j = 1; j < 9; j++)
			{
				switch (sq[i * 10 + j])
				{
					case 0:
						Console.Write('.');
						break;
					case PAWN:
						Console.Write('P');
						break;
					case -PAWN:
						Console.Write('p');
						break;
					case KNIGHT:
						Console.Write('N');
						break;
					case -KNIGHT:
						Console.Write('n');
						break;
					case BISHOP:
						Console.Write('B');
						break;
					case -BISHOP:
						Console.Write('b');
						break;
					case ROOK:
						Console.Write('R');
						break;
					case -ROOK:
						Console.Write('r');
						break;
					case QUEEN:
						Console.Write('Q');
						break;
					case -QUEEN:
						Console.Write('q');
						break;
					case KING:
						Console.Write('K');
						break;
					case -KING:
						Console.Write('k');
						break;
				}
			}
			Console.Write('\n');
		}
		Console.WriteLine($"cw {boardState.canCastleKW} {boardState.canCastleQW}");
		Console.WriteLine($"cb {boardState.canCastleKB} {boardState.canCastleQB}");

	}

	public List<int> GenerateLegalMoves(int p)
	{
		List<int> moves = [];

		//pseudo-legal
		for (int i = 0; i < 120; i++)
		{
			if (board[i] == 9 || board[i] == EMPTY) continue;

			switch (p == WHITE ? board[i] : -board[i])
			{
				case PAWN:
					if (p == BLACK)
					{
						//regular
						if (board[i + 10] == EMPTY)
						{
							moves.Add((i & 0xFF) << 24 | ((i + 10) & 0xFF) << 16);

							//double move
							if (i / 10 == 3 && board[i + 20] == EMPTY)
							{
								moves.Add((i & 0xFF) << 24 | (i + 20) << 16 | F_PDM);
							}
						}

						//captures
						if (board[i + 9] != 9 && IsEnemyPiece(board[i + 9], p))
						{
							moves.Add((i & 0xFF) << 24 | ((i + 9) & 0xFF) << 16 | (Math.Abs(board[i + 9]) & 0x07) << 10);Console.WriteLine("aaaaa");
						}
						if (board[i + 11] != 9 && IsEnemyPiece(board[i + 11], p))
						{
							moves.Add((i & 0xFF) << 24 | ((i + 11) & 0xFF) << 16 | (Math.Abs(board[i + 11]) & 0x07) << 10);Console.WriteLine("aaaaa");
						}

						//en passant
						if (boardState.enPassantSquare / 10 == i / 10 + 1)
						{
							moves.Add((i & 0xFF) << 24 | (boardState.enPassantSquare & 0xFF) << 16 | 1 << 14);
						}

						//promotion
						if (i / 10 == 8 && i + 10 == EMPTY)
						{
							moves.Add((i & 0xFF) << 24 | ((i + 10) & 0xFF) << 16 | KNIGHT);
							moves.Add((i & 0xFF) << 24 | ((i + 10) & 0xFF) << 16 | BISHOP);
							moves.Add((i & 0xFF) << 24 | ((i + 10) & 0xFF) << 16 | ROOK);
							moves.Add((i & 0xFF) << 24 | ((i + 10) & 0xFF) << 16 | QUEEN);
						}
					}
					else
					{
						if (board[i - 10] == EMPTY)
						{
							moves.Add((i & 0xFF) << 24 | ((i - 10) & 0xFF) << 16);

							if (i / 10 == 8 && board[i - 20] == EMPTY)
							{
								moves.Add((i & 0xFF) << 24 | (i - 20) << 16 | F_PDM);
							}
						}

						if (board[i - 9] < 0)
						{
							moves.Add((i & 0xFF) << 24 | ((i - 9) & 0xFF) << 16 | (Math.Abs(board[i - 9]) & 0x07) << 10);
						}
						if (board[i - 11] < 0)
						{
							moves.Add((i & 0xFF) << 24 | ((i - 11) & 0xFF) << 16 | (Math.Abs(board[i - 11]) & 0x07) << 10);
						}

						if (boardState.enPassantSquare / 10 == i / 10 - 1)
						{
							moves.Add((i & 0xFF) << 24 | (boardState.enPassantSquare & 0xFF) << 16 | 1 << 14);
						}

						if (i / 10 == 3 && i - 10 == EMPTY)
						{
							moves.Add((i & 0xFF) << 24 | ((i - 10) & 0xFF) << 16 | KNIGHT);
							moves.Add((i & 0xFF) << 24 | ((i - 10) & 0xFF) << 16 | BISHOP);
							moves.Add((i & 0xFF) << 24 | ((i - 10) & 0xFF) << 16 | ROOK);
							moves.Add((i & 0xFF) << 24 | ((i - 10) & 0xFF) << 16 | QUEEN);
						}
					}
					break;
				case KNIGHT:
					if (board[i + 8] == EMPTY || IsEnemyPiece(board[i + 8], p)) moves.Add((i & 0xFF) << 24 | ((i + 8) & 0xFF) << 16 | (Math.Abs(board[i + 8]) & 0x07) << 10);
					if (board[i - 8] == EMPTY || IsEnemyPiece(board[i - 8], p)) moves.Add((i & 0xFF) << 24 | ((i - 8) & 0xFF) << 16 | (Math.Abs(board[i - 8]) & 0x07) << 10);
					if (board[i + 12] == EMPTY || IsEnemyPiece(board[i + 12], p)) moves.Add((i & 0xFF) << 24 | ((i + 12) & 0xFF) << 16 | (Math.Abs(board[i + 12]) & 0x07) << 10);
					if (board[i - 12] == EMPTY || IsEnemyPiece(board[i - 12], p)) moves.Add((i & 0xFF) << 24 | ((i - 12) & 0xFF) << 16 | (Math.Abs(board[i - 12]) & 0x07) << 10);
					if (board[i + 19] == EMPTY || IsEnemyPiece(board[i + 19], p)) moves.Add((i & 0xFF) << 24 | ((i + 19) & 0xFF) << 16 | (Math.Abs(board[i + 19]) & 0x07) << 10);
					if (board[i - 19] == EMPTY || IsEnemyPiece(board[i - 19], p)) moves.Add((i & 0xFF) << 24 | ((i - 19) & 0xFF) << 16 | (Math.Abs(board[i - 19]) & 0x07) << 10);
					if (board[i + 21] == EMPTY || IsEnemyPiece(board[i + 21], p)) moves.Add((i & 0xFF) << 24 | ((i + 21) & 0xFF) << 16 | (Math.Abs(board[i + 21]) & 0x07) << 10);
					if (board[i - 21] == EMPTY || IsEnemyPiece(board[i - 21], p)) moves.Add((i & 0xFF) << 24 | ((i - 21) & 0xFF) << 16 | (Math.Abs(board[i - 21]) & 0x07) << 10);
					break;
				case ROOK:
					for (int j = -1; j <= 1; j += 2)
					{
						for (int _i = 1; board[i + _i * j] != 9; _i++)
						{
							if (IsFriendlyPiece(board[i + _i * j], p)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], p)) break;
						}
						for (int _i = 10; board[i + _i * j] != 9; _i += 10)
						{
							if (IsFriendlyPiece(board[i + _i * j], p)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], p)) break;
						}
					}
					break;
				case BISHOP:
					for (int j = -1; j <= 1; j += 2)
					{
						for (int _i = 11; board[i + _i * j] != 9; _i += 11)
						{
							Console.WriteLine($"{j} {SquareToStr(IndexToSquare(i+_i*j))} {board[i+_i*j]}");
							if (IsFriendlyPiece(board[i + _i * j], p)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], p)) break;
						}
						for (int _i = 9; board[i + _i * j] != 9; _i += 9)
						{
							Console.WriteLine($"{j} {SquareToStr(IndexToSquare(i+_i*j))} {board[i+_i*j]}");
							if (IsFriendlyPiece(board[i + _i * j], p)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], p)) break;
						}
					}
					break;
				case QUEEN:
					for (int j = -1; j <= 1; j += 2)
					{
						for (int _i = 1; board[i + _i * j] != 9; _i++)
						{
							if (IsFriendlyPiece(board[i + _i * j], p)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], p)) break;
						}
						for (int _i = 10; board[i + _i * j] != 9; _i += 10)
						{
							if (IsFriendlyPiece(board[i + _i * j], p)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], p)) break;
						}
						for (int _i = 11; board[i + _i * j] != 9; _i += 11)
						{
							if (IsFriendlyPiece(board[i + _i * j], p)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], p)) break;
						}
						for (int _i = 9; board[i + _i * j] != 9; _i += 9)
						{
							if (IsFriendlyPiece(board[i + _i * j], p)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], p)) break;
						}
					}
					break;
				case KING:
					for (int x = -1; x <= 1; x++)
					{
						for (int y = -1; y <= 1; y++)
						{
							if (!IsFriendlyPiece(board[i + x * 10 + y], p) && board[i + x * 10 + y] != 9)
							{
								moves.Add((i & 0xFF) << 24 | ((i + x * 10 + y) & 0xFF) << 16 | (Math.Abs(board[i + x * 10 + y]) & 0x07) << 10);
							}
						}
					}

					if (p == WHITE)
					{
						if (board[92] != 0 || board[93] != 0 || board[94] != 0 || board[96] != 0 || board[97] != 0) break;

						//kingside
						if (boardState.canCastleKW && board[98] == ROOK)
						{
							moves.Add(W_KCAST);

						}
						//queenside
						if (boardState.canCastleQW && board[91] == ROOK)
						{
							moves.Add(W_QCAST);
						}
					}
					else
					{
						if (board[22] != 0 || board[23] != 0 || board[24] != 0 || board[26] != 0 || board[27] != 0) break;

						//kingside
						if (boardState.canCastleKB && board[28] == -ROOK)
						{
							moves.Add(B_KCAST);
						}
						//queenside
						if (boardState.canCastleQB && board[21] == -ROOK)
						{
							moves.Add(B_QCAST);
						}
					}
					break;
			}
		}
		//Console.WriteLine($"{moves.Count} pl");

		//filter
		for (int i = moves.Count - 1; i >= 0; i--)
		{
			int m = moves[i];
			//PrintMove(m);
			MakeMove(m);
			ulong c = ControlledSquares(boardState.playerToMove), k = KingPosition(-boardState.playerToMove);
			//PrintU64(c);
			//PrintU64(k);
			if ((c & k) != 0) moves.RemoveAt(i);
			UnmakeMove(m);
		}
		//Console.WriteLine($"{moves.Count} l");

		return moves;
	}

	public void PerftDivide(int depth)
	{
		List<int> legalMoves = GenerateLegalMoves(boardState.playerToMove);
		int n = 0;

		foreach (int move in legalMoves)
		{
			MakeMove(move);
			int k = Perft(depth - 1);
			UnmakeMove(move);
			Console.WriteLine($"{MoveToStr(move)}: {k}");
			n += k;
		}

		Console.WriteLine($"total {n}");
	}

	public int Perft(int depth)
	{
		if (depth == 0) return 1;

		List<int> legalMoves = GenerateLegalMoves(boardState.playerToMove);
		int n = 0;

		foreach (int move in legalMoves)
		{
			//PrintMove(move);
			MakeMove(move);
			n += Perft(depth - 1);
			UnmakeMove(move);
		}

		return n;
	}

	public void MakeMove(int move)
	{
		int startSquare = move >> 24;
		int targetSquare = (move & 0xFF0000) >> 16;

		boardStates.Push(boardState);

		int pieceMoved = board[startSquare];

		board[targetSquare] = board[startSquare];
		board[startSquare] = 0;

		if ((move & F_EP) != 0)
		{
			if (boardState.playerToMove == WHITE) board[targetSquare - 10] = EMPTY;
			else board[targetSquare + 10] = EMPTY;
		}

		if ((move & F_PP) != 0)
		{
			board[targetSquare] = (move & F_PP) * boardState.playerToMove;
		}

		boardState.enPassantSquare = 0;
		if ((move & F_PDM) == F_PDM)
		{
			boardState.enPassantSquare = boardState.playerToMove == WHITE ? targetSquare + 10 : targetSquare - 10;
		}

		if (pieceMoved == ROOK)
		{
			if (startSquare == A1) boardState.canCastleQW = false;
			else if (startSquare == H1) boardState.canCastleKW = false;
		}
		else if (pieceMoved == -ROOK)
		{
			if (startSquare == A8) boardState.canCastleQB = false;
			else if (startSquare == H8) boardState.canCastleKB = false;
		}

		if (pieceMoved == KING)
		{
			if (move == W_KCAST)
			{
				board[H1] = EMPTY;
				board[H1 - 2] = ROOK;
			}
			else if (move == W_QCAST)
			{
				board[A1] = EMPTY;
				board[A1 + 3] = ROOK;
			}

			boardState.canCastleQW = false;
			boardState.canCastleKW = false;
		}
		else if (pieceMoved == -KING)
		{
			if (move == B_KCAST)
			{
				board[H8] = EMPTY;
				board[H8 - 2] = -ROOK;
			}
			else if (move == B_QCAST)
			{
				board[A8] = EMPTY;
				board[A8 + 3] = -ROOK;
			}

			boardState.canCastleQB = false;
			boardState.canCastleKB = false;
		}

		if (boardState.playerToMove == WHITE) boardState.playerToMove = BLACK;
		else boardState.playerToMove = WHITE;
	}

	public void UnmakeMove(int move)
	{
		int startSquare = move >> 24;
		int targetSquare = (move & 0xFF0000) >> 16;

		BoardState previousState = boardStates.Pop();

		int pieceMoved = board[targetSquare];

		board[startSquare] = (move & F_PP) != 0 ? PAWN * previousState.playerToMove : board[targetSquare];
		board[targetSquare] = ((move & F_CP) >> 10) * -previousState.playerToMove;

		if ((move & F_EP) != 0)
		{
			int capturedPawnSquare = previousState.playerToMove == WHITE ? targetSquare - 10 : targetSquare + 10;
			board[capturedPawnSquare] = -previousState.playerToMove * PAWN;
		}

		if (pieceMoved == KING)
		{
			if (move == W_KCAST)
			{
				board[H1] = ROOK;
				board[H1 - 2] = EMPTY;
			}
			else if (move == W_QCAST)
			{
				board[A1] = ROOK;
				board[A1 + 3] = EMPTY;
			}
		}
		else if (pieceMoved == -KING)
		{
			if (move == B_KCAST)
			{
				board[H8] = -ROOK;
				board[H8 - 2] = EMPTY;
			}
			else if (move == B_QCAST)
			{
				board[A8] = -ROOK;
				board[A8 + 3] = EMPTY;
			}
		}

		boardState = previousState;
	}

	public ulong ControlledSquares(int player)
	{
		ulong controlled = 0;
		for (int i = 0; i < 120; i++)
		{
			if (board[i] == 9 || !IsFriendlyPiece(board[i], player)) continue;
			controlled |= ControlledSquaresForPiece(i);
		}
		return controlled;
	}

	public ulong ControlledSquaresForPiece(int square)
	{
		ulong controlled = 0;
		int player = (board[square] > 0) ? WHITE : BLACK;

		switch (Math.Abs(board[square]))
		{
			case PAWN:
				if (player == WHITE)
				{
					if (board[square - 11] != 9) controlled |= 1UL << (63 - IndexToSquare(square - 11));
					if (board[square - 9] != 9) controlled |= 1UL << (63 - IndexToSquare(square - 9));
				}
				else
				{
					if (board[square + 11] != 9) controlled |= 1UL << (63 - IndexToSquare(square + 11));
					if (board[square + 9] != 9) controlled |= 1UL << (63 - IndexToSquare(square + 9));
				}
				return controlled;
			case KNIGHT:
				if (board[square - 21] != 9) controlled |= 1UL << (63 - IndexToSquare(square - 21));
				if (board[square - 19] != 9) controlled |= 1UL << (63 - IndexToSquare(square - 19));
				if (board[square - 12] != 9) controlled |= 1UL << (63 - IndexToSquare(square - 12));
				if (board[square - 8] != 9) controlled |= 1UL << (63 - IndexToSquare(square - 8));
				//Console.WriteLine($"{square + 21} {IndexToSquare(square+21)}");
				if (board[square + 21] != 9) controlled |= 1UL << (63 - IndexToSquare(square + 21));
				if (board[square + 19] != 9) controlled |= 1UL << (63 - IndexToSquare(square + 19));
				if (board[square + 12] != 9) controlled |= 1UL << (63 - IndexToSquare(square + 12));
				if (board[square + 8] != 9) controlled |= 1UL << (63 - IndexToSquare(square + 8));
				return controlled;
			case BISHOP:
			{
				for (int i = -1; i <= 1; i += 2)
				{
					for (int j = 9; board[square + i * j] != 9; j += 9)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
						if (board[square + i * j] != EMPTY) break;
					}
					for (int j = 11; board[square + i * j] != 9; j += 11)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
						if (board[square + i * j] != EMPTY) break;
					}
				}
				return controlled;
			}
			case ROOK:
			{
				for (int i = -1; i <= 1; i += 2)
				{
					for (int j = 1; board[square + i * j] != 9; j++)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
						if (board[square + i * j] != EMPTY) break;
					}
					for (int j = 10; board[square + i * j] != 9; j += 10)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
						if (board[square + i * j] != EMPTY) break;
					}
				}
				return controlled;
			}
			case QUEEN:
			{
				for (int i = -1; i <= 1; i += 2)
				{
					for (int j = 1; board[square + i * j] != 9; j++)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
						if (board[square + i * j] != EMPTY) break;
					}
					for (int j = 10; board[square + i * j] != 9; j += 10)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
						if (board[square + i * j] != EMPTY) break;
					}
					for (int j = 9; board[square + i * j] != 9; j += 9)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
						if (board[square + i * j] != EMPTY) break;
					}
					for (int j = 11; board[square + i * j] != 9; j += 11)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
						if (board[square + i * j] != EMPTY) break;
					}
				}
				return controlled;
			}
			case KING:
			{
				for (int j = -1; j <= 1; j++)
				{
					for (int k = -1; k <= 1; k++)
					{
						if (board[square + 10 * j + k] != 9) controlled |= 1UL << (63 - IndexToSquare(square + 10 * j + k));
					}
				}
				return controlled;
			}
		}
		return 0;
	}

	public ulong KingPosition(int player)
	{
		int i;
		for (i = 0; i < 120; i++)
		{
			if (board[i] == KING && player == WHITE || board[i] == -KING && player == BLACK) break;
		}
		return 1UL << (63 - IndexToSquare(i));
	}

	public void PrintU64(ulong x)
	{
		string s = Convert.ToString((long)x, 2).PadLeft(64, '0');

		for (int i = 8; i < 64; i += 8)
		{
			s = s.Insert(i + (i / 8 - 1), "\n");
		}
		Console.WriteLine(s);
		Console.WriteLine();
	}

	public void PrintMove(int move)
	{
		int startSquare = move >> 24, targetSquare = (move & 0xFF0000) >> 16;
		Console.Write($"{MoveToStr(move)}\t");
		string b = Convert.ToString(move, 2).PadLeft(32, '0');
		b = b.Insert(29, "_");
		b = b.Insert(22, "_");
		b = b.Insert(18, "_");
		b = b.Insert(16, "_");
		b = b.Insert(8, "_");
		Console.WriteLine($"{b}\tcapt {(move & F_CP) >> 10}\tpr {(move & F_PP)}\tpdm {(move & F_PDM) >> 3}\tep {(move & F_EP) >> 14}");
	}

	public int StrToMove(string m)
	{
		if (m.Length < 4) return 0;

		int s = SquareToIndex((m[0] - 'a') + (8 - (m[1] - '0')) * 8);
		int e = SquareToIndex((m[2] - 'a') + (8 - (m[3] - '0')) * 8);

		return (s & 0xFF) << 24 | (e & 0xFF) << 16 | (Math.Abs(board[e]) & 0xFF) << 10;
	}

	public string MoveToStr(int m)
	{
		int startSquare = m >> 24, targetSquare = (m & 0xFF0000) >> 16;
		return $"{SquareToStr(IndexToSquare(startSquare))}{SquareToStr(IndexToSquare(targetSquare))}";
	}
}
