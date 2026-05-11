using System;

internal sealed class Triangle
{
    private double _a;
    private double _b;
    private double _c;

    public Triangle()
        : this(1.0, 1.0, 1.0)
    {
    }

    public Triangle(double sideA, double sideB, double sideC)
    {
        SetSides(sideA, sideB, sideC);
    }

    public Triangle(Triangle other)
    {
        if (other == null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        _a = other._a;
        _b = other._b;
        _c = other._c;
    }

    public double A
    {
        get { return _a; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Сторона должна быть положительной.");
            }
            _a = value;
        }
    }

    public double B
    {
        get { return _b; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Сторона должна быть положительной.");
            }
            _b = value;
        }
    }

    public double C
    {
        get { return _c; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Сторона должна быть положительной.");
            }
            _c = value;
        }
    }

    public void SetSides(double sideA, double sideB, double sideC)
    {
        if (sideA <= 0 || sideB <= 0 || sideC <= 0)
        {
            throw new ArgumentException("Все стороны должны быть положительными числами.");
        }

        _a = sideA;
        _b = sideB;
        _c = sideC;
    }

    public bool Exists()
    {
        return (_a + _b > _c) && (_a + _c > _b) && (_b + _c > _a);
    }

    private double CalculateArea()
    {
        if (!Exists())
        {
            return 0.0;
        }

        double p = (_a + _b + _c) / 2.0;
        return Math.Sqrt(p * (p - _a) * (p - _b) * (p - _c));
    }

    public override string ToString()
    {
        return "Треугольник: a=" + _a + ", b=" + _b + ", c=" + _c + ", существует=" + Exists();
    }

    public static double operator -(Triangle t)
    {
        if (t == null)
        {
            return 0.0;
        }
        return t.CalculateArea();
    }

    public static implicit operator double(Triangle t)
    {
        if (t == null)
        {
            return 0.0;
        }
        return t._a + t._b + t._c;
    }

    public static explicit operator bool(Triangle t)
    {
        if (t == null)
        {
            return false;
        }
        return t.Exists();
    }

    public static bool operator <(Triangle t1, Triangle t2)
    {
        if (t1 == null || t2 == null)
        {
            throw new ArgumentNullException();
        }
        return t1.CalculateArea() < t2.CalculateArea();
    }

    public static bool operator >(Triangle t1, Triangle t2)
    {
        if (t1 == null || t2 == null)
        {
            throw new ArgumentNullException();
        }
        return t1.CalculateArea() > t2.CalculateArea();
    }
}