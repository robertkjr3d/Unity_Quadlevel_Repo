namespace Chess {
	using System.Collections.Generic;
	using static System.Math;
    using static BoardRepresentation;
    using UnityEngine;

    public static class PrecomputedMoveData {
        public const int WhiteIndex = 0;
        public const int BlackIndex = 1;

        // First 4 are orthogonal, last 4 are diagonals (N, S, W, E, up, down,   NW, SE, NE, SW) 3D-NW , N , NE ,  SW, S, SE
        public static readonly int[] directionOffsets = { 8, -8, -1, 1, -32, 32  , 7, -7, 9, -9, -33,  -31, 31, 33 };

		// Stores number of moves available in each of the 8 directions for every square on the board
		// Order of directions is: N, S, W, E, NW, SE, NE, SW
		// So for example, if availableSquares[0][1] == 7...
		// that means that there are 7 squares to the north of b1 (the square with index 1 in board array)
		public static readonly int[][] numSquaresToEdge;

		// Stores array of indices for each square a knight can land on from any square on the board
		// So for example, knightMoves[0] is equal to {10, 17}, meaning a knight on a1 can jump to c2 and b3
		public static readonly byte[][] knightMoves;
		public static readonly byte[][] kingMoves;

		// Pawn attack directions for white and black (NW, NE, UN, DN;     SW SE,US,DS) 
		public static readonly byte[][] pawnAttackDirections = {
			new byte[] { 6, 7, 10, 12 }, new byte[] { 8, 9, 11, 13 }
		};

        public static readonly int[][] pawnAttacksWhite;
		public static readonly int[][] pawnAttacksBlack;
		public static readonly int[] directionLookup;

		public static readonly ulong[] kingAttackBitboards;
		public static readonly ulong[] knightAttackBitboards;
		public static readonly ulong[][] pawnAttackBitboards;

		public static readonly ulong[] rookMoves;
		public static readonly ulong[] bishopMoves;
		public static readonly ulong[] queenMoves;

		// Aka manhattan distance (answers how many moves for a rook to get from square a to square b)
		public static int[, ] orthogonalDistance;
		// Aka chebyshev distance (answers how many moves for a king to get from square a to square b)
		public static int[, ] kingDistance;
		public static int[] centreManhattanDistance;

		public static int NumRookMovesToReachSquare (int startSquare, int targetSquare) {
			return orthogonalDistance[startSquare, targetSquare];
		}

		public static int NumKingMovesToReachSquare (int startSquare, int targetSquare) {
			return kingDistance[startSquare, targetSquare];
		}

		// Initialize lookup data
		static PrecomputedMoveData () {
			pawnAttacksWhite = new int[128][];
			pawnAttacksBlack = new int[128][];
			numSquaresToEdge = new int[8][];
			knightMoves = new byte[128][];
			kingMoves = new byte[128][];
			numSquaresToEdge = new int[128][];

			rookMoves = new ulong[128];
			bishopMoves = new ulong[128];
			queenMoves = new ulong[128];

			// Calculate knight jumps and available squares for each square on the board.
			// See comments by variable definitions for more info.
			int[] allKnightJumps = { 15, 17, -17, -15, 10, -6, 6, -10, -30, -34, -63, -65, 30, 34, 63, 65 };

			knightAttackBitboards = new ulong[128];
			kingAttackBitboards = new ulong[128];
			pawnAttackBitboards = new ulong[128][];

			for (int squareIndex = 0; squareIndex < 128; squareIndex++) {
                Vector3Int v3 = CoordFromIndex(squareIndex);
                //int y = squareIndex / 8;
                //int x = squareIndex - y * 8;

                int north = 7 - v3.y;
				int south = v3.y;
				int east = v3.x;
				int west = 3 - v3.x;
                int up = 3 - v3.z;
                int down = v3.z;
                numSquaresToEdge[squareIndex] = new int[14];
                numSquaresToEdge[squareIndex][0] = north;
                numSquaresToEdge[squareIndex][1] = south;
                numSquaresToEdge[squareIndex][2] = west;
                numSquaresToEdge[squareIndex][3] = east;
                numSquaresToEdge[squareIndex][4] = up;
                numSquaresToEdge[squareIndex][5] = down;
                numSquaresToEdge[squareIndex][6] = Min(north, west);
                numSquaresToEdge[squareIndex][7] = Min(north, east);
                numSquaresToEdge[squareIndex][8] = Min(south, west);
                numSquaresToEdge[squareIndex][9] = Min(south, east);
                numSquaresToEdge[squareIndex][10] = Min(up, north);
                numSquaresToEdge[squareIndex][11] = Min(up, south);
                numSquaresToEdge[squareIndex][12] = Min(down, north);
                numSquaresToEdge[squareIndex][13] = Min(down, south);

                // Calculate all squares knight can jump to from current square
                var legalKnightJumps = new List<byte> ();
				ulong knightBitboard = 0;
				foreach (int knightJumpDelta in allKnightJumps) {
					int knightJumpSquare = squareIndex + knightJumpDelta;
					if (knightJumpSquare >= 0 && knightJumpSquare < 128) {
                        Vector3Int m = CoordFromIndex(knightJumpDelta);
						int knightSquareX = m.x;
                        int knightSquareY = m.y;
                        int knightSquareZ = m.z;
                        // Ensure knight has moved max of 2 squares on x/y/z axis (to reject indices that have wrapped around side of board)
                        int maxCoordMoveDst = Max(Max(Abs(v3.x - knightSquareX), Abs(v3.y - knightSquareY)), Abs(v3.z - knightSquareZ));
						if (maxCoordMoveDst == 2) {
							legalKnightJumps.Add ((byte) knightJumpSquare);
							knightBitboard |= 1ul << knightJumpSquare;
						}
					}
				}
				knightMoves[squareIndex] = legalKnightJumps.ToArray ();
				knightAttackBitboards[squareIndex] = knightBitboard;

				// Calculate all squares king can move to from current square (not including castling)
				var legalKingMoves = new List<byte> ();
				foreach (int kingMoveDelta in directionOffsets) {
					int kingMoveSquare = squareIndex + kingMoveDelta;
					if (kingMoveSquare >= 0 && kingMoveSquare < 128) {
                        Vector3Int m = CoordFromIndex(kingMoveSquare);
                        int kingSquareX = m.x;
                        int kingSquareY = m.y;
                        int kingSquareZ = m.z;
						// Ensure king has moved max of 1 square on x/y axis (to reject indices that have wrapped around side of board)
						//int maxCoordMoveDst = System.Math.Max (System.Math.Abs (v3.x - kingSquareX), System.Math.Abs (v3.y - kingSquareY));
                        int maxCoordMoveDst = Max(Max(Abs(v3.x - kingSquareX), Abs(v3.y - kingSquareY)), Abs(v3.z - kingSquareZ));
                        if (maxCoordMoveDst == 1) {
							legalKingMoves.Add ((byte) kingMoveSquare);
							kingAttackBitboards[squareIndex] |= 1ul << kingMoveSquare;
						}
					}
				}
				kingMoves[squareIndex] = legalKingMoves.ToArray ();

				// Calculate legal pawn captures for white and black
				List<int> pawnCapturesWhite = new List<int> ();
				List<int> pawnCapturesBlack = new List<int> ();
                int[] allPawn = { 9, -7, -31, 33 };
                pawnAttackBitboards[squareIndex] = new ulong[2];
                foreach (int pawnMoveDeltaWhite in allPawn)
                {
                    int pawnMoveWhite = squareIndex + pawnMoveDeltaWhite;
                    if (pawnMoveWhite >= 0 && pawnMoveWhite <= 128)
                    {
                        pawnCapturesWhite.Add(pawnMoveWhite);
                        pawnAttackBitboards[squareIndex][WhiteIndex] |= 1ul << (pawnMoveWhite);
                    }

                    int pawnMoveDeltaBlack = -pawnMoveDeltaWhite;
                    int pawnMoveBlack = squareIndex + pawnMoveDeltaBlack;
                    if (pawnMoveBlack >= 0 && pawnMoveBlack <= 128)
                    {
                        pawnCapturesBlack.Add(pawnMoveBlack);
                        pawnAttackBitboards[squareIndex][BlackIndex] |= 1ul << (pawnMoveBlack);
                    }
                }
				pawnAttacksWhite[squareIndex] = pawnCapturesWhite.ToArray ();
				pawnAttacksBlack[squareIndex] = pawnCapturesBlack.ToArray ();

                int[] rookDirectionOffsets = { 8, -8, -1, 1, -32, 32 };
				// Rook moves
				for (int directionIndex = 0; directionIndex < 6; directionIndex++) {
					int currentDirOffset = rookDirectionOffsets[directionIndex];
					for (int n = 0; n < numSquaresToEdge[squareIndex][directionIndex]; n++) {
						int targetSquare = squareIndex + currentDirOffset * (n + 1);
						rookMoves[squareIndex] |= 1ul << targetSquare;
					}
				}
                int[] bishopDirectionOffsets = { 7, -7, 9, -9, -31, -33, 31, 33 };
                // Bishop moves
                for (int directionIndex = 0; directionIndex < 8; directionIndex++) {
					int currentDirOffset = bishopDirectionOffsets[directionIndex];
					for (int n = 0; n < numSquaresToEdge[squareIndex][directionIndex + 6]; n++) {
						int targetSquare = squareIndex + currentDirOffset * (n + 1);
						bishopMoves[squareIndex] |= 1ul << targetSquare;
					}
				}
				queenMoves[squareIndex] = rookMoves[squareIndex] | bishopMoves[squareIndex];
			}

            //This directionLookup section is not correct
			directionLookup = new int[255];
			for (int i = 0; i < 255; i++) {
				int offset = i - 127;
				int absOffset = Abs(offset);
				int absDir = 1;
				if (absOffset % 9 == 0) {
					absDir = 9;
				} else if (absOffset % 8 == 0) {
					absDir = 8;
				} else if (absOffset % 7 == 0) {
					absDir = 7;
				}

				directionLookup[i] = absDir * Sign(offset);
			}

			// Distance lookup 
			orthogonalDistance = new int[128, 128];
			kingDistance = new int[128, 128];
			centreManhattanDistance = new int[128];
			for (int squareA = 0; squareA < 128; squareA++) {
				Vector3Int coordA = BoardRepresentation.CoordFromIndex(squareA);
				int fileDstFromCentre = Max(1 - coordA.x, coordA.x - 2);
				int rankDstFromCentre = Max (3 - coordA.y, coordA.y - 4);
                int zDstFromCentre = Max(1 - coordA.z, coordA.z - 2);
                centreManhattanDistance[squareA] = fileDstFromCentre + rankDstFromCentre + zDstFromCentre;

				for (int squareB = 0; squareB < 128; squareB++) {
					Vector3Int coordB = BoardRepresentation.CoordFromIndex (squareB);
					int rankDistance = Abs(coordA.x - coordB.x);
					int fileDistance = Abs(coordA.y - coordB.y);
                    int zDistance = Abs(coordA.z - coordB.z);
                    orthogonalDistance[squareA, squareB] = fileDistance + rankDistance + zDistance;
					kingDistance[squareA, squareB] = Max(Max(fileDistance, rankDistance), zDistance); //used in psedolegalmovedgenerator -- unclear about the 3Dchane-over
				}
			}
		}
	}
}