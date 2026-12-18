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
    ['o'] = 0,
    ['y'] = 0,
    ['g'] = 0,
    ['b'] = 0,
    ['v'] = 0,
};

// rCount*6, +5, (vCount-1)*6, +5, (bCount-1)*6, +5, (gCount-1)*6, +5, (yCount-1)*6, +5, (oCount-1)*6
while((rawValue = reader.Read()) != -1){
    if (rawValue == 10) break;

    waypoints[(char)rawValue]++;
}

//18 + 5 + 12 + 5 + 12 + 5

Console.WriteLine($"r:{waypoints['r']} o:{waypoints['o']} y:{waypoints['y']} g:{waypoints['g']} b:{waypoints['b']} v:{waypoints['v']}");

var total = waypoints['r']*6 + (waypoints['v']-1)*6 + (waypoints['g']-1)*6 + (waypoints['y']-1)*6 + (waypoints['y']-1)*6 + (waypoints['o']-1)*6 + 16;

Console.WriteLine(total);
return;

// A Program
while((rawValue = reader.Read()) != -1){
    if (rawValue == 10) break;

    char character = (char)rawValue;
    
    value = waypoints[character];
    int adjValue = previousValue >= value ? value + 6 : value;
    
    totalDistance += adjValue - previousValue; 
    previousValue = value;
}

Console.WriteLine(totalDistance);
