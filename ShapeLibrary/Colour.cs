namespace ShapeLibrary;

public struct Colour
{
    public int Red { get; }
    public int Green { get; }
    public int Blue { get; }
    private static Random _random => new Random();

    public Colour(int red, int green, int blue)
    {
        if (red < 0 || red > 255)
        {
            throw new ArgumentOutOfRangeException("Red value must be between 0 and 255");
        }
        Red = red;

        if (green < 0 || green > 255)
        {
            throw new ArgumentOutOfRangeException("Green value must be between 0 and 255");
        }
        Green = green;

        if (blue < 0 || blue > 255)
        {
            throw new ArgumentOutOfRangeException("Blue value must be between 0 and 255");
        }
        Blue = blue;
    }

    private static int GetRandomValue()
    {
        return _random.Next(0, 255 + 1);
    }

    public static Colour GetRandomColour()
    {
        return new Colour(GetRandomValue(), GetRandomValue(), GetRandomValue());
    }

    public static Colour operator +(Colour c1, Colour c2)
    {
        int red = c1.Red + c2.Red;
        int green = c1.Green + c2.Green;
        int blue = c1.Blue + c2.Blue;

        if (red > 255)
        {
            red = 255;
        }
        if (green > 255)
        {
            green = 255;
        }
        if (blue > 255)
        {
            blue = 255;
        }

        return new Colour(red, green, blue);
    }

    public static Colour operator -(Colour c1, Colour c2)
    {
        int red = c1.Red - c2.Red;
        int green = c1.Green - c2.Green;
        int blue = c1.Blue - c2.Blue;

        if (red < 0)
        {
            red = 0;
        }
        if (green < 0)
        {
            green = 0;
        }
        if (blue < 0)
        {
            blue = 0;
        }

        return new Colour(red, green, blue);
    }

    public static Colour operator *(Colour c1, int scaler)
    {
        if (scaler < 0)
        {
            throw new ArgumentOutOfRangeException("Scaler cannot be negative");
        }

        int red = c1.Red * scaler;
        int green = c1.Green * scaler;
        int blue = c1.Blue * scaler;

        if (red > 255)
        {
            red = 255;
        }
        if (green > 255)
        {
            green = 255;
        }
        if (blue > 255)
        {
            blue = 255;
        }

        return new Colour(red, green, blue);
    }

    public static bool operator ==(Colour c1, Colour c2)
    {
        return (c1.Red == c2.Red) && (c1.Green == c2.Green) && (c1.Blue == c2.Blue);
    }

    public static bool operator !=(Colour c1, Colour c2)
    {
        return (c1.Red != c2.Red) && (c1.Green != c2.Green) && (c1.Blue != c2.Blue);
    }

    public override String ToString()
    {
        return $"rgb({Red}, {Green}, {Blue})";
    }
}
