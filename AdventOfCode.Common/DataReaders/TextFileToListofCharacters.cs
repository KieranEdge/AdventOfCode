namespace AdventOfCode.Common.DataReaders;

public class TextFileToListofCharacters
{
    public static List<char> ReturnListOfCharsFromTextFileString(string path)
    {
        string allText = File.ReadAllText(path);
        List<char> charactersList = allText.ToCharArray().ToList();
        return charactersList;
    }
}