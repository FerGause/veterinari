public class Veterinari
{
    //Statics
    private static int comptadorVeterinaris;
    private static double souTotalEmpresa;

    public static int getComptadorVeterinaris()
    {
        return comptadorVeterinaris;
    }

    private static void setComptadorVeterinaris(int value)
    {
        comptadorVeterinaris = value;
    }

    public static double getSouTotalEmpresa()
    {
        return souTotalEmpresa;
    }

    private static void setSouTotalEmpresa(double value)
    {
        souTotalEmpresa = value;
    }
    //No statics
    private string nom;
    private int numeroCollegiat;
    private string especialitat;
    private int anysExperiencia;
    private int salariBase;
    private bool enActiu;
    private Torn tornAssignat;
    private CategoriaProfessional categoria;
    
    //Objecte constructor
    public Veterinari(string nom, int numeroCollegiat, string especialitat, int anysExperiencia,
        int salariBase, bool enActiu, Torn tornAssignat)
    {

        this.nom = nom;
        this.numeroCollegiat = numeroCollegiat;
        this.especialitat = especialitat;
        this.anysExperiencia = anysExperiencia;
        this.categoria = DeterminarCategoria(anysExperiencia);
        this.tornAssignat = tornAssignat;
        SetSalariBase(salariBase);
        this.enActiu = enActiu;
        setComptadorVeterinaris(getComptadorVeterinaris() + 1);
    }
    //Gets i Sets
    public string GetNom()
    {
        return this.nom;
    }

    public void SetNom(string nouNom)
    {
        this.nom = nouNom;
    }

    public int GetNumeroCollegiat()
    {
        return this.numeroCollegiat;
    }

    public void SetNumeroCollegiat(int nouNumeroCollegiat)
    {
        this.numeroCollegiat = nouNumeroCollegiat;
    }

    public string GetEspecialitat()
    {
        return this.especialitat;
    }

    public void SetEspecialitat(string novaEspecialitat)
    {
        this.especialitat = novaEspecialitat;
    }

    public int GetAnysExperiencia()
    {
        return this.anysExperiencia;
    }

    public int GetSalariBase()
    {
        return this.salariBase;
    }

    public void SetSalariBase(int nouSalariBase)
    {
        double salariAnterior = CalcularSalariTotal();
        this.salariBase = Math.Max(0, nouSalariBase);
        setSouTotalEmpresa(getSouTotalEmpresa() + CalcularSalariTotal() - salariAnterior);
    }

    public bool GetEnActiu()
    {
        return this.enActiu;
    }

    public void SetEnActiu(bool actiu)
    {
        this.enActiu = actiu;
    }

    public Torn GetTornAssignat()
    {
        return this.tornAssignat;
    }

    public void SetTornAssignat(Torn nouTorn)
    {
        double salariAnterior = CalcularSalariTotal();
        this.tornAssignat = nouTorn;
        setSouTotalEmpresa(getSouTotalEmpresa() + CalcularSalariTotal() - salariAnterior);
    }

    public CategoriaProfessional GetCategoria()
    {
        return this.categoria;
    }
    //Metodes
    public double CalcularSalariTotal()
    {
        double complementCategoria = 0;
        switch (this.categoria)
        {
            case CategoriaProfessional.Junior:
                complementCategoria = 0;
                break;
            case CategoriaProfessional.SemiSenior:
                complementCategoria = 0.10;
                break;
            case CategoriaProfessional.Senior:
                complementCategoria = 0.20;
                break;
        }

        double complementTorn = 0;
        switch (this.tornAssignat)
        {
            case Torn.Mati:
                complementTorn = 0;
                break;
            case Torn.Tarda:
                complementTorn = 0.05;
                break;
            case Torn.Vespre:
                complementTorn = 0.10;
                break;
        }

        return this.salariBase * (1 + complementCategoria + complementTorn);
    }

    public void AfegirAnyExperiencia()
    {
        double salariAnterior = CalcularSalariTotal();
        this.anysExperiencia++;
        this.categoria = DeterminarCategoria(this.anysExperiencia);
        setSouTotalEmpresa(getSouTotalEmpresa() + CalcularSalariTotal() - salariAnterior);
    }

    public void MostrarInformacio()
    {
        Console.WriteLine($"Nom: {GetNom()}");
        Console.WriteLine($"Número de col·legiat: {GetNumeroCollegiat()}");
        Console.WriteLine($"Especialitat: {GetEspecialitat()}");
        Console.WriteLine($"Anys d'experiència: {GetAnysExperiencia()}");
        Console.WriteLine($"Salari base: {GetSalariBase()}");
        Console.WriteLine($"En actiu: {GetEnActiu()}");
        Console.WriteLine($"Torn assignat: {GetTornAssignat()}");
        Console.WriteLine($"Categoria: {GetCategoria()}");
        Console.WriteLine($"Salari total: {CalcularSalariTotal():F2}");
    }

    public static void MostrarResumEmpresa()
    {
        Console.WriteLine($"Nombre total de veterinaris contractats: {getComptadorVeterinaris()}");
        Console.WriteLine($"Despesa salarial total de la clínica: {getSouTotalEmpresa():F2}");
    }

    private static CategoriaProfessional DeterminarCategoria(int anysExperiencia)
    {
        switch (anysExperiencia)
        {
            case <= 2:
                return CategoriaProfessional.Junior;
            case <= 5:
                return CategoriaProfessional.SemiSenior;
            default:
                return CategoriaProfessional.Senior;
        }
    }
}

