List<string> tasks = new List<string>();
while (true)
{
  Console.WriteLine("1. Add Task\n2. View Tasks\n3. Remove Task\n4. Exit");
  Console.WriteLine("Choose an option : ");
  int choice = Convert.ToInt32(Console.ReadLine());
  switch (choice)
  {
    case 1:
      Console.WriteLine("Enter The Task : ");
      string task = Console.ReadLine();
      tasks.Add(task);
      break;
    case 2:
      if (tasks.Count > 0)
      {
        for (int i = 0; i < tasks.Count; i++)
        {
          Console.WriteLine($"{i + 1}. {tasks[i]}");
        }
      }
      else
      {
        Console.WriteLine("The list doesn't contain any tasks.");     
      }
      break;
    case 3:
      if (tasks.Count > 0)
      {
        Console.WriteLine("Give the Task Number: ");
        int index = Convert.ToInt32(Console.ReadLine());
        tasks.RemoveAt(index - 1);
      }
      else
      {
        Console.WriteLine("Add something First");       
      }
      break;
    case 4:
      break;
  }
  if (choice == 4)
    {
    break;
    }    
}

