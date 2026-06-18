using Spectre.Console;

// Solicitar datos al usuario
decimal valorPrestamo = AnsiConsole.Ask<decimal>("Indica el monto del préstamo:");
decimal InteresAnual = AnsiConsole.Ask<decimal>("Indica el porcentaje de interés:");
int cantidadMeses = AnsiConsole.Ask<int>("Indica el tiempo del préstamo:");

// Calcular cuota mensual
decimal interesMensual = (InteresAnual / 12) / 100;

//Calculo de la cuota utilizando la fórmula de amortización
decimal cuota = Math.Round( 
    valorPrestamo * (interesMensual / (1 - (decimal)Math.Pow(1 + (double)interesMensual, -cantidadMeses))),
    2
);

//Inicia el saldo con el valor del préstamo
decimal saldo = valorPrestamo;

// Creación de la tabla de amortización
var table = new Table();
table.RoundedBorder();
table.BorderColor(Color.MediumPurple1);
table.Title("[MediumPurple1 bold]TABLA DE AMORTIZACIÓN[/]");

// Agregar columnas a la tabla
table.AddColumn("[cyan2 bold]Mes[/]");
table.AddColumn("[cyan2 bold]Cuota[/]");
table.AddColumn("[cyan2 bold]Interés[/]");
table.AddColumn("[cyan2 bold]Capital[/]");
table.AddColumn("[cyan2 bold]Saldo[/]");

//ciclo para calcular los valores de cada mes y agregarlos a la tabla
for (int i = 1; i <= cantidadMeses; i++)
{
    // Calcular interés para el mes actual
    decimal interes = saldo * interesMensual;

    //Calculo de capital pagado en el mes actual
    decimal capital = cuota - interes;

    // Actualizar el saldo restante
    saldo -= capital;

    // Asegurar que el saldo no sea negativo en el último mes
    if (i == cantidadMeses)
    {
        saldo = 0;
    }
    // Agregar fila a la tabla con los valores calculados
    table.AddRow(
        i.ToString(),
        cuota.ToString("C"),
        interes.ToString("C"),
        capital.ToString("C"),
        saldo.ToString("C")
    );
}

//Mostrar la tabla de amortización en la consola
AnsiConsole.Write(table);

