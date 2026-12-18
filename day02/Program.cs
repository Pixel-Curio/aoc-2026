Console.WriteLine("AoC Day 2A");

using var reader = new StreamReader("../inputs/2a.txt");

int rawValue;
int value;
int previousValue = 0;
int totalDistance = 0;

// roygbv
var waypoints = new Dictionary<char, int>
{
    ['r'] = 0,
    ['o'] = 1,
    ['y'] = 2,
    ['g'] = 3,
    ['b'] = 4,
    ['v'] = 5,
};

while((rawValue = reader.Read()) != -1){
    if (rawValue == 10) break;

    char character = (char)rawValue;
    
    value = waypoints[character];
    int adjValue = previousValue >= value ? value + 6 : value;
    
    totalDistance += adjValue - previousValue; 
    previousValue = value;
}

Console.WriteLine(totalDistance);
