namespace Class2DAnd3D;

public class Point2D
{
    public float x = 0.0f;
    public float y  = 0.0f;

    public Point2D(float x, float y)
    {
        this.x = x;
        this.y = y;
    }
    
    public Point2D()
    {
        // Giá trị mặc định đã được khởi tạo ở trên (0.0f)
    }

    public float GetX()
    {
        return this.x;
    }

    public void SetX(float x)
    {
        this.x = x;
    }
    public float GetY()
    {
        return this.y;  
    }

    public void SetY(float y)
    {
        this.y = y;
    }

    public void SetXY(float x, float y)
    {
        this.x = x;
        this.y = y;
    }

    public float[] GetXY()
    {
        return new float[] { this.x, this.y };
    }
    public override string ToString()
    {
        return $"({this.x},{this.y})";
    }
}