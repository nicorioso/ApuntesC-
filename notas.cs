

//Notas curso C#

//Comentario en una linea
/*Comentario en varias lineas
Comentario en varias lineas*/

var variable = 50; //puede resivir cualquier tipo de dato
string nombre = "Nicolas";
int edad = 20;
bool estado = true;
float precio = 0.0f;
decimal precio2 = 0.0m;
double precio3 = 0.0;

const double pi = 3.1416; //constante, no se puede modificar

//casting implicito
int valor = 200;
double total = valor; //se convierte automaticamente a double

//casting explicito
double precioProducto = 99.99;
int precioEntero = (int)precioProducto; //se convierte a entero, se pierde la parte decimal

string palabra = "1234567";
int numero = Convert.ToInt32(palabra); //convierte la cadena a entero

string textoDecimal = "3.14";
double numeroDecimal = Convert.ToDouble(textoDecimal); //convierte la cadena a double

//Operadores aritmetrios

int n1 = 10, n2 = 20, n3 = 30;

//suma
int total1 = n1 + n2;

//resta
int total2 = n3 - n2;

//multiplicacion
int total3 = n3 * n2;

//divicion
int total4 = n3 / n1;

//Concatenacion de cadenas
Console.WriteLine("Nombre de usuario: " + nombre);
Console.WriteLine($"Edad del usuario: {edad} \nestado: {estado}");

//Operadores de incremento y decremento

int numero1 = 5;
Console.WriteLine("Valor inicial: " + numero1);

numero1++; //incremento, numero1 ahora es 6
Console.WriteLine("Después del incremento: " + numero1);

numero1--; //decremento, numero1 ahora es 5
Console.WriteLine("Después del decremento: " + numero1);

//Post incremento
int numero2 = numero1++; //numero2 toma el valor de numero1 (5) y luego numero1 se incrementa a 6
Console.WriteLine(numero2); //imprime 5

//Pre incremento
int numero3 = ++numero1; //numero1 se incrementa a 7 y luego numero3 toma ese valor
Console.WriteLine(numero3); //imprime 7

//nota, tambien funciona con el decremento, por ejemplo: int numero4 = numero1--; o int numero5 = --numero1;

//Operadores de comparacion
int a = 10, b = 20;
bool resultado;

//Mayor que
resultado = (a > b) ? true : false;
Console.WriteLine(resultado);

//Menor que
resultado = (a < b) ? true : false;
Console.WriteLine(resultado);

//Igual que
resultado = (a == b) ? true : false;
Console.WriteLine(resultado);

//Mayor o igual que
resultado = (a >= b) ? true : false;
Console.WriteLine(resultado);

//Menor o igual que
resultado = (a <= b) ? true : false;
Console.WriteLine(resultado);

//Diferente que
resultado = (a != b) ? true : false;
Console.WriteLine(resultado);

//Operadores logicos
int c = 10, d = 20, e = 15;
bool res;

//Operadr AND (&&)
res = (c < d) && (e > c); //true && true = true
Console.WriteLine(res);

//Operador OR (||)
res = (c > d) || (e > c); //false || true = true
Console.WriteLine(res);

//Operador NOT (!)
res = !(c < d); //!(true) = false
Console.WriteLine(res);

//Condicionales if, else if, else
Console.WriteLine("Condicionales if, else if, else");
Console.WriteLine("Ingrese su calificacion:");
double nota = 3.5;

if (nota >= 4.5)
{
    Console.WriteLine($"Gano el examen con honores, sacaste: {nota}");
}
else if (nota >= 3.5 && nota < 4.5)
{
    Console.WriteLine($"Gano el examen, sacaste: {nota}");
}
else
{
    Console.WriteLine($"Perdio el examen, sacaste: {nota}");
}

//Condicionales Switch/case
//Dias de la semana
Console.WriteLine("Dias de la semana");
Console.Write("Digite un numero del 1 al 7: ");
int dia = 3;

switch (dia)
{
    case 1:
        Console.WriteLine("lunes");
        break;
    case 2:
        Console.WriteLine("Martes");
        break;
    case 3:
        Console.WriteLine("Miercoles");
        break;
    case 4:
        Console.WriteLine("jueves");
        break;
    case 5:
        Console.WriteLine("Viernes");
        break;
}
//Condicional switch case con expresiones
int nota2 = 78;
string resultado2 = nota2 switch
{
    >= 75 => "Pasaste el examen",
    >= 50 and <= 74 => "Repetir examen",
    _ => "Reprobaste el examen"
};
Console.WriteLine($"{resultado2}");

//Bucles

Console.WriteLine("Bucles");

//Bucle while 
int num = 1;
int v = 7;
Console.WriteLine($"Tabla del {v} con bucle while");

while (num <= 10)
{
    Console.WriteLine($"{v} x {num} = {v * num}");
    num++;
}

//Bucle For
Console.WriteLine($"Tabla del {v} con bucle for");
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{v} x {i} = {v * i}");
}

//BREAK y CONTINUE

Console.WriteLine("BREAK y CONTINUE");

Console.WriteLine("Ejemplo de break");
for (int i = 1; i <= 3; i++)
{
    if (i == 2)
    {
        break;
    }
    Console.WriteLine($"vuelta {i}");
}

Console.WriteLine("Ejemplo de continue");
int f = 0;
while (f < 10)
{
    Console.WriteLine($"vuelta {f}");
    if (f == 5)
    {
        f++;
        continue; //salta el resto del codigo y vuelve al inicio del bucle
    }
    f++;
}

//Clase Math
int x = 4;
Console.WriteLine("Clase Math");
//potenciacion
Console.WriteLine("Potenciacion: " + Math.Pow(x, 2));
//Raiz cuadrada
Console.WriteLine("Raiz cuadrada: " + Math.Sqrt(x));
//Valor absoluto
Console.WriteLine("Valor absoluto: " + Math.Abs(-x));
//Redondeo
double nu2 = 50.53;
Console.WriteLine("Redondeo acia arriva: " + Math.Ceiling(nu2));
Console.WriteLine("Redondeo acia abajo: " + Math.Floor(nu2));
Console.WriteLine("Redondeo acia normal: " + Math.Round(nu2));
//Maximo valor 
Console.WriteLine("Maximo valor entre 10 y 20: " + Math.Max(10, 20));
//Minimo valor
Console.WriteLine("Minimo valor entre 10 y 20: " + Math.Min(10, 20));
//Valor de pi
Console.WriteLine("Valor de pi: " + Math.PI);

//Calcular el radio de un circulo 
Console.WriteLine("Calcular el area de un circulo ejercicio Math");
double radio = 5.0;
double area = Math.PI * Math.Pow(radio, 2);
//el area de un circulo es pi por el radio al cuadrado
Console.WriteLine($"El area del circulo con radio {radio} es: {Math.Round(area)}");

//Clase string

string linea1 = "Hola, este es un curso de C# en consola";
Console.WriteLine(linea1);

string linea2 = "esto es una linea \n" +
    "esto es otra linea \n" +
    "esto es una linea mas";
Console.WriteLine(linea2);

string linea3 = @"Esta es la primera linea
               Esta es la segunda linea
               Esta es la tercera linea";
Console.WriteLine(linea3);

//Funciones de la clase string
Console.WriteLine($"Texto {linea1}");
Console.WriteLine($"Longitud de linea1: {linea1.Length}");
Console.WriteLine($"Mayusculas: {linea1.ToUpper()}");
Console.WriteLine($"Minusculas: {linea1.ToLower()}");
Console.WriteLine($"Contiene 'curso': {linea1.Contains("curso")}");
Console.WriteLine($"Empieza con 'Hola': {linea1.StartsWith("Hola")}");
Console.WriteLine($"Termina con 'consola': {linea1.EndsWith("consola")}");
Console.WriteLine($"Posicion de 'C#': {linea1.IndexOf("C#")}"); //devuelve la posicion de la primera aparicion de "C#", si no lo encuentra devuelve -1
Console.WriteLine($"Subtexto(2, 4): {linea1.Substring(2, 4)}"); //devuelve un subtexto desde la posicion 2 con longitud 4
Console.WriteLine($"Remplazar 'Hola' por 'Ola': {linea1.Replace("Hola", "Ola")}");
Console.WriteLine("Cortar espacios: " + linea1.Trim()); //elimina los espacios al inicio y al final de la cadena

//Arrays
Console.WriteLine("Arrays");

int[] enteros = new int[5]; //declaracion de un array de enteros con 5 elementos
double[] precios = [150.34, 13.50, 400, 99, 35.8];

enteros[0] = 10;
enteros[1] = 20;
enteros[2] = 30;
enteros[3] = 40;
enteros[4] = 50;
Console.WriteLine($"Primer elemento del array de enteros: {enteros[3]}");

int[] numeros = [14, 23, 76, 43, 56, 87, 23];
Console.WriteLine($"Tercer elemento del array de numeros: {numeros[2]}");

for (int i = 0; i < numeros.Length; i++)
{
    Console.WriteLine($"Elemento {i}: {numeros[i]}");
}
Console.WriteLine($"Cantidad de elementos {numeros.Length}");
Array.Sort(numeros); //ordena el array de menor a mayor
Console.WriteLine($"Array ordenado: {string.Join(",", numeros)}");
Array.Reverse(numeros); //ordena el array de mayor a menor
Console.WriteLine($"Array ordenado: {string.Join(",", numeros)}");

string[] nombres = ["Nicolas", "Sofia", "Ana", "Sasuke"];
Array.Sort(nombres); //ordena el array de nombres alfabeticamente
Console.WriteLine($"Array ordenado nombres: {string.Join(",", nombres)}");
int posicion = Array.IndexOf(nombres, "Ana"); //devuelve la posicion de la primera aparicion de "Ana" en el array de nombres, si no lo encuentra devuelve -1
Console.WriteLine($"El nombre Ana esta en la posicion: {posicion}");
Array.Clear(nombres); //elimina todos los elementos del array de nombres, los elementos quedan con el valor por defecto (null para string, 0 para int, etc) 
Console.WriteLine($"Array de nombres despues de Clear: {string.Join(",", nombres)}");
Array.Fill(numeros, 99); //llena el array de numeros con el valor 99
Console.WriteLine($"Array de numeros despues de Fill: {string.Join(",", numeros)}");

//Operaciones con arrays
Console.WriteLine("Operaciones con arrays");
int[] array1 = [1, 2, 3, 4, 5];
int arraySum = array1.Sum(); //suma todos los elementos del array
Console.WriteLine($"Suma de array1: {arraySum}");

var Mayorque3 = array1.Where(n => n > 3).ToArray(); //devuelve un nuevo array con los elementos de array1 que son mayores que 3
Console.WriteLine($"Elementos mayores que 3: {string.Join(",", Mayorque3)}");

int[] array2 = (int[])array1.Clone();
Console.WriteLine($"Array2 clonado de array1: {string.Join(",", array2)}");

int[] array3 = [10, 20, 30, 40, 50];
int[] array4 = [1, 2, 3, 4, 5];
int[] suma = new int[array3.Length];

for (int i = 0; i < array3.Length; i++)
{
    suma[i] = array3[i] + array4[i];
}
Console.WriteLine($"Suma de array3 y array4: {string.Join(",", suma)}");

Console.ReadKey();

//Clases Notas

class Persona
{
    //Atributos de la clase
    public string Nombre { get; set; } = "Nicolas";
    public int Edad { get; set; } = 20;
    public string direccion { get; set; } = "Desconocida";
    public double salario { get; set; } = 1750000.30;
    public bool activo { get; set; } = true;

    static void Main(string[] args) //Metodo principal de la aplicacion
    {
        //Creacion de un objeto de la clase Persona
        Persona persona1 = new Persona();
        //Acceso a los atributos del objeto
        Console.WriteLine("Nombre: " + persona1.Nombre);
        Console.WriteLine("Edad: " + persona1.Edad);
        Console.WriteLine("Direccion: " + persona1.direccion);
        Console.WriteLine("Salario: " + persona1.salario);
        Console.WriteLine("Activo: " + persona1.activo);

        persona1.saludar();
        persona1.despedirse();

        Console.ReadKey();
    }

    public void saludar()
    {
        Console.WriteLine("Hola, mi nombre es " + Nombre);
    }

    public void despedirse()
    {
        Console.WriteLine("Adios, nos vemos pronto");
    }
}

class prueba
{
    public void Saludar() //Metodo que no retorna datos
    {
        Console.WriteLine("Hola mundo");
    }

    public string Despedir() //Metodo que no retorna datos
    {
        return "Adios mundo";
    }

    public int Sumar() //Metodo que retorna un dato de tipo entero
    {
        int a = 10, b = 20;
        return a + b;
    }

    static void Main(string[] args)
    {
        prueba p = new prueba();
        p.Saludar();

        Console.WriteLine(p.Despedir());
        Console.WriteLine($"La suma de los numeros es {p.Sumar()}");

        Console.ReadKey();
    }
}
class Prueba2
{
    private string nombre;

    public string Nombre // Propiedad con getter y setter personalizados
    {
        get { return nombre; }
        set { nombre = value; }
    }

    public string Precio { get; set; } // Propiedad autoimplementada

    public Prueba2(string nombre, string precio)
    {
        this.nombre = nombre;
        this.Precio = precio;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Precio: {Precio}");
    }

    static void Main(string[] args)
    {

        Console.Write("Ingrese su nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese el precio: ");
        string precio = Console.ReadLine();

        Prueba2 prueba = new Prueba2(nombre, precio);

        prueba.MostrarInformacion();

        Console.ReadKey();
    }
}

class Listas
{
    public void Datos()
    {
        List<string> nombres = new List<string>();

        nombres.Add("Nicolas");
        nombres.Add("David");
        nombres.Add("Sasuke");
        nombres.Add("Enano");

        foreach (string x in nombres)
        {
            Console.WriteLine(x);
        }

        nombres.Insert(0, "Sakura");
        Console.WriteLine("Despues de insertar Sakura en la posicion 0"); //Inserta el nombre Sakura en la posicion 0, es decir, al inicio de la lista

        foreach (string x in nombres)
        {
            Console.WriteLine(x);
        }

        bool existe = nombres.Contains("Sakura"); //Verifica si el nombre Sakura existe en la lista, devuelve true o false
        Console.WriteLine($"Existe o no el nombre Sakura: {existe}");

        int posicion = nombres.IndexOf("Sakura"); //Devuleve la posicion del nombre 
        Console.WriteLine($"posicion del nombre Saukra: {posicion}");

        nombres.Clear();
        Console.WriteLine("Despues de limpiar la lista"); //Elimina todos los elementos de la lista

        foreach (string x in nombres)
        {
            Console.WriteLine(x);
        }

        List<int> numeros = new List<int>();

        numeros.Add(1435);
        numeros.Add(24);
        numeros.Add(356);
        numeros.Add(8444);
        numeros.Add(3222);

        foreach (var i in numeros)
        {
            Console.WriteLine(i);
        }

        numeros.Remove(356);
        Console.WriteLine("Despues de eliminar el numero 356"); //Elimina el numero 356

        foreach (var i in numeros)
        {
            Console.WriteLine(i);
        }

        numeros.RemoveAt(0);
        Console.WriteLine("Despues de eliminar el primer numero"); //Elimina el numero que se encuentra en la posicion 0, en este caso el numero 1435

        foreach (var i in numeros)
        {
            Console.WriteLine(i);
        }

        numeros.Sort();
        Console.WriteLine("Despues de ordenar los numeros"); //Ordena los numeros de menor a mayor

        foreach (var i in numeros)
        {
            Console.WriteLine(i);
        }

        numeros.Reverse();
        Console.WriteLine("Despues de ordenar los numeros"); //Ordena los numeros al reves, de mayor a menor

        foreach (var i in numeros)
        {
            Console.WriteLine(i);
        }
    }

    public void mapas()
    {
        Dictionary<int, string> frutas = new Dictionary<int, string>();

        frutas.Add(1, "Manzana");
        frutas.Add(2, "Pera");
        frutas.Add(3, "Naranja");
        frutas.Add(4, "Sandia");

        Console.WriteLine(frutas[1]); //Devuelve el valor asociado a la clave 1, en este caso "Manzana"
        Console.WriteLine("Todos los elementos: ");

        foreach (var i in frutas)
        {
            Console.WriteLine($"Clave: {i.Key}, nombre: {i.Value}");
        }

        //Removemos el elemento con clave 2, es decir, la pera
        frutas.Remove(2);
        Console.WriteLine("Despues de eliminar la pera: ");
        foreach (var i in frutas)
        {
            Console.WriteLine($"Clave: {i.Key}, nombre: {i.Value}");
        }

        //Buscamos si existe la clave 3, es decir, la naranja
        Console.WriteLine("Existe el elemento con clave 3?: " + frutas.ContainsKey(3));
        //Buscamos si existe un elemento con nombre "Sandia"
        Console.WriteLine("Existe el elemento con nombre 'Sandia'?: " + frutas.ContainsValue("Sandia"));
        //Contar los elementos del mapa
        Console.WriteLine("Cantidad de elementos en el mapa: " + frutas.Count);
        //Limpiar el mapa
        frutas.Clear();
        Console.WriteLine("Despues de limpiar el mapa: " + frutas.Count);
    }

    static void Main(string[] args)
    {
        Listas lista1 = new Listas();
        lista1.mapas();
        Console.ReadKey();
    }
}

class Auto
{
    string marca, modelo, color;
    int anio, velocidad;
    bool encendido, acelera;

    public Auto(string marca, string modelo, string color, int anio, int velocidad)
    {
        this.marca = marca;
        this.modelo = modelo;
        this.color = color;
        this.anio = anio;
        this.velocidad = velocidad;
    }

    public void Informacion()
    {
        Console.WriteLine("----------INFORMACION DEL AUTO----------");
        Console.WriteLine($"Marca: {marca}");
        Console.WriteLine($"Modelo: {modelo}");
        Console.WriteLine($"Color: {color}");
        Console.WriteLine($"Año: {anio}");
        Console.WriteLine($"Velocidad: {velocidad}km/h");
    }

    public string Encender(bool estado)
    {
        this.encendido = estado;
        return $"El auto esta {(this.encendido ? "encendido" : "apagado")}";
    }

    public void Acelerar(bool aceleracion)
    {
        this.acelera = aceleracion;
        Console.WriteLine($"El auto esta {(this.encendido && this.acelera ? "acelerando" : "detenido")}");
    }

    static void Main(string[] args)
    {
        Auto miAuto = new Auto("Toyota", "Corolla", "Rojo", 2020, 180);
        miAuto.Informacion();
        Console.WriteLine(miAuto.Encender(true));
        miAuto.Acelerar(true);
        Console.ReadKey();
    }
}

class Camion
{
    private string marca, modelo, color;
    public Camion()
    {
        marca = "Volvo";
        modelo = "FH16";
        color = "Blanco";
    }

    public void MostrarInformacion(int velocidad, int anio)
    {
        Console.WriteLine($"Marca: {marca}");
        Console.WriteLine($"Modelo: {modelo}");
        Console.WriteLine($"Color: {color}");
        Console.WriteLine($"Velocidad: {velocidad}");
        Console.WriteLine($"anio: {anio}");
    }
}

class Auto
{
    string marca, modelo, color;
    int anio, velocidad;
    bool encendido, acelera;

    public Auto(string marca, string modelo, string color, int anio, int velocidad)
    {
        this.marca = marca;
        this.modelo = modelo;
        this.color = color;
        this.anio = anio;
        this.velocidad = velocidad;
    }
    static void Main(string[] args)
    {
        Camion camion1 = new Camion();
        camion1.MostrarInformacion(120, 2022);
        Console.Write("");
        Console.ReadKey();
    }
}

public class Animal
{
    public string Nombre { get; set; }

    public void Comer()
    {
        Console.WriteLine($"{Nombre} esta comiendo");
    }

    public void Dormir()
    {
        Console.WriteLine($"{Nombre} esta durmiendo");
    }

    protected void Respirar()
    {
        Console.WriteLine($"{Nombre} esta respirando");
    }
}

public class Perro : Animal
{
    public void Ladrar()
    {
        Console.WriteLine($"{Nombre} esta ladrando");
    }
}

public class Program
{
    static void Main(string[] args)
    {
        Perro perro1 = new Perro();
        perro1.Nombre = "Firulais";
        perro1.Dormir();
        perro1.Comer();
        perro1.Ladrar();

        Console.ReadKey();
    }
}