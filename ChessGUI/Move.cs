using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessGUI
{
    public class Move
    {
        public int FromRow { get; set; }
        public int FromCol { get; set; }
        public int ToRow { get; set; }
        public int ToCol { get; set; }
        public Piece CapturedPiece { get; set; } // Optional: if you want to store captured piece info

        public Move(int fromRow, int fromCol, int toRow, int toCol, Piece capturedPiece = null)
        {
            FromRow = fromRow;
            FromCol = fromCol;
            ToRow = toRow;
            ToCol = toCol;
            CapturedPiece = capturedPiece;
        }
    }
}
