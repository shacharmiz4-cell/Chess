using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessGUI
{
    public class Piece
    {
        public string Type { get; set; }        // e.g. "rook", "pawn", etc.
        public bool IsWhite { get; set; }       // true = white, false = black
        public bool HasMoved { get; set; }      // Useful for castling / pawn moves

        public Piece(string type, bool isWhite)
        {
            Type = type;
            IsWhite = isWhite;
            HasMoved = false; // Initialize HasMoved to false
        }
    }
}
