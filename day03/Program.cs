Console.WriteLine("=================");
Console.WriteLine(" AoC 2026 Day 3A ");

//Assumption: input has same number of x,y

const int NewLine = 10;
const int EoF = -1;
const int Ground = 46;
const int Tree = 35;

int value;
int size = 0;
int squareCount = 0;

//Read the input into an x,y grid
using var reader = new StreamReader("../inputs/3a.txt");

//First grab map dimensions
while((value = reader.Read()) != NewLine) size++;

Console.WriteLine($"Grid size: {size}");

//Create our map array
int[,] map = new int[size, size];

//Reset our reader
reader.BaseStream.Seek(0, SeekOrigin.Begin);
reader.DiscardBufferedData();

//Fill our map
int x = 0;
int y = 0;
while((value = reader.Read()) != EoF){
    if (value == NewLine){
        y++;
        x=0;
        continue;
    }
    map[x,y]=value;
    // Console.WriteLine($"{x},{y}={(value==Tree ? "tree" : "ground")}");
    x++;
}

//Outside loop for finding and defining "roots"
for(int rootY = 0; rootY<size; rootY++){
    for(int rootX = 0; rootX<size; rootX++){
        if(map[rootX,rootY] == Ground) continue;

        //Found root
        Console.WriteLine($"Found new root at: {rootX}:{rootY}");

        //Starting at rootX, search along x-axis until finding the next tree
        for(int nextTreeX = (rootX+1); nextTreeX<size; nextTreeX++){
            if(map[nextTreeX,rootY] == Ground) continue;

            //Determine distance between root and next
            int distance = nextTreeX-rootX;

            //Check that distance wouldn't put us out of range
            if(rootY+distance>=size) continue;

            //Check the matching square positions
            if(map[rootX,rootY+distance]==Tree && map[nextTreeX,rootY+distance]==Tree){
                squareCount++;
                Console.WriteLine($"Found a square! Count:{squareCount}");
            }
        }
    }
}

Console.WriteLine($"Total Squares Found: {squareCount}");

//For each # (called root), move along x-axis until hitting the next #, check if 2 more hashes exist at it's corners (positive only, no looping)
//If it does, add it to the count of squares
//Continue all the way through x axis for the root #
//When reaching the end of the x axis, increase the root # to the next # and repeat the cycle
//When there are no more # in the x-axis, increase y-axis by one
