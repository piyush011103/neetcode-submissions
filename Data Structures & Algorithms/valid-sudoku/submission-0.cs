public class Solution {
    public bool IsValidSudoku(char[][] board) {
        HashSet<char>[] rows = new HashSet<char>[9];
        HashSet<char>[] cols = new HashSet<char>[9];
        HashSet<char>[] squares = new HashSet<char>[9];

        for (int i = 0; i < 9; i++) {
            rows[i] = new HashSet<char>();
            cols[i] = new HashSet<char>();
            squares[i] = new HashSet<char>();
        }

        for(int i = 0; i < 9; i++){
            for(int j = 0; j < 9; j++){
                if(board[i][j] == '.') continue;
                int boxIndex = (i / 3) * 3 + (j / 3);

                if (rows[i].Contains(board[i][j]) || 
                cols[j].Contains(board[i][j]) || 
                squares[boxIndex].Contains(board[i][j])) {
                    return false;
                }

                rows[i].Add(board[i][j]);
                cols[j].Add(board[i][j]);
                squares[boxIndex].Add(board[i][j]);
            }
        }return true;
    }
}
