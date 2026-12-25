namespace ScioChess.Chess;

struct BoardStatus
{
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

	//move flags
	const int F_EP = 0x8000;
	const int F_CP = 0x3C00;
	const int F_WKC = 0x400;
	const int F_WQC = 0x200;
	const int F_BKC = 0x100;
	const int F_BQC = 0x80;
	const int F_MP = 0x400;
	const int F_MK = 0x20;
	const int F_DMP = 0x10;
	const int F_PRN = 0x8;
	const int F_PRB = 0x4;
	const int F_PRR = 0x2;
	const int F_PRQ = 0x1;

	public const string startPos = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

	int[] board;
	int playerToMove;
	BoardStatus status;

	/*
		move structure
		0 - 7 start square
		8 - 15 target square
		17 en passant
		18 - 21 captured piece
		22 W K castle
		23 W Q castle
		24 B K castle
		25 B Q castle
		26 K moved
		27 P double move
		28 promote N
		29 promote B
		30 promote R
		31 (last) promote Q
	*/

	public Board()
	{
		board = new int[120];
	}

	int SquareToIndex(int i) => (i / 8 + 2) * 10 + i % 8 + 1;
	int IndexToSquare(int s) => s / 10 * 8 + s % 10 - 17; //h1 h2 ... h8 g1 g2 ...
	string SquareToStr(int s) => $"{(char) ('a' + s % 8)}{8 - s / 8}";
	int StrToSquareIndex(string s) => SquareToIndex((s[0] - 'a' + 1) * 8 + (s[1] - '0'));
	bool IsFriendlyPiece(int s, int p) => Math.Sign(s) == p;
	bool IsEnemyPiece(int s, int p) => Math.Sign(s) == -p;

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

		playerToMove = tokens[1] == "b" ? BLACK : WHITE;

		foreach (char c in tokens[2])
		{
			if (c == '-')
			{
				status.canCastleKW = false;
				status.canCastleQW = false;
				status.canCastleKB = false;
				status.canCastleQB = false;
				break;
			}

			if (c == 'K') status.canCastleKW = true;
			if (c == 'Q') status.canCastleQW = true;
			if (c == 'k') status.canCastleKB = true;
			if (c == 'q') status.canCastleQB = true;
		}

		//status.enPassantSquare = 
	}

	public void DrawBoard()
	{
		for (int i = 2; i < 10; i++)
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
	}

	public List<int> GenerateLegalMoves()
	{
		List<int> moves = [];

		//pseudo-legal
		for (int i = 0; i < 120; i++)
		{
			if (board[i] == 9) continue;

			switch (board[i])
			{
				case PAWN:
					if (playerToMove == BLACK)
					{
						//regular
						if (board[i + 10] == EMPTY)
						{
							moves.Add((i & 0xFF) << 24 | ((i + 10) & 0xFF) << 16);

							//double move
							if (i / 10 == 3 && board[i + 20] == EMPTY)
							{
								moves.Add((i & 0xFF) << 24 | (i + 20) << 16 | F_DMP);
							}
						}

						//captures
						if (board[i + 9] > 0 && board[i + 9] != 9)
						{
							moves.Add((i & 0xFF) << 24 | ((i + 9) & 0xFF) << 16 | (Math.Abs(board[i + 9]) & 0x07) << 10);
						}
						if (board[i + 11] > 0 && board[i + 11] != 9)
						{
							moves.Add((i & 0xFF) << 24 | ((i + 11) & 0xFF) << 16 | (Math.Abs(board[i + 11]) & 0x07) << 10);
						}

						//en passant
						if (status.enPassantSquare / 10 == i / 10 + 1)
						{
							if (status.enPassantSquare % 10 + 1 == i % 10)
							{
								moves.Add((i & 0xFF) << 24 | ((i + 9) & 0xFF) << 16 | 1 << 10);
							}
							else if (status.enPassantSquare % 10 - 1 == i % 10)
							{
								moves.Add((i & 0xFF) << 24 | ((i + 11) & 0xFF) << 16 | 1 << 10);
							}
						}

						//promotion
						if (i / 10 == 8 && i + 10 == EMPTY)
						{
							moves.Add((i & 0xFF) << 24 | ((i + 10) & 0xFF) << 16 | F_PRN);
							moves.Add((i & 0xFF) << 24 | ((i + 10) & 0xFF) << 16 | F_PRB);
							moves.Add((i & 0xFF) << 24 | ((i + 10) & 0xFF) << 16 | F_PRR);
							moves.Add((i & 0xFF) << 24 | ((i + 10) & 0xFF) << 16 | F_PRQ);
						}
					}
					else
					{
						if (board[i - 10] == EMPTY)
						{
							moves.Add((i & 0xFF) << 24 | ((i - 10) & 0xFF) << 16);

							if (i / 10 == 8 && board[i - 20] == EMPTY)
							{
								moves.Add((i & 0xFF) << 24 | (i - 20) << 16 | F_DMP);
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

						if (status.enPassantSquare / 10 == i / 10 - 1)
						{
							if (status.enPassantSquare % 10 + 1 == i % 10)
							{
								moves.Add((i & 0xFF) << 24 | ((i - 11) & 0xFF) << 16 | 1 << 10);
							}
							else if (status.enPassantSquare % 10 - 1 == i % 10)
							{
								moves.Add((i & 0xFF) << 24 | ((i - 9) & 0xFF) << 16 | 1 << 10);
							}
						}

						if (i / 10 == 3 && i - 10 == EMPTY)
						{
							moves.Add((i & 0xFF) << 24 | ((i - 10) & 0xFF) << 16 | F_PRN);
							moves.Add((i & 0xFF) << 24 | ((i - 10) & 0xFF) << 16 | F_PRB);
							moves.Add((i & 0xFF) << 24 | ((i - 10) & 0xFF) << 16 | F_PRR);
							moves.Add((i & 0xFF) << 24 | ((i - 10) & 0xFF) << 16 | F_PRQ);
						}
					}
					break;
				case KNIGHT:
					if (board[i + 8] != 9 && !IsFriendlyPiece(board[i + 8], playerToMove)) moves.Add((i & 0xFF) << 24 | ((i + 8) & 0xFF) << 16 | (Math.Abs(board[i + 8]) & 0x07) << 10);
					if (board[i - 8] != 9 && !IsFriendlyPiece(board[i - 8], playerToMove)) moves.Add((i & 0xFF) << 24 | ((i - 8) & 0xFF) << 16 | (Math.Abs(board[i - 8]) & 0x07) << 10);
					if (board[i + 12] != 9 && !IsFriendlyPiece(board[i + 12], playerToMove)) moves.Add((i & 0xFF) << 24 | ((i + 12) & 0xFF) << 16 | (Math.Abs(board[i + 12]) & 0x07) << 10);
					if (board[i - 12] != 9 && !IsFriendlyPiece(board[i - 12], playerToMove)) moves.Add((i & 0xFF) << 24 | ((i - 12) & 0xFF) << 16 | (Math.Abs(board[i - 12]) & 0x07) << 10);
					if (board[i + 19] != 9 && !IsFriendlyPiece(board[i + 19], playerToMove)) moves.Add((i & 0xFF) << 24 | ((i + 19) & 0xFF) << 16 | (Math.Abs(board[i + 19]) & 0x07) << 10);
					if (board[i - 19] != 9 && !IsFriendlyPiece(board[i - 19], playerToMove)) moves.Add((i & 0xFF) << 24 | ((i - 19) & 0xFF) << 16 | (Math.Abs(board[i - 19]) & 0x07) << 10);
					if (board[i + 21] != 9 && !IsFriendlyPiece(board[i + 21], playerToMove)) moves.Add((i & 0xFF) << 24 | ((i + 21) & 0xFF) << 16 | (Math.Abs(board[i + 21]) & 0x07) << 10);
					if (board[i - 21] != 9 && !IsFriendlyPiece(board[i - 21], playerToMove)) moves.Add((i & 0xFF) << 24 | ((i - 21) & 0xFF) << 16 | (Math.Abs(board[i - 21]) & 0x07) << 10);
					break;
				case ROOK:
					for (int j = -1; j <= 1; j += 2)
					{
						for (int _i = 1; board[i + _i * j] != 9; _i++)
						{
							if (IsFriendlyPiece(board[i + _i * j], playerToMove)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], playerToMove)) break;
						}
						for (int _i = 10; board[i + _i * j] != 9; _i += 10)
						{
							if (IsFriendlyPiece(board[i + _i * j], playerToMove)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], playerToMove)) break;
						}
					}
					break;
				case BISHOP:
					for (int j = -1; j <= 1; j += 2)
					{
						for (int _i = 11; board[i + _i * j] != 9; _i += 11)
						{
							if (IsFriendlyPiece(board[i + _i * j], playerToMove)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], playerToMove)) break;
						}
						for (int _i = 9; board[i + _i * j] != 9; _i += 9)
						{
							if (IsFriendlyPiece(board[i + _i * j], playerToMove)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], playerToMove)) break;
						}
					}
					break;
				case QUEEN:
					for (int j = -1; j <= 1; j += 2)
					{
						for (int _i = 1; board[i + _i * j] != 9; _i++)
						{
							if (IsFriendlyPiece(board[i + _i * j], playerToMove)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], playerToMove)) break;
						}
						for (int _i = 10; board[i + _i * j] != 9; _i += 10)
						{
							if (IsFriendlyPiece(board[i + _i * j], playerToMove)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], playerToMove)) break;
						}
						for (int _i = 11; board[i + _i * j] != 9; _i += 11)
						{
							if (IsFriendlyPiece(board[i + _i * j], playerToMove)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], playerToMove)) break;
						}
						for (int _i = 9; board[i + _i * j] != 9; _i += 9)
						{
							if (IsFriendlyPiece(board[i + _i * j], playerToMove)) break;
							moves.Add((i & 0xFF) << 24 | ((i + _i * j) & 0xFF) << 16 | (Math.Abs(board[i + _i * j]) & 0x07) << 10);
							if (IsEnemyPiece(board[i + _i * j], playerToMove)) break;
						}
					}
					break;
				case KING:
					for (int x = -1; x <= 1; x++)
					{
						for (int y = -1; y <= 1; y++)
						{
							if (!IsFriendlyPiece(board[i + x * 10 + y], playerToMove))
							{
								moves.Add((i & 0xFF) << 24 | ((i + x + 10 * y) & 0xFF) << 16 | (Math.Abs(board[i + x + 10 * y]) & 0x07) << 10);
							}
						}
					}

					if (playerToMove == WHITE)
					{
						if (board[93] != 0 || board[94] != 0 || board[96] != 0 || board[97] != 0) break;

						//kingside
						if (status.canCastleKW && board[98] == ROOK)
						{
							moves.Add((i & 0xFF) << 24 | (W_KCSQ & 0xFF) << 16 | F_WKC);
						}
						//queenside
						if (status.canCastleQW && board[91] == ROOK)
						{
							moves.Add((i & 0xFF) << 24 | (W_QCSQ & 0xFF) << 16 | F_WQC);
						}
					}
					else if (playerToMove == BLACK)
					{
						if (board[23] != 0 || board[24] != 0 || board[26] != 0 || board[27] != 0) break;

						//kingside
						if (status.canCastleKB && board[28] == -ROOK)
						{
							moves.Add((i & 0xFF) << 24 | (B_KCSQ & 0xFF) << 16 | F_BKC);
						}
						//queenside
						if (status.canCastleQB && board[21] == -ROOK)
						{
							moves.Add((i & 0xFF) << 24 | (B_QCSQ & 0xFF) << 16 | F_BQC);
						}
					}
					break;
			}
		}
		Console.WriteLine($"{moves.Count} pl");

		//filter
		for (int i = moves.Count - 1; i >= 0; i--)
		{
			int m = moves[i];
			TestMove(m, true);
			ulong c = ControlledSquares(-playerToMove), k = KingPosition(playerToMove);
			/*PrintU64(c);
			PrintU64(k);*/
			if ((c & k) != 0) moves.RemoveAt(i);
			TestMove(m, false);
		}
		Console.WriteLine($"{moves.Count} l");

		return moves;
	}

	public int Perft(int depth)
	{
		if (depth == 0) return 1;

		List<int> legalMoves = GenerateLegalMoves();
		int n = 0;

		foreach (int move in legalMoves)
		{
			TestMove(move, true);
			n += Perft(depth - 1);
			TestMove(move, false);
		}

		return n;
	}

	void TestMove(int move, bool make)
	{
		int startSquare = move >> 24;
		int targetSquare = (move & 0xFF0000) >> 16;

		if (make)
		{
			board[targetSquare] = board[startSquare];
			board[startSquare] = 0;

			if ((move & F_WKC) == F_WKC)
			{
				board[H1] = EMPTY;
				board[H1 - 2] = ROOK;
			}
			else if ((move & F_WQC) == F_WQC)
			{
				board[A1] = EMPTY;
				board[A1 + 3] = ROOK;
			}
			else if ((move & F_BKC) == F_BKC)
			{
				board[H8] = EMPTY;
				board[H8 - 2] = ROOK;
			}
			else if ((move & F_BQC) == F_BQC)
			{
				board[A8] = EMPTY;
				board[A8 + 3] = ROOK;
			}
		}
		else
		{
			board[startSquare] = board[targetSquare];
			board[targetSquare] = move & F_CP;

			if ((move & F_WKC) == F_WKC)
			{
				board[H1] = ROOK;
				board[H1 - 2] = EMPTY;
			}
			else if ((move & F_WQC) == F_WQC)
			{
				board[A1] = ROOK;
				board[A1 + 3] = EMPTY;
			}
			else if ((move & F_BKC) == F_BKC)
			{
				board[H8] = ROOK;
				board[H8 - 2] = EMPTY;
			}
			else if ((move & F_BQC) == F_BQC)
			{
				board[A8] = ROOK;
				board[A8 + 3] = EMPTY;
			}
		}
	}

	void MakeMove(int move)
	{
		int startSquare = move >> 24;
		int targetSquare = (move & 0xFF0000) >> 16;

		board[targetSquare] = board[startSquare];
		board[startSquare] = 0;

		int pieceMoved = targetSquare;

		if ((move & F_DMP) == F_DMP)
		{
			status.enPassantSquare = playerToMove == WHITE ? targetSquare + 10 : targetSquare - 10;
			return;
		}

		if (pieceMoved == ROOK)
		{
			if (startSquare == A1) status.canCastleQW = false;
			else if (startSquare == H1) status.canCastleKW = false;
			return;
		}
		else if (pieceMoved == -ROOK)
		{
			if (startSquare == A8) status.canCastleQB = false;
			else if (startSquare == H8) status.canCastleKB = false;
			return;
		}

		if (pieceMoved == KING)
		{
			if ((move & F_WKC) == F_WKC)
			{
				board[H1] = EMPTY;
				board[H1 - 2] = ROOK;
			}
			else if ((move & F_WQC) == F_WQC)
			{
				board[A1] = EMPTY;
				board[A1 + 3] = ROOK;
			}

			status.canCastleQW = false;
			status.canCastleKW = false;
			return;
		}
		else if (pieceMoved == -KING)
		{
			if ((move & F_BKC) == F_BKC)
			{
				board[H8] = EMPTY;
				board[H8 - 2] = ROOK;
			}
			else if ((move & F_BQC) == F_BQC)
			{
				board[A8] = EMPTY;
				board[A8 + 3] = ROOK;
			}

			status.canCastleQB = false;
			status.canCastleKB = false;
			return;
		}

		if (playerToMove == WHITE) playerToMove = BLACK;
		else playerToMove = WHITE;
	}

	void UnmakeMove(int move)
	{
		int startSquare = move >> 24;
		int targetSquare = (move & 0xFF0000) >> 16;

		board[startSquare] = board[targetSquare];
		board[targetSquare] = move & F_CP;

		int pieceMoved = startSquare;

		if ((move & F_DMP) == F_DMP)
		{
			status.enPassantSquare = 0;
			return;
		}

		if ((move & F_WKC) == F_WKC)
		{

		}

		if (pieceMoved == ROOK)
		{
			if (startSquare == A1) status.canCastleQW = false;
			else if (startSquare == H1) status.canCastleKW = false;
			return;
		}
		else if (pieceMoved == -ROOK)
		{
			if (startSquare == A8) status.canCastleQB = false;
			else if (startSquare == H8) status.canCastleKB = false;
			return;
		}

		if (pieceMoved == KING)
		{
			if ((move & F_WKC) == F_WKC)
			{
				board[H1] = EMPTY;
				board[H1 - 2] = ROOK;
			}
			else if ((move & F_WQC) == F_WQC)
			{
				board[A1] = EMPTY;
				board[A1 + 3] = ROOK;
			}

			status.canCastleQW = false;
			status.canCastleKW = false;
			return;
		}
		else if (pieceMoved == -KING)
		{
			if ((move & F_BKC) == F_BKC)
			{
				board[H8] = EMPTY;
				board[H8 - 2] = ROOK;
			}
			else if ((move & F_BQC) == F_BQC)
			{
				board[A8] = EMPTY;
				board[A8 + 3] = ROOK;
			}

			status.canCastleQB = false;
			status.canCastleKB = false;
			return;
		}

		if (playerToMove == WHITE) playerToMove = BLACK;
		else playerToMove = WHITE;
	}

	public ulong ControlledSquares(int player)
	{
		ulong controlled = 0;
		for (int i = 0; i < 120; i++)
		{
			if (!IsFriendlyPiece(board[i], player)) continue;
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
				if (board[square] > 0)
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
					}
					for (int j = 11; board[square + i * j] != 9; j += 11)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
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
					}
					for (int j = 10; board[square + i * j] != 9; j += 10)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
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
					}
					for (int j = 10; board[square + i * j] != 9; j += 10)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
					}
					for (int j = 9; board[square + i * j] != 9; j += 9)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
					}
					for (int j = 11; board[square + i * j] != 9; j += 11)
					{
						controlled |= 1UL << (63 - IndexToSquare(square + i * j));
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
		Console.Write($"{SquareToStr(SquareToIndex(startSquare))}{SquareToStr(SquareToIndex(targetSquare))}\t");
		string b = Convert.ToString(move, 2).PadLeft(32, '0');
		b = b.Insert(22, "_");
		b = b.Insert(18, "_");
		b = b.Insert(16, "_");
		b = b.Insert(8, "_");
		Console.WriteLine($"{b}\tcapt {(move & F_CP) >> 10}");
	}
}
