using AdventOfCode.Common.DataReaders;
using AdventOfCode.Common.Interfaces;

namespace AdventOfCode2026.Days;

public class Day1:IDay
{
    public string Part1(string input)
    {
        // Initialising the lists
        List<int> rawListofInputs = TextFileToListOfInts.ReturnListOfIntsFromTextFile(input);
        List<int> distinctInputs = rawListofInputs.Distinct().ToList();
        
        // Initialising the totals dictionary
        Dictionary<int, int> runningTotalDictionary = new Dictionary<int, int>();
        foreach (int i in distinctInputs)
        {
            runningTotalDictionary.Add(i, 0);
        }

        // Iterating over the raw list and updating the running totals
        foreach (int i in rawListofInputs)
        {
            runningTotalDictionary[i]++;
        }

        // Sorting the dictionary and getting the top three values
        var topThree = runningTotalDictionary
            .OrderByDescending(x => x.Value)
            .Take(3)
            .ToList();
        
        int result = topThree.Aggregate(1, (total, item) => total * item.Key);
        
        return result.ToString();

    }

    public string Part2(string input)
    {
        // Initialising the lists
        List<int> rawListofInputs = TextFileToListOfInts.ReturnListOfIntsFromTextFile(input);
        List<int> distinctInputs = rawListofInputs.Distinct().ToList();
        
        // Initialising the totals dictionary
        Dictionary<int, int> runningTotalDictionary = new Dictionary<int, int>();
        foreach (int i in distinctInputs)
        {
            runningTotalDictionary.Add(i, 0);
        }

        // Iterating over the raw list and updating the running totals
        foreach (int i in rawListofInputs)
        {
            runningTotalDictionary[i]++;
        }

        // Sorting the dictionary and getting the top three values
        var topThree = runningTotalDictionary
            .OrderBy(x => x.Value)
            .Take(3)
            .ToList();
        
        int result = topThree.Aggregate(1, (total, item) => total * item.Key);
        
        return result.ToString();
    }
}