namespace src;

public class SequantialMethod : AlgorithmMethods
{
  public SequantialMethod(int[,] matrix) : base(matrix)
  {
  }

  public override void solve()
  {
    int count = 0;
    int best_count = 0;
    this.best_row_index.Clear();
    for (int i = 0; i < matrix.GetLength(0); i++)
    { 
      for (int j = 0; j < matrix.GetLength(1); j++) 
      { 
        if(matrix[i, j] == 1)
        {
          count++;
        }
      }
      if(count > best_count)
      {
        best_count = count;
        this.best_row_index.Clear();
        this.best_row_index.Add(i);
      }
      else if (count == best_count)
      {
        this.best_row_index.Add(i);
      }
      count = 0; 
    }  
    this.best_count = best_count;
  }
}