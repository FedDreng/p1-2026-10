using System.Collections.Generic;
using UnityEngine;

public static class flags
{
    static HashSet<int> completed = new HashSet<int>();

    public static HashSet<int> Completed
    {
        get => completed;
        set => completed = value ?? new HashSet<int>(); 
    }

    public static void Complete(int level)
    {
        Completed.Add(level);
    }
    
    public static bool IsComplete(int level) => Completed.Contains(level);
    



}
