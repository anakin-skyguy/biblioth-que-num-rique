namespace DigitalLibraryManager.Models
{
    public class Livre : Document
    {
        public int NombrePages { get; set; }

        public Livre(string titre, string auteur, int annee, int nombrePages)
            : base(titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine("[LIVRE] ID: " + Id);
            Console.WriteLine("   Titre: " + Titre);
            Console.WriteLine("   Auteur: " + Auteur);
            Console.WriteLine("   Année: " + Annee);
            Console.WriteLine("   Pages: " + NombrePages);
            Console.WriteLine();
        }
    }
}