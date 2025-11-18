using System.Xml.Serialization;

public abstract class Cuentas {
    public int NumeroCuenta { get; set; }
    public string Propietario{ get; set; }
    public double Saldo { get; set; }
    public Cuentas(int numerocuenta, string propietario, double saldo)
    {
        NumeroCuenta = numerocuenta;
        Propietario = propietario;
        Saldo = saldo;

    }

    public abstract void Retirar(double monto);

    public void Depositar(double monto)
    {
        if (monto <= 0)
        {
            Console.WriteLine("El monto a depositar debe ser positivo");
            return;

        }
        else {
            Saldo += monto;
            Console.WriteLine("Deposito realizado con exito");
        }
    }

    public void ConsultarS(Cuentas cuenta) {
        Console.Clear();
        Console.WriteLine("===== Saldo Disponible =====");
        Console.WriteLine($"N° de cuenta: {cuenta.NumeroCuenta}\nTitular:{cuenta.Propietario}\nTipo de cuenta: {cuenta.GetType().Name}\nSaldo: {cuenta.Saldo}");
        Console.WriteLine("============================");

    }
}

class CuentaAhorro : Cuentas {

    private const int limiteretiro = 1;
    private int retiros;

    public CuentaAhorro(int numerocuenta, string propietario, double saldo) : base(numerocuenta, propietario, saldo)
    {
    }
    
    public override void Retirar(double monto)
    {
        if (monto <= 0)
        {

            Console.WriteLine("El monto a retirar debe ser mayor a 0");
            return;
        }
        else if (retiros >= limiteretiro)
        {

            Console.WriteLine("Ha alcanzado el limite de retiros, Intentelo en otro momento");
            return;

        }
        else if (Saldo < monto)
        {
            Console.WriteLine("El monto a retirar no esta disponible. ");
            return;
        }
        else { 
            Saldo-= monto;
            retiros++;
            Console.WriteLine($"Retiro realizado con exito");
            Console.WriteLine($"Limite de retiros actual {limiteretiro - retiros}");
        }
    }
}

class CuentaCorriente : Cuentas
{

    public CuentaCorriente(int numerocuenta, string propietario, double saldo) : base(numerocuenta, propietario, saldo)
    {
    }

    public override void Retirar(double monto)
    {
        if (monto == 0)
        {
            Console.WriteLine("El monto a retirar debe ser mayor a 0");
            return;
        }
        Saldo-= monto;

            Console.WriteLine($"Retiro realizado con exito, su saldo actual es de {Saldo}");

    }

}

class Banco
{ 
private List<Cuentas> Cuentas = new List<Cuentas>();


    public Banco() {
        Cuentas.Add(new CuentaAhorro(7898,"Juan Carlos",200000));
        Cuentas.Add(new CuentaCorriente( 1234, "Jose", 50000));
    }

    public Cuentas Buscar(int numero)
    {
        Cuentas cuenta = Cuentas.FirstOrDefault(c => c.NumeroCuenta == numero);
        return cuenta;
        
    }

    public void Agregar() {
        Console.Clear();
        Console.WriteLine("Ingrese el nombre del Titular");
        string nombre = Console.ReadLine();
        Random rnd = new Random();
        int numero = rnd.Next(1000,9999);
        double saldo = 0;
        Console.WriteLine("Que tipo de cuenta desea ingresar");
        Console.WriteLine("1.Cuenta de Ahorro\t 2.Cuenta Corriente");
        string tipo= Console.ReadLine();
        switch (tipo)
        {
            case "1":
                Cuentas.Add(new CuentaAhorro(numero,nombre,saldo));
                Console.WriteLine($"Su numero de cuenta es {numero}");
                break;
            case "2":
                Cuentas.Add(new CuentaCorriente(numero, nombre, saldo));
                Console.WriteLine($"Su numero de cuenta es {numero}");
                break;
            default:
                Console.WriteLine("Opcion invalida, vuelva a intentarlo");
                Console.ReadKey();
                break;

        }
        


    }

    public void Listar() {
        Console.Clear();
        Console.WriteLine("=====Cuentas Registradas=====");
        foreach (var C in Cuentas)
        {
            Console.WriteLine($"{C.NumeroCuenta}\t\t{C.Propietario}\t\t{C.GetType().Name}\t\t{C.Saldo}");
        }
        Console.WriteLine("=============================");

    }

    public void Transaccion(string solicitud) 
    {
        Console.Clear();
        Console.WriteLine("Ingrese el numero de cuenta");
        int numcuent = int.Parse(Console.ReadLine());
        Cuentas cuenta = Buscar(numcuent);

        if (cuenta==null) 
        { 
            Console.WriteLine("No se ha hallado la cuenta especificada");
            return;
        }

        if (solicitud == "2")
        {
            Console.WriteLine("Ingrese el monto a depositar");
            double monto = double.Parse(Console.ReadLine());
            cuenta.Depositar(monto);
        } else if (solicitud =="3") 
        {
            Console.WriteLine("Ingrese el monto a retirar");
            double monto = double.Parse(Console.ReadLine());
            cuenta.Retirar(monto);
        }
        else if (solicitud == "4")
        {
            cuenta.ConsultarS(cuenta);
        }


    }

    public void Menu() 
    {
        string solicitud;
        do
        {
            Console.WriteLine(@"=====Seleccione la operacion a realizar=====
1. Listar cuentas
2. Depositar
3. Retirar
4. Consultar Saldo
5. Inscribir cuenta
6.Salir
=======================");
            Console.WriteLine("Seleccione una opcion");
            solicitud = Console.ReadLine();

            switch (solicitud)
            {
                case "1":
                    Listar();
                    break;
                case "2":
                    Transaccion(solicitud);
                    break;
                case "3":
                    Transaccion(solicitud);
                    break;
                case "4":
                    Transaccion(solicitud);
                    break;
                case "5":
                    Agregar();
                    break;
                case "6":
                    Environment.Exit(0);
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Opcion invalida, vuelva a intentarlo");
                    break;
            }

        }
        while (solicitud != "6");

    }
    
    static void Main(string[] args)
    {
        Banco menu = new Banco();
        menu.Menu();

    }
}