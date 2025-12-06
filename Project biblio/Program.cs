using DigitalLibraryManager.Exceptions;
using DigitalLibraryManager.Models;
using DigitalLibraryManager.Services;
using System;

namespace DigitalLibraryManager
{
    class Program
    {
        static void Main()
        {
            var bibliotheque = new Bibliotheque();
            bool continuer = true;
            const string fichierSauvegarde = "bibliothèque_sauvegarde.txt";

            Console.WriteLine("==========================================");
            Console.WriteLine("GESTIONNAIRE DE BIBLIOTHEQUE NUMERIQUE");
            Console.WriteLine("==========================================");

            while (continuer)
            {
                AfficherMenu();
                var choix = Console.ReadLine();

                try
                {
                    switch (choix)
                    {
                        case "1":
                            AjouterDocumentMenu(bibliotheque);
                            break;
                        case "2":
                            bibliotheque.AfficherTous();
                            break;
                        case "3":
                            RechercherDocumentMenu(bibliotheque);
                            break;
                        case "4":
                            SupprimerDocumentMenu(bibliotheque);
                            break;
                        case "5":
                            bibliotheque.Sauvegarder(fichierSauvegarde);
                            break;
                        case "6":
                            bibliotheque.Charger(fichierSauvegarde);
                            break;
                        case "7":
                            continuer = false;
                            Console.WriteLine("Au revoir !");
                            break;
                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (DocumentNonTrouveException ex)
                {
                    Console.WriteLine("ERREUR: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERREUR inattendue: " + ex.Message);
                }

                Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                Console.ReadKey();
            }
        }

        static void AfficherMenu()
        {
            Console.Clear();
            Console.WriteLine("=== MENU PRINCIPAL ===");
            Console.WriteLine("1. Ajouter un document");
            Console.WriteLine("2. Afficher tous les documents");
            Console.WriteLine("3. Rechercher par mot-clé");
            Console.WriteLine("4. Supprimer un document");
            Console.WriteLine("5. Sauvegarder dans un fichier");
            Console.WriteLine("6. Charger depuis un fichier");
            Console.WriteLine("7. Quitter");
            Console.Write("Votre choix: ");
        }

        static void AjouterDocumentMenu(Bibliotheque bibliotheque)
        {
            Console.WriteLine("\nType de document:");
            Console.WriteLine("1. Livre");
            Console.WriteLine("2. Magazine");
            Console.WriteLine("3. PDF");
            Console.Write("Choix: ");
            var type = Console.ReadLine();

            Console.Write("Titre: ");
            var titre = Console.ReadLine();
            Console.Write("Auteur: ");
            var auteur = Console.ReadLine();
            Console.Write("Année: ");
            var annee = int.Parse(Console.ReadLine());

            switch (type)
            {
                case "1":
                    Console.Write("Nombre de pages: ");
                    var pages = int.Parse(Console.ReadLine());
                    bibliotheque.AjouterDocument(new Livre(titre, auteur, annee, pages));
                    break;
                case "2":
                    Console.Write("Numéro: ");
                    var numero = int.Parse(Console.ReadLine());
                    bibliotheque.AjouterDocument(new Magazine(titre, auteur, annee, numero));
                    break;
                case "3":
                    Console.Write("Taille en Mo: ");
                    var taille = double.Parse(Console.ReadLine());
                    bibliotheque.AjouterDocument(new DocumentPDF(titre, auteur, annee, taille));
                    break;
                default:
                    Console.WriteLine("Type invalide.");
                    break;
            }
        }

        static void RechercherDocumentMenu(Bibliotheque bibliotheque)
        {
            Console.Write("Mot-clé de recherche: ");
            var motCle = Console.ReadLine();
            var resultats = bibliotheque.Rechercher(motCle);

            if (resultats.Count == 0)
                Console.WriteLine("Aucun document trouvé.");
            else
            {
                Console.WriteLine(resultats.Count + " document(s) trouvé(s):");
                foreach (var doc in resultats)
                    doc.AfficherDetails();
            }
        }

        static void SupprimerDocumentMenu(Bibliotheque bibliotheque)
        {
            Console.Write("ID du document à supprimer: ");
            var id = Guid.Parse(Console.ReadLine());
            bibliotheque.SupprimerDocument(id);
        }
    }
}