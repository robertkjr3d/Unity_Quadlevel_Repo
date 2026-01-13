//namespace Chess {
    using UnityEngine;
    public static class BoardRepresentation {
        public const string dimensionB = "1234";
        public const string fileNames = "abcd";
		public const string rankNames = "12345678";

        public const int _1a1 = 0;
        public const int _1b1 = 8; //2nd-level king 1
        public const int _2a1 = 32; //2nd-level king-a
        public const int _2d1 = 56; //2nd-level Queen-side-d
        public const int _4b1 = 104; //2nd-level Queen-side-4
        public const int _1c1 = 16; //3rd-level Queen-side-1
        public const int _3a1 = 64; //3rd-level Queen-side-a
        public const int _3d1 = 88; //3rd-level King-side-d
        public const int _4c1 = 112; //3rd-level King-side-4
        public const int _2c1 = 48; //2nd level Queen
        public const int _3b1 = 72; //2nd level Queen

    //Black
    public const int _1b8 = 15; //2nd-level king 1
        public const int _2a8 = 39; //2nd-level king-a
        public const int _2d8 = 63; //2nd-level Queen-side-d
        public const int _4b8 = 111; //2nd-level Queen-side-4
        public const int _1c8 = 23; //3rd-level Queen-side-1
        public const int _3a8= 71; //3rd-level Queen-side-a
        public const int _3d8 = 95; //3rd-level King-side-d
        public const int _4c8 = 119; //3rd-level King-side-4

        public const int _4d8 = 127;

        //public const int e1 = 4;
        //public const int f1 = 5;
        //public const int g1 = 6;
        //public const int h1 = 7;

        public const int a8 = 56;
		public const int b8 = 57;
		public const int c8 = 58;
		public const int d8 = 59;
		public const int e8 = 60;
		public const int f8 = 61;
		public const int g8 = 62;

        public const int maxX = 4;
        public const int maxY = 8;
        public const int maxZ = 4;

		//// Rank (0 to 7) of square 
		//public static int RankIndex (int squareIndex) {
		//	return squareIndex >> 3;
		//}

		//// File (0 to 7) of square 
		//public static int FileIndex (int squareIndex) {
		//	return squareIndex & 0b000111;
		//}

        //Coords
		public static int IndexFromCoord (int fileIndex, int rankIndex, int boardIndex) {
            //i = z + y * maxZ + x * maxY * maxZ
            return boardIndex + rankIndex * maxZ + fileIndex * maxY * maxZ;
            //return (boardIndex + 1) * ((fileIndex * 8) + rankIndex) + boardIndex;
        }

        public static int IndexFromCoord (Vector3Int coord) {
			return IndexFromCoord (coord.x, coord.y, coord.z);
		}

		public static Vector3Int CoordFromIndex (int squareIndex) {
            //(x, y, z) = (index / maxY / maxZ, (index / maxZ) % maxY, index % maxZ)
            int x = squareIndex % maxZ;
            int y = (squareIndex / maxZ) % maxY;
            int z = squareIndex / maxY / maxZ; //Truncation from division occurs but Integer expression shoud be correct...
            return new Vector3Int (x, y, z);
		}

        public static bool LightSquare (int fileIndex, int rankIndex, int boardIndex) {
            int index = IndexFromCoord(fileIndex, rankIndex, boardIndex);
            return index % 2 != 0;            
		}

		public static string SquareNameFromCoordinate (int fileIndex, int rankIndex, int boardIndex) {
			return (boardIndex + 1).ToString() + fileNames[fileIndex] + (rankIndex + 1).ToString();
		}

		public static string SquareNameFromIndex (int squareIndex) {
			return SquareNameFromCoordinate (CoordFromIndex (squareIndex));
		}

		public static string SquareNameFromCoordinate (Vector3Int coord) {
			return SquareNameFromCoordinate (coord.x, coord.y, coord.z);
		}
	}
//}