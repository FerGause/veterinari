Console.WriteLine("Resum inicial de l'empresa:");
Veterinari.MostrarResumEmpresa();
//Crear objectes veterinari
Console.WriteLine();

Veterinari v1a = new("Miquel Álvarez", 1001, "Medicina general", 1, 2200, true, Torn.Mati);
Veterinari v4a = new("Mario Pardo", 1002, "Dermatologia", 4, 2500, true, Torn.Tarda);
Veterinari v5a = new("Angelina Silva", 1003, "Cirugia", 5, 2800, true, Torn.Vespre);
Veterinari v8a = new("Xiaoyi Song", 1004, "Diagnòstic", 8, 2600, false, Torn.Mati);
Veterinari v10a = new("Jaume Maimó", 1005, "Cardiologia", 10, 3200, true, Torn.Tarda);
Veterinari v12a = new("Isabella Osorio", 1006, "Oftalmologia", 12, 3400, true, Torn.Vespre);
Veterinari v2a = new("Jaime Obrador", 1007, "Traumatologia", 2, 2300, false, Torn.Tarda);
Veterinari v11a = new("Fernando Gause", 1008, "Anestèsia", 11, 2700, true, Torn.Vespre);
//camvies
v8a.SetEnActiu(true);
v2a.SetEspecialitat("Neurologia");
v12a.SetSalariBase(v12a.GetSalariBase() + 100);
v11a.SetTornAssignat(Torn.Tarda);

Console.WriteLine($"Categoria inicial de {v1a.GetNom()}: {v1a.GetCategoria()}");
while (v1a.GetCategoria() == CategoriaProfessional.Junior)
{
    v1a.AfegirAnyExperiencia();
}
Console.WriteLine($"Categoria després d'afegir experiència: {v1a.GetCategoria()}");

Console.WriteLine($"Categoria inicial de {v5a.GetNom()}: {v5a.GetCategoria()}");
while (v5a.GetCategoria() != CategoriaProfessional.Senior)
{
    v5a.AfegirAnyExperiencia();
}
Console.WriteLine($"Categoria després d'afegir experiència: {v5a.GetCategoria()}");
Console.WriteLine();
//llista de veterinaris
Veterinari[] veterinaris =
{
    v1a,
    v4a,
    v5a,
    v8a,
    v10a,
    v12a,
    v2a,
    v11a
};
//Mostrar cada veterinari
foreach (Veterinari veterinari in veterinaris)
{
    veterinari.MostrarInformacio();
    Console.WriteLine();
}

Console.WriteLine("Resum final de la clínica:");
Veterinari.MostrarResumEmpresa();
//enums
public enum Torn
{
    Mati,
    Tarda,
    Vespre,
}
public enum CategoriaProfessional
{
    Junior,
    SemiSenior,
    Senior
}
