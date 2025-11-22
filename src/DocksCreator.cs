using System;
using System.IO;

namespace src;

public class DocksCreator
{
  private string file_path = "data/dock_logs.csv";
  public Dictionary<string, Dock> DocksDic {get; private set;}
  private int choosen_day = 1;
  private static readonly Lazy<DocksCreator> _lazyInstance = new Lazy<DocksCreator>(() => new DocksCreator());

public static DocksCreator Instance
    {
        get
        {
            return _lazyInstance.Value;
        }
    }
  private DocksCreator()
  {
    this.DocksDic = new Dictionary<string, Dock>();
     parseFile();
  }

  private void parseFile()
  {
    try
        {
            using (var reader = new StreamReader(file_path))
            {
                if (!reader.EndOfStream)
                {
                    reader.ReadLine(); 
                }
                string line;
                chooseDay();
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue; 
                    }
                    
                    string[] data = line.Split(',');

                    try
                    {
                        string date_time = data[0];
                        string dock_id = data[1];
                        string arrival_time = data[5];
                        string departure_time = data[6];
                        int day = splitDay(date_time);
                        int arr_min = calculateMinute(arrival_time);
                        int dep_min = calculateMinute(departure_time);
                        if(day == choosen_day)
                        {
                          proccessLog(dock_id, arr_min, dep_min);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: '{line}' line couldnt proccessed. {ex.Message}");
                    }
                }
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Error: CSV file couldnt found!");
        }
  }

  private void proccessLog(string dock_id, int arr_min, int dep_min)
  {
    Dock dockInstance;
    if(!DocksDic.ContainsKey(dock_id))
    {
      dockInstance = new Dock(dock_id);
      DocksDic.Add(dock_id, dockInstance);
    }
    else
    {
      dockInstance = DocksDic[dock_id];
    }
    dockInstance.addArrivalTime(arr_min);
    dockInstance.addDeperatureTime(dep_min);
  }

  private int calculateMinute(string date_time)
  {
    string[] time_splitted = date_time.Split(" ");
    string[] hour_min = time_splitted[1].Split(":");
    int hour = int.Parse(hour_min[0]);
    int min = int.Parse(hour_min[1]);
    return hour * 60 + min;
  }

  private int splitDay(string date_time)
  {
    string[] time_splitted = date_time.Split("-");
    return int.Parse(time_splitted[2]);
  }

  private void chooseDay()
  {
    Console.Write("Choose a day of the month: ");
    choosen_day = int.Parse(Console.ReadLine());
  }
}
