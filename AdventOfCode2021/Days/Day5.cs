using AdventOfCode.Common.Interfaces;
namespace AdventOfCode2021.Days;

public class Day5:IDay
{
    public string Part1(string input)
    {
        // Getting the coordinates and the max size of the array
        List<int[,]> lineCoordinates = ParseInput(input);
        (int maxX, int maxY) maxXY = GetMaxXY(lineCoordinates);
        
        // Creating the map array
        int[,] mapOfLines = new int[maxXY.maxX + 1, maxXY.maxY + 1];

        // Iterating over the coordinates
        foreach (int[,] coordinateArray in lineCoordinates)
        {
            if (IsHorizontal(coordinateArray))
            {
                int x1 = coordinateArray[0, 0];
                int y1 = coordinateArray[0, 1];
                int x2 = coordinateArray[1, 0];
                int startX = Math.Min(x1, x2);
                int endX = Math.Max(x1, x2);

                for (int i = startX; i <= endX; i++)
                {
                    mapOfLines[i, y1]++;
                }
            }
            else if (IsVertical(coordinateArray))
            {
                int x1 = coordinateArray[0, 0];
                int y1 = coordinateArray[0, 1];
                int y2 = coordinateArray[1, 1];
                int startY = Math.Min(y1, y2);
                int endY = Math.Max(y1, y2);

                for (int i = startY; i <= endY; i++)
                {
                    mapOfLines[x1, i]++;
                }
            }
        }
        
        int overlapCount = 0;

        foreach (int value in mapOfLines)
        {
            if (value >= 2)
            {
                overlapCount++;
            }
        }

        return overlapCount.ToString();
        
        //return $"{maxXY.maxX},{maxXY.maxY} and {mapOfLines[988,989]}";
    }

    public string Part2(string input)
    {
        // Getting the coordinates and the max size of the array
        List<int[,]> lineCoordinates = ParseInput(input);
        (int maxX, int maxY) maxXY = GetMaxXY(lineCoordinates);
        
        // Creating the map array
        int[,] mapOfLines = new int[maxXY.maxX + 1, maxXY.maxY + 1];

        // Iterating over the coordinates
        foreach (int[,] coordinateArray in lineCoordinates)
        {
            int startX = coordinateArray[0, 0];
            int startY = coordinateArray[0, 1];
            int endX = coordinateArray[1, 0];
            int endY = coordinateArray[1, 1];
            int horizontalDirection = Math.Sign(endX - startX);
            int verticalDirection = Math.Sign(endY - startY);
            
            // Various cases
            // Moving horizontally
            if (verticalDirection == 0)
            {
                int xStart = Math.Min(startX, endX);
                int xEnd = Math.Max(startX, endX);
                for (int i = xStart; i <= xEnd; i++)
                {
                    mapOfLines[i, startY]++;
                }
            }
            // Moving vertically
            else if (horizontalDirection == 0)
            {
                int yStart = Math.Min(startY, endY);
                int yEnd = Math.Max(startY, endY);
                for (int i = yStart; i <= yEnd; i++)
                {
                    mapOfLines[startY, i]++;
                }
            }
        }

        return "Test";
    }

    public List<int[,]> ParseInput(string input)
    {
        string[] linesInFile = File.ReadAllLines(input);
        List<int[,]> lineCoordinates = new List<int[,]>();
        foreach (string line in linesInFile)
        {
            string[] coordinates = line.Split(" -> ");
            string[] startCoordinate = coordinates[0].Split(",");
            string[] endCoordinate = coordinates[1].Split(",");
            int x1 = int.Parse(startCoordinate[0]);
            int y1 = int.Parse(startCoordinate[1]);
            int x2 = int.Parse(endCoordinate[0]);
            int y2 = int.Parse(endCoordinate[1]);
            int[,] intCoordinates = {{x1, y1}, {x2, y2}};
            lineCoordinates.Add(intCoordinates);
        }
        
        return lineCoordinates;
    }

    public (int maxX, int maxY) GetMaxXY(List<int[,]> lineCoordinates)
    {
        int maxX = 0;
        int maxY = 0;

        foreach (int[,] coordinateArray in lineCoordinates)
        {
            if(coordinateArray[0,0] > maxX){maxX = coordinateArray[0,0];}
            if(coordinateArray[1,0] > maxX){maxX = coordinateArray[1,0];}
            if(coordinateArray[0,1] > maxY){maxY = coordinateArray[0,1];}
            if(coordinateArray[1,1] > maxY){maxY = coordinateArray[1,1];}
        }
        
        return (maxX, maxY);
    }

    public bool IsHorizontal(int[,] lineCoordinates)
    {
        return lineCoordinates[0, 1] == lineCoordinates[1, 1];
    }

    public bool IsVertical(int[,] lineCoordinates)
    {
        return lineCoordinates[0, 0] == lineCoordinates[1, 0];
    }
    
}