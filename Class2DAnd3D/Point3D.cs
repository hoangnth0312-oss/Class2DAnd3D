namespace Class2DAnd3D;

public class Point3D : Point2D
{
    // Thuộc tính riêng của Point3D
    private float _z = 0.0f;

    // Các hàm khởi tạo (Constructors)
    // Gọi constructor của lớp cha bằng từ khóa 'base'
    public Point3D(float x, float y, float z) : base(x, y)
    {
        this._z = z;
    }

    // Lưu ý: Trong sơ đồ ghi Point3D(float x, float y) nhưng thường lớp 3D cần nhận cả z. 
    // Dưới đây triển khai chính xác theo đúng tên hàm trong sơ đồ:
    public Point3D(float x, float y) : base(x, y)
    {
        // _z giữ nguyên mặc định là 0.0f
    }

    public Point3D() : base()
    {
        // Khởi tạo mặc định x=0, y=0, z=0
    }

    // Các phương thức Get/Set cho thuộc tính z
    public float GetZ()
    {
        return this._z;
    }

    public void SetZ(float z)
    {
        this._z = z;
    }

    // Thay đổi cả 3 tọa độ (Sử dụng hàm SetXY của lớp cha và cập nhật z)
    public void SetXYZ(float x, float y, float z)
    {
        base.SetXY(x, y);
        this._z = z;
    }

    // Trả về một mảng gồm 3 phần tử {x, y, z}
    public float[] GetXYZ()
    {
        return new float[] { base.GetX(), base.GetY(), this._z };
    }

    // Ghi đè phương thức ToString để trả về chuỗi "(x,y,z)"
    public override string ToString()
    {
        return $"({base.GetX()},{base.GetY()},{this._z})";
    }
}