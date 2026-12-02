using AdventOfCode.Common.Interfaces;
using AdventOfCode.Common.DataReaders;

namespace AdventOfCode2026.Days;

public class Day2:IDay
{
    public string Part1(string input)
    {
        List<char> charactersList = TextFileToListofCharacters.ReturnListOfCharsFromTextFileString(input);
        Dictionary<char, int> sequence = new Dictionary<char, int>()
        {
            { 'r', 0 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },
        };

        // Initialising the first jump
        int distanceTravelled = sequence[charactersList[0]] + sequence['r'];

        // Iterating over the rest of the jumps for the next ones
        for (int i = 0; i < charactersList.Count - 1; i++)
        {
            char start =  charactersList[i];
            char end = charactersList[i + 1];
            if (sequence[start] < sequence[end])
            {
                distanceTravelled += sequence[end] - sequence[start];
            }
            else
            {
                distanceTravelled += 6 - sequence[start] + sequence[end];
            }
        }
        
        return distanceTravelled.ToString();
    }

    public string Part2(string input)
    {
        throw new NotImplementedException();
    }
}