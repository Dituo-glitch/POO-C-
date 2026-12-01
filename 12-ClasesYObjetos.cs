class Rectangulo (double ancho, double alto)
{
    public double Area() => ancho * alto;
    public double Perimetro()
    {
        return 2*(ancho * alto);
    }
}