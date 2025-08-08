
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace ChessGUI
{
    public partial class Form1 : Form
    {
        private Piece[,] Board = new Piece[8, 8];
        private List<Point> LegalMoves = new List<Point>();

        private bool IsDragging = false;
        private Piece draggedPiece = null;

        private int fromX, fromY;
        private int mouseX, mouseY;

        private bool IsWhitesMove = true;

        private Point whiteKingPos;
        private Point blackKingPos;

        public Dictionary<string, Image> PieceImages = new Dictionary<string, Image>();
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            //this.Paint += PrintBoard;
            this.Paint += new PaintEventHandler(Form1_Paint);
            this.Resize += (s, e) => this.Invalidate();


            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;

            LoadPieceImages();       // חייב לבוא לפני
            SetStartingPosition();   // גם כן
        }
        private void Form1_Load(object sender, EventArgs d)
        {

        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            PrintBoard(sender, e); // draw the board first
            Graphics g = e.Graphics;
            int tileSize = GetStartingPositionOrTileSize('T');
            if (IsDragging && draggedPiece != null && Board[fromY, fromX] != null)
            {
                // Center the piece on the mouse cursor
                int drawX = mouseX - tileSize / 2;
                int drawY = mouseY - tileSize / 2;

                string key = (draggedPiece.IsWhite ? "w" : "b") + draggedPiece.Type;
                e.Graphics.DrawImage(PieceImages[key], drawX, drawY, tileSize, tileSize);

            }

            if (LegalMoves != null)
            {
                foreach (Point p in LegalMoves)
                {
                    int centerX = GetStartingPositionOrTileSize('X') + p.Y * tileSize + tileSize / 2;
                    int centerY = GetStartingPositionOrTileSize('Y') + p.X * tileSize + tileSize / 2;
                    int radius = tileSize / 2;

                    g.FillEllipse(Brushes.DarkGray, centerX - radius / 2, centerY - radius / 2, radius, radius);
                }
            }

        }

        private void LoadPieceImages()
        {
            string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            PieceImages["wp"] = Image.FromFile(Path.Combine(basePath, "w.p.png"));
            PieceImages["wr"] = Image.FromFile(Path.Combine(basePath, "w.r.png"));
            PieceImages["wn"] = Image.FromFile(Path.Combine(basePath, "w.n.png"));
            PieceImages["wb"] = Image.FromFile(Path.Combine(basePath, "w.b.png"));
            PieceImages["wq"] = Image.FromFile(Path.Combine(basePath, "w.q.png"));
            PieceImages["wk"] = Image.FromFile(Path.Combine(basePath, "w.k.png"));
            PieceImages["bp"] = Image.FromFile(Path.Combine(basePath, "b.p.png"));
            PieceImages["br"] = Image.FromFile(Path.Combine(basePath, "b.r.png"));
            PieceImages["bn"] = Image.FromFile(Path.Combine(basePath, "b.n.png"));
            PieceImages["bb"] = Image.FromFile(Path.Combine(basePath, "b.b.png"));
            PieceImages["bq"] = Image.FromFile(Path.Combine(basePath, "b.q.png"));
            PieceImages["bk"] = Image.FromFile(Path.Combine(basePath, "b.k.png"));
        }


        public void PrintBoard(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(this.BackColor);
            bool IsWhite = true;

            int FormWidth = this.ClientSize.Width;
            int FormHeight = this.ClientSize.Height;

            int TileSize = Math.Min(FormWidth, FormHeight) / 9;
            int StartingX = GetStartingPositionOrTileSize('X');
            int StartingY = GetStartingPositionOrTileSize('Y');

            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    int X = StartingX + col * TileSize;
                    int Y = StartingY + row * TileSize;

                    var brush = IsWhite ? Brushes.BurlyWood : Brushes.SaddleBrown;
                    e.Graphics.FillRectangle(brush, X, Y, TileSize, TileSize);
                    IsWhite = !IsWhite;

                    // Draw piece on board except the one being dragged
                    if (!(IsDragging && row == fromY && col == fromX))
                    {
                        Piece pieceObj = Board[row, col];
                        if (pieceObj != null)
                        {
                            string key = (pieceObj.IsWhite ? "w" : "b") + pieceObj.Type;
                            if (PieceImages.ContainsKey(key))
                                e.Graphics.DrawImage(PieceImages[key], X, Y, TileSize, TileSize);
                        }
                    }
                }
                IsWhite = !IsWhite;
            }

            // Draw dragged piece at mouse position (on top)
            if (IsDragging && draggedPiece != null)
            {
                int drawX = mouseX - TileSize / 2;
                int drawY = mouseY - TileSize / 2;

                string draggedKey = (draggedPiece.IsWhite ? "w" : "b") + draggedPiece.Type;
                if (PieceImages.ContainsKey(draggedKey))
                    e.Graphics.DrawImage(PieceImages[draggedKey], drawX, drawY, TileSize, TileSize);
            }
        }



        public int GetStartingPositionOrTileSize(char XorY) // enter 'X' or 'Y' and get the starting cooridinate, 'T' to get tile size
        {
            int FormWidth = this.ClientSize.Width;
            int FormHeight = this.ClientSize.Height;

            int TileSize = Math.Min(FormWidth, FormHeight) / 9;
            int BoardSize = TileSize * 8;

            if (XorY == 'X')
            {
                int StartingX = (FormWidth - BoardSize) / 2;
                return StartingX;
            }
            else if (XorY == 'Y')
            {
                int StartingY = (FormHeight - BoardSize) / 2;
                return StartingY;
            }
            else if (XorY == 'T')
            {
                return TileSize;
            }
            return -1;
        }
        public void PrintPiece(string piece, int XPos, int YPos, object sender, PaintEventArgs e)
        {
            int StartingX = GetStartingPositionOrTileSize('X');
            int StartingY = GetStartingPositionOrTileSize('Y');
            int TileSize = GetStartingPositionOrTileSize('T');

            int X = StartingX + (XPos - 1) * TileSize;
            int Y = StartingY + (YPos - 1) * TileSize;

            e.Graphics.DrawImage(PieceImages[piece], X, Y, TileSize, TileSize);
        }

        public void SetStartingPosition()
        {
            Board = new Piece[8, 8]
            {
                {
                    new Piece("r", false), new Piece("n", false), new Piece("b", false), new Piece("q", false),
                    new Piece("k", false), new Piece("b", false), new Piece("n", false), new Piece("r", false)
                },
                {
                    new Piece("p", false), new Piece("p", false), new Piece("p", false), new Piece("p", false),
                    new Piece("p", false), new Piece("p", false), new Piece("p", false), new Piece("p", false)
                },
                { null, null, null, null, null, null, null, null },
                { null, null, null, null, null, null, null, null },
                { null, null, null, null, null, null, null, null },
                { null, null, null, null, null, null, null, null },
                {
                    new Piece("p", true), new Piece("p", true), new Piece("p", true), new Piece("p", true),
                    new Piece("p", true), new Piece("p", true), new Piece("p", true), new Piece("p", true)
                },
                {
                    new Piece("r", true), new Piece("n", true), new Piece("b", true), new Piece("q", true),
                    new Piece("k", true), new Piece("b", true), new Piece("n", true), new Piece("r", true)
                }
            };

        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            int tileSize = GetStartingPositionOrTileSize('T');
            int startX = GetStartingPositionOrTileSize('X');
            int startY = GetStartingPositionOrTileSize('Y');

            int col = (e.X - startX) / tileSize; // X
            int row = (e.Y - startY) / tileSize; // Y

            if (col >= 0 && col < 8 && row >= 0 && row < 8 && Board[row, col] != null)
            {
                IsDragging = true;
                draggedPiece = Board[row, col];
                fromX = col;
                fromY = row;
                mouseX = e.X;
                mouseY = e.Y;
                LegalMoves = LightPossibleMoves(row, col); // pass as (Y, X)

                Board[fromY, fromX] = null;
                this.Invalidate();
            }
        }


        public List<Point> LightPossibleMoves(int row, int col)
        {
            if (Board[row, col] == null)
                return new List<Point>();

            Piece selectedPiece = Board[row, col];
            bool[,] moves = GetPossibleMoves(selectedPiece, row, col);

            return ConvertBoolArrayToPoints(moves);
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (IsDragging)
            {
                mouseX = e.X;
                mouseY = e.Y;
                this.Invalidate(); // force repaint
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (!IsDragging || draggedPiece == null)
                return;

            int tileSize = GetStartingPositionOrTileSize('T');
            int startX = GetStartingPositionOrTileSize('X');
            int startY = GetStartingPositionOrTileSize('Y');

            int col = (e.X - startX) / tileSize;
            int row = (e.Y - startY) / tileSize;

            bool validDrop = IsInsideBoard(row, col) && draggedPiece.IsWhite == IsWhitesMove;

            if (validDrop && IsPossible(draggedPiece, row, col))
            {
                bool isKing = draggedPiece.Type.ToLower() == "k";
                bool isCastlingMove = isKing && Math.Abs(col - fromX) == 2;

                UpdateKingPosition(draggedPiece, row, col); // Update king position if king moved
                // Save current board state
                Piece originalTarget = Board[row, col];
                Board[fromY, fromX] = null;
                Board[row, col] = new Piece(draggedPiece.Type, draggedPiece.IsWhite) { HasMoved = true };


                // Handle castling rook movement (simulate together with king)
                if (isCastlingMove)
                {
                    int rookFromCol = col == 6 ? 7 : 0; // kingside or queenside
                    int rookToCol = col == 6 ? 5 : 3;
                    Piece rook = Board[row, rookFromCol];

                    if (rook != null)
                    {
                        Board[row, rookFromCol] = null;
                        Board[row, rookToCol] = new Piece(rook.Type, rook.IsWhite) { HasMoved = true };
                    }
                }

                // Check if move leaves own king in check
                if (IsKingInCheck(draggedPiece.IsWhite))
                {
                    // Revert move
                    Board[fromY, fromX] = draggedPiece;
                    Board[row, col] = originalTarget;

                    if (isCastlingMove)
                    {
                        int rookFromCol = col == 6 ? 7 : 0;
                        int rookToCol = col == 6 ? 5 : 3;
                        Board[row, rookFromCol] = new Piece("r", draggedPiece.IsWhite);
                        Board[row, rookToCol] = null;
                    }
                }
                else
                {
                    // Move is valid → switch turn
                    IsWhitesMove = !IsWhitesMove;
                }
            }
            else
            {
                // Invalid move or wrong turn
                Board[fromY, fromX] = draggedPiece;
            }

            // Cleanup
            IsDragging = false;
            draggedPiece = null;
            LegalMoves.Clear();
            this.Invalidate();
        }




        // Rook-style moves: horizontal and vertical
        private void AddLinearMoves(int row, int col, bool[,] moves, Piece[,] board, bool isWhite)
        {
            int size = board.GetLength(0);

            // Down
            for (int r = row + 1; r < size; r++)
            {
                if (!TryAddMove(r, col, isWhite, board, moves)) break;
            }
            // Up
            for (int r = row - 1; r >= 0; r--)
            {
                if (!TryAddMove(r, col, isWhite, board, moves)) break;
            }
            // Right
            for (int c = col + 1; c < size; c++)
            {
                if (!TryAddMove(row, c, isWhite, board, moves)) break;
            }
            // Left
            for (int c = col - 1; c >= 0; c--)
            {
                if (!TryAddMove(row, c, isWhite, board, moves)) break;
            }
        }


        // Bishop-style moves: diagonals
        private void AddDiagonalMoves(int row, int col, bool[,] moves, Piece[,] board, bool isWhite)
        {
            int size = board.GetLength(0);

            int[] dx = { -1, -1, 1, 1 };
            int[] dy = { -1, 1, -1, 1 };

            for (int dir = 0; dir < 4; dir++)
            {
                int r = row + dy[dir];
                int c = col + dx[dir];

                while (r >= 0 && r < size && c >= 0 && c < size)
                {
                    if (!TryAddMove(r, c, isWhite, board, moves)) break;
                    r += dy[dir];
                    c += dx[dir];
                }
            }
        }



        // Returns false if a friendly piece blocks, or true otherwise
        private bool TryAddMove(int row, int col, bool isWhite, Piece[,] board, bool[,] moves)
        {
            if (!IsInsideBoard(row, col))
                return false;

            Piece p = board[row, col];
            if (p == null)
            {
                moves[row, col] = true;
                return true;
            }
            if (p.IsWhite != isWhite)
            {
                moves[row, col] = true; // Capture
            }
            return false; // Stop either way
        }

        public bool[,] GetRookMoves(int row, int col, Piece piece, Piece[,] board)
        {
            bool[,] moves = new bool[8, 8];
            AddLinearMoves(row, col, moves, board, piece.IsWhite);
            return moves;
        }

        public bool[,] GetBishopMoves(int row, int col, Piece piece, Piece[,] board)
        {
            bool[,] moves = new bool[8, 8];
            AddDiagonalMoves(row, col, moves, board, piece.IsWhite);
            return moves;
        }

        public bool[,] GetQueenMoves(int row, int col, Piece piece, Piece[,] board)
        {
            bool[,] moves = new bool[8, 8];
            AddLinearMoves(row, col, moves, board, piece.IsWhite);
            AddDiagonalMoves(row, col, moves, board, piece.IsWhite);
            return moves;
        }

        public bool IsInsideBoard(int x, int y)
        {
            return (x >= 0 && y >= 0 && x < 8 && y < 8);
        }
        public bool[,] GetPawnMoves(int row, int col, Piece piece)
        {
            bool[,] possibleMoves = new bool[8, 8];
            int direction = piece.IsWhite ? -1 : 1;

            int nextRow = row + direction;

            // Forward move
            if (IsInsideBoard(nextRow, col) && Board[nextRow, col] == null)
                possibleMoves[nextRow, col] = true;

            // Initial double move
            if ((piece.IsWhite && row == 6 || !piece.IsWhite && row == 1) &&
                Board[row + direction, col] == null && Board[row + 2 * direction, col] == null)
                possibleMoves[row + 2 * direction, col] = true;

            // Capture diagonals
            if (IsInsideBoard(nextRow, col - 1) && Board[nextRow, col - 1]?.IsWhite != piece.IsWhite && Board[nextRow, col - 1] != null)
                possibleMoves[nextRow, col - 1] = true;

            if (IsInsideBoard(nextRow, col + 1) && Board[nextRow, col + 1]?.IsWhite != piece.IsWhite && Board[nextRow, col + 1] != null)
                possibleMoves[nextRow, col + 1] = true;

            return possibleMoves;
        }


        public bool[,] GetKnightMoves(int row, int col, Piece piece)
        {
            bool[,] possibleMoves = new bool[8, 8];
            int[,] offsets = new int[,]
            {
                { 2, 1 }, { 1, 2 }, { -1, 2 }, { -2, 1 },
                { -2, -1 }, { -1, -2 }, { 1, -2 }, { 2, -1 }
            };

            for (int i = 0; i < 8; i++)
            {
                int newRow = row + offsets[i, 0];
                int newCol = col + offsets[i, 1];

                if (IsInsideBoard(newRow, newCol) &&
                    (Board[newRow, newCol] == null || Board[newRow, newCol].IsWhite != piece.IsWhite))
                {
                    possibleMoves[newRow, newCol] = true;
                }
            }

            return possibleMoves;
        }


        public bool[,] GetKingMoves(int row, int col, Piece piece)
        {
            bool[,] possibleMoves = new bool[8, 8];

            int[,] offsets = new int[,]
            {
                {-1, 0}, {-1, -1}, {0, -1}, {1, -1},
                {1, 0}, {1, 1}, {0, 1}, {-1, 1}
            };

            for (int i = 0; i < offsets.GetLength(0); i++)
            {
                int newRow = row + offsets[i, 0];
                int newCol = col + offsets[i, 1];

                if (IsInsideBoard(newRow, newCol) &&
                    (Board[newRow, newCol] == null || Board[newRow, newCol].IsWhite != piece.IsWhite))
                {
                    possibleMoves[newRow, newCol] = true;
                }
            }

            // Castling logic
            if (!piece.HasMoved)
            {
                // King-side castling
                if (CanCastle(piece.IsWhite, kingSide: true))
                {
                    possibleMoves[row, col + 2] = true;
                }

                // Queen-side castling
                if (CanCastle(piece.IsWhite, kingSide: false))
                {
                    possibleMoves[row, col - 2] = true;
                }
            }

            return possibleMoves;
        }

        private bool CanCastle(bool isWhite, bool kingSide)
        {
            int row = isWhite ? 7 : 0; // White's back rank is row 7; Black's is row 0
            //if (IsKingInCheck(isWhite))
            //{
            //    return false;
            //}
            if (kingSide)
            {
                // Rook must be at (row,7)
                Piece rook = Board[row, 7];
                if (rook == null || rook.Type.ToLower() != "r" || rook.HasMoved || rook.IsWhite != isWhite)
                    return false;

                // Squares between king and rook must be empty
                if (Board[row, 5] != null || Board[row, 6] != null)
                    return false;
            }
            else // Queen-side
            {
                // Rook must be at (row,0)
                Piece rook = Board[row, 0];
                if (rook == null || rook.Type.ToLower() != "r" || rook.HasMoved || rook.IsWhite != isWhite)
                    return false;

                // Squares between king and rook must be empty
                if (Board[row, 1] != null || Board[row, 2] != null || Board[row, 3] != null)
                    return false;
            }

            return true;
        }


        public bool[,] GetPossibleMoves(Piece piece, int row, int col)
        {
            // Get candidate pseudo-legal moves (ignoring turn gating for correctness).
            bool[,] moves = GetRawMovesIgnoreTurn(piece, row, col);
            bool[,] safeMoves = new bool[8, 8];

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    if (!moves[r, c]) continue;

                    // Save state
                    Piece originalFrom = Board[row, col];
                    Piece originalTo = Board[r, c];
                    bool originalHasMoved = originalFrom?.HasMoved ?? false;

                    // Simulate move by moving the same object
                    Board[row, col] = null;
                    Board[r, c] = originalFrom;
                    if (Board[r, c] != null)
                        Board[r, c].HasMoved = true;

                    // If we moved the king, IsKingInCheck needs to see the new king pos.
                    // But our IsKingInCheck reads Board directly, so it's correct.

                    bool inCheck = IsKingInCheck(piece.IsWhite);

                    // Undo
                    Board[row, col] = originalFrom;
                    Board[r, c] = originalTo;
                    if (Board[row, col] != null)
                        Board[row, col].HasMoved = originalHasMoved;

                    if (!inCheck)
                        safeMoves[r, c] = true;
                }
            }

            return safeMoves;
        }



        public bool IsKingInCheck(bool isWhite)
        {
            // Find king position
            int kingRow = -1, kingCol = -1;
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Piece p = Board[r, c];
                    if (p != null && p.Type.ToLower() == "k" && p.IsWhite == isWhite)
                    {
                        kingRow = r;
                        kingCol = c;
                        break;
                    }
                }
                if (kingRow != -1) break;
            }

            if (kingRow == -1) return false; // no king found

            // Check if any opponent piece can attack the king
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Piece p = Board[r, c];
                    if (p != null && p.IsWhite != isWhite)
                    {
                        bool[,] attacks = GetRawMovesIgnoreTurn(p, r, c); // <<-- important
                        if (attacks[kingRow, kingCol]) return true;
                    }
                }
            }

            return false;
        }


        // Same as GetRawMoves, but without the turn check
        // Returns pseudo-legal moves (ignores whose turn it is).
        public bool[,] GetRawMovesIgnoreTurn(Piece piece, int row, int col)
        {
            if (piece == null) return new bool[8, 8];

            switch (piece.Type.ToLower())
            {
                case "r": return GetRookMoves(row, col, piece, Board);
                case "b": return GetBishopMoves(row, col, piece, Board);
                case "q": return GetQueenMoves(row, col, piece, Board);
                case "n": return GetKnightMoves(row, col, piece);
                case "p": return GetPawnMoves(row, col, piece);
                case "k": return GetKingMoves(row, col, piece);
                default: return new bool[8, 8];
            }
        }




        private bool IsPossible(Piece piece, int targetRow, int targetCol)
        {
            if (piece == null)
                return false;

            bool[,] possibleMoves = GetPossibleMoves(piece, fromY, fromX);

            // If target square isn't in the normal legal move list, return false
            if (!possibleMoves[targetRow, targetCol])
                return false;

            // Simulate the move
            Piece originalFrom = Board[fromY, fromX];
            Piece originalTo = Board[targetRow, targetCol];

            Board[fromY, fromX] = null;
            Board[targetRow, targetCol] = new Piece(piece.Type, piece.IsWhite)
            {
                HasMoved = piece.HasMoved
            };

            bool leavesKingInCheck = IsKingInCheck(piece.IsWhite);

            // Undo simulation
            Board[fromY, fromX] = originalFrom;
            Board[targetRow, targetCol] = originalTo;

            return !leavesKingInCheck;
        }



        public List<Point> ConvertBoolArrayToPoints(bool[,] moves)
        {
            var points = new List<Point>();
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    if (moves[r, c])
                        points.Add(new Point(r, c)); // X=col, Y=row
                }
            }
            return points;
        }




        public void ResetGame()
        {
            SetStartingPosition();
            IsWhitesMove = true;
            LegalMoves.Clear();
            IsDragging = false;
            draggedPiece = null;
            this.Invalidate(); // Force repaint
        }

        public Point GetKingPoint(bool IsWhitesKing) // enter true for whites king and false for blacks king
        {
            for (int row = 0; row < Board.GetLength(0); row++)
            {
                for (int col = 0; col < Board.GetLength(1); col++)
                {
                    if (Board[row, col] != null && Board[row, col].Type.ToLower() == "k" && Board[row, col].IsWhite == IsWhitesKing)
                    {
                        return new Point(row, col);
                    }
                }
            }
            return new Point(-1, -1);
        }


        private void InitKingPositions()
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Piece p = Board[r, c];
                    if (p != null && p.Type.ToLower() == "k")
                    {
                        if (p.IsWhite) whiteKingPos = new Point(r, c);
                        else blackKingPos = new Point(r, c);
                    }
                }
            }
        }

        // Call this whenever a move is made
        private void UpdateKingPosition(Piece piece, int row, int col)
        {
            if (piece != null && piece.Type.ToLower() == "k")
            {
                if (piece.IsWhite) whiteKingPos = new Point(row, col);
                else blackKingPos = new Point(row, col);
            }
        }

        private bool MoveLeavesKingInCheck(Piece piece, int fromRow, int fromCol, int toRow, int toCol)
{
    Piece originalFrom = Board[fromRow, fromCol];
    Piece originalTo = Board[toRow, toCol];
    bool originalHasMoved = originalFrom.HasMoved;

    // simulate
    Board[fromRow, fromCol] = null;
    Board[toRow, toCol] = originalFrom;
    originalFrom.HasMoved = true;

    bool inCheck = IsKingInCheck(piece.IsWhite);

    // undo
    Board[fromRow, fromCol] = originalFrom;
    Board[toRow, toCol] = originalTo;
    originalFrom.HasMoved = originalHasMoved;

    return inCheck;
}


    }
}