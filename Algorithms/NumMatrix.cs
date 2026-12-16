namespace Algorithms;

public class NumMatrix
{
    private readonly int[][] _prefix;

    public NumMatrix(int[][] matrix)
    {
        _prefix = new int[matrix.Length][];

        for (int i = 0; i < matrix.Length; i++)
        {
            _prefix[i] = new int[matrix[i].Length];
            _prefix[i][0] = matrix[i][0];

            for (int j = 1;  j < matrix[i].Length; j++)
            {
                _prefix[i][j] = _prefix[i][j - 1] + matrix[i][j];
            }
        }
    }

    public int SumRegion(int row1, int col1, int row2, int col2)
    {
        var sum = 0;

        for (int i = row1; i <= row2; i++)
        {
            if (col1 == 0)  sum += _prefix[i][col2];
            else sum += _prefix[i][col2] - _prefix[i][col1 - 1];
        }

        return sum;
    }
}