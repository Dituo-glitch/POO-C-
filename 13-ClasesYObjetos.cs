class Punto(int x, int y)
{
    public int X = x;
    public int y = y;

    public Punto Clonar()
    {
        return new Punto(X, y);
    }
}
