namespace Proj_OOD;

public class Directions
{
    public int DirRow { get; }
    public int DirCol { get; }

    private Directions(int dRow, int dCol)
    {
        DirRow = dRow;
        DirCol = dCol;
    }

    public static readonly Directions Up = new Directions(-1,  0);
    public static readonly Directions Down = new Directions(+1,  0);
    public static readonly Directions Left = new Directions( 0, -1);
    public static readonly Directions Right = new Directions( 0, +1);
}