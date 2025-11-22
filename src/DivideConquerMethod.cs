namespace src;

public class DivideConquerMethod : AlgorithmMethods
{
  public DivideConquerMethod(int[,] matrix) : base(matrix)
  {
  }
  public override void solve()
  {
    int row_length = matrix.GetLength(0);
    int col_length = matrix.GetLength(1);
    int[] total_vector = computeRowTotal(matrix, 0, col_length-1);
    (int best_count, List<int> best_rows) = findMax(total_vector, 0, row_length-1);
    this.best_count = best_count;
    this.best_row_index = best_rows;
  }
  private int[] computeRowTotal(int[,] matrix, int left_column, int right_column)
  {
    int length = matrix.GetLength(0);
    if(left_column == right_column)
    {
      int[] vector = new int[length];
      for(int i=0; i<length; i++)
      {
        vector[i] = matrix[i, left_column];
      }
      return vector;
    }
    int mid_column = (right_column + left_column) / 2;
    int[] left_total = computeRowTotal(matrix, left_column, mid_column);
    int[] right_total = computeRowTotal(matrix, mid_column+1, right_column);

    int[] total_vector = new int[length];
    for(int i=0; i<length; i++)
    {
      total_vector[i] = left_total[i] + right_total[i];
    }
    return total_vector;
  }
  private (int, List<int>) findMax(int[] total_vector, int row_top, int row_bottom)
  {
    if(row_bottom == row_top)
    {
      return (total_vector[row_bottom], new List<int> { row_bottom });
    }
    int mid_row = (row_top + row_bottom) / 2;
    (int total_1, List<int> indices_1) = findMax(total_vector, row_top, mid_row);
    (int total_2, List<int> indices_2) = findMax(total_vector, mid_row+1, row_bottom);

    if(total_1 > total_2)
      return (total_1, indices_1);
    if(total_2 > total_1)
      return (total_2, indices_2);
    
    indices_1.AddRange(indices_2);
    return (total_1, indices_1);
  }
}