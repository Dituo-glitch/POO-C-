class Libro
{
    private string titulo;
    private string autor;
    private bool prestado;
    
    public Libro(string titulo, string autor)
    {
        this.titulo = titulo;
        this.autor = autor;
        this.prestado = true; 
    }
    
    public Libro(string titulo) : this(titulo, "Anonimo")
    {
    }
    
    public void Prestar()
    {
        prestado = true;
    }
    public string Descripcion()
    {
        return($"{titulo} - {autor} [{(prestado ? "prestado" : "disponible")}]");
    }
}