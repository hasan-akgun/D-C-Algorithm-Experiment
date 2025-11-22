namespace src;

public class Dock
{
  private string dock_id;
  public List<int> arrival_times { get; private set;}
  public List<int> departure_times { get; private set;}
  public Dock(String dock_id)
  {
    this.dock_id = dock_id;
    this.arrival_times = new List<int>();
    this.departure_times = new List<int>();
  }

  public void addArrivalTime(int arrivalTime)
  {
    this.arrival_times.Add(arrivalTime);
  }

  public void addDeperatureTime(int departureTime)
  {
    this.departure_times.Add(departureTime);
  }
}
