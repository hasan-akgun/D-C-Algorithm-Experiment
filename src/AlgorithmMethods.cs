namespace src;
public abstract class AlgorithmMethods
{
  public List<int> best_row_index {get; protected set;}
  public int best_count {get; protected set;}
  protected readonly int[,] matrix;

  protected AlgorithmMethods(int[,] matrix)
  {
    this.matrix = matrix;
    this.best_row_index = new List<int>();
  }

  public abstract void solve();
}