using Spectre.Console;

decimal valorPrestamo = AnsiConsole.Ask<decimal>("Indica el monto del préstamo:");
decimal InteresAnual = AnsiConsole.Ask<decimal>("Indica el porcentaje de interés:");
int cantidadMeses = AnsiConsole.Ask<int>("Indica el tiempo del préstamo:");


decimal interesMensual = (InteresAnual / 12) / 100;

decimal cuota = Math.Round( 
    valorPrestamo * (interesMensual / (1 - (decimal)Math.Pow(1 + (double)interesMensual, -cantidadMeses))),
    2
);

decimal saldo = valorPrestamo;

var table = new Table();
table.RoundedBorder();
table.BorderColor(Color.MediumPurple1);
table.Title("[MediumPurple1 bold]TABLA DE AMORTIZACIÓN[/]");

table.AddColumn("[cyan2 bold]Mes[/]");
table.AddColumn("[cyan2 bold]Cuota[/]");
table.AddColumn("[cyan2 bold]Interés[/]");
table.AddColumn("[cyan2 bold]Capital[/]");
table.AddColumn("[cyan2 bold]Saldo[/]");

for (int i = 1; i <= cantidadMeses; i++)
{
    decimal interes = saldo * interesMensual;
    decimal capital = cuota - interes;
    saldo -= capital;

    if (i == cantidadMeses)
    {
        saldo = 0;
    }

    table.AddRow(
        i.ToString(),
        cuota.ToString("C"),
        interes.ToString("C"),
        capital.ToString("C"),
        saldo.ToString("C")
    );
}

AnsiConsole.Write(table);

