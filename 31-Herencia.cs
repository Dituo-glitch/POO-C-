class Vehiculo(string placa)
{
    protected string Placa {get;} = placa;
    public string Descubrir() => $"Vehiculo {placa} con";
}

class Auto(string placa, int puertas) : Vehiculo(placa)
{
    public int Puertas {get;} = puertas;
    public string Detalle(){
        return $"{Descubrir()} {Puertas} puertas";
    }
}
class Moto(string placa, int ruedas) : Vehiculo(placa)
{
    public int Ruedas {get;} = ruedas;

    public string Detalle(){
        return $"{Descubrir()} {Ruedas} ruedas";
    }
}
