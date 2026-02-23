using System;
using System.Collections.Generic;
using System.Linq;

class ProgramaVacunacion
{
    static void Main()
    {
        // 1. Crear conjunto de 500 ciudadanos ficticios
        HashSet<string> ciudadanos = new HashSet<string>();
        for (int i = 1; i <= 500; i++)
        {
            ciudadanos.Add("Ciudadano " + i);
        }

        // 2. Crear conjunto de 75 vacunados con Pfizer
        HashSet<string> pfizer = new HashSet<string>();
        Random rnd = new Random();
        while (pfizer.Count < 75)
        {
            int id = rnd.Next(1, 501);
            pfizer.Add("Ciudadano " + id);
        }

        // 3. Crear conjunto de 75 vacunados con AstraZeneca
        HashSet<string> astra = new HashSet<string>();
        while (astra.Count < 75)
        {
            int id = rnd.Next(1, 501);
            astra.Add("Ciudadano " + id);
        }

        // 4. Ciudadanos que han recibido ambas dosis (intersección)
        HashSet<string> ambasDosis = new HashSet<string>(pfizer);
        ambasDosis.IntersectWith(astra);

        // 5. Ciudadanos que solo han recibido Pfizer
        HashSet<string> soloPfizer = new HashSet<string>(pfizer);
        soloPfizer.ExceptWith(astra);

        // 6. Ciudadanos que solo han recibido AstraZeneca
        HashSet<string> soloAstra = new HashSet<string>(astra);
        soloAstra.ExceptWith(pfizer);

        // 7. Ciudadanos que no se han vacunado
        HashSet<string> noVacunados = new HashSet<string>(ciudadanos);
        noVacunados.ExceptWith(pfizer);
        noVacunados.ExceptWith(astra);

        // 8. Mostrar resultados con nombres
        Console.WriteLine("===== Resultados de Vacunación =====\n");

        Console.WriteLine($"Ciudadanos que no se han vacunado ({noVacunados.Count}):");
        Console.WriteLine(string.Join(", ", noVacunados) + "\n");

        Console.WriteLine($"Ciudadanos que han recibido ambas dosis ({ambasDosis.Count}):");
        Console.WriteLine(string.Join(", ", ambasDosis) + "\n");

        Console.WriteLine($"Ciudadanos que solo han recibido Pfizer ({soloPfizer.Count}):");
        Console.WriteLine(string.Join(", ", soloPfizer) + "\n");

        Console.WriteLine($"Ciudadanos que solo han recibido AstraZeneca ({soloAstra.Count}):");
        Console.WriteLine(string.Join(", ", soloAstra) + "\n");
    }
}
