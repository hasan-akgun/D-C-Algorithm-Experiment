namespace src;

public class MatrixCreator
{
  public int slot_length {get; set;}
  public int[,] matrix {get; private set;}
  private List<int> discretized_day = new List<int>();
  private static readonly Lazy<MatrixCreator> _lazyInstance = new Lazy<MatrixCreator>(() => new MatrixCreator());
  public static MatrixCreator Instance
    {
        get
        {
            return _lazyInstance.Value;
        }
    }
  private MatrixCreator()
  {

  }

  private void discretizeDay()
  {
    int last_min = 24*60;
    for(int i = 0; i<=last_min; i += slot_length)
    {
      discretized_day.Add(i);
    }
  }

  public void createMatrix()
  {
    discretizeDay();
    var dock_creator = DocksCreator.Instance;
    var dock_dic = dock_creator.DocksDic;
    int length = discretized_day.Count;
    matrix = new int[dock_dic.Count, length-1];
    for(int x=1; x<length; x++)
    {
      int day_min1 = discretized_day[x-1];
      int day_min2 = discretized_day[x];
      int y = 0;
      foreach(var dock in dock_dic)
      {
        var arrival_times = dock.Value.arrival_times;
        var departure_times = dock.Value.departure_times;
        for(int j=0; j<arrival_times.Count; j++)
        {
          if(arrival_times[j] > day_min2 || departure_times[j] < day_min1)
          {
            matrix[y,x-1] = 0;
          }
          else
          {
            matrix[y,x-1] = 1;
            break;
          }

        }
        y++;
      }

    }
  }

  public void printMatrix()
  {
    Console.WriteLine("--- Dock/Time Interval Matrix ---");
    for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[i, j]);
            }
            Console.WriteLine(); // Satır bitince alt satıra geç
        }
  }

}