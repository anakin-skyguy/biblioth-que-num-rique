using DigitalLibraryManager.Exceptions;
using DigitalLibraryManager.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DigitalLibraryManager.Services
{
    public class Bibliotheque
    {
        private List<Document> documents = new List<Document>();

        public void AjouterDocument(Document d)
        {
            documents.Add(d);
            Console.WriteLine("Document ajouté: " + d.Titre);
        }

        public void SupprimerDocument(Guid id)
        {
            var doc = documents.FirstOrDefault(d => d.Id == id);
            if (doc == null)
                throw new DocumentNonTrouveException("Document avec ID " + id + " non trouvé.");
            
            documents.Remove(doc);
            Console.WriteLine("Document supprimé: " + doc.Titre);
        }

        public List<Document> Rechercher(string motCle)
        {
            return documents.Where(d =>
                d.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                d.Auteur.Contains(motCle, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                Console.WriteLine("La bibliothèque est vide.");
                return;
            }

            Console.WriteLine("Bibliothèque (" + documents.Count + " documents):");
            foreach (var doc in documents)
            {
                doc.AfficherDetails();
            }
        }

        public void Sauvegarder(string cheminFichier)
        {
            try
            {
                using (var stream = new FileStream(cheminFichier, FileMode.Create))
                using (var writer = new StreamWriter(stream))
                {
                    foreach (var doc in documents)
                    {
                        if (doc is Livre livre)
                            writer.WriteLine("Livre;" + livre.Id + ";" + livre.Titre + ";" + livre.Auteur + ";" + livre.Annee + ";" + livre.NombrePages);
                        else if (doc is Magazine magazine)
                            writer.WriteLine("Magazine;" + magazine.Id + ";" + magazine.Titre + ";" + magazine.Auteur + ";" + magazine.Annee + ";" + magazine.Numero);
                        else if (doc is DocumentPDF pdf)
                            writer.WriteLine("PDF;" + pdf.Id + ";" + pdf.Titre + ";" + pdf.Auteur + ";" + pdf.Annee + ";" + pdf.TailleEnMo);
                    }
                }
                Console.WriteLine("Sauvegarde réussie: " + documents.Count + " documents");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Erreur d'accès au fichier: " + ex.Message);
            }
        }

        public void Charger(string cheminFichier)
        {
            try
            {
                if (!File.Exists(cheminFichier))
                    throw new FileNotFoundException("Fichier introuvable.");

                var nouvelleListe = new List<Document>();
                
                using (var stream = new FileStream(cheminFichier, FileMode.Open))
                using (var reader = new StreamReader(stream))
                {
                    string ligne;
                    while ((ligne = reader.ReadLine()) != null)
                    {
                        var parties = ligne.Split(';');
                        if (parties.Length < 6) continue;

                        var type = parties[0];
                        var id = Guid.Parse(parties[1]);
                        var titre = parties[2];
                        var auteur = parties[3];
                        var annee = int.Parse(parties[4]);

                        switch (type)
                        {
                            case "Livre":
                                var livre = new Livre(titre, auteur, annee, int.Parse(parties[5]));
                                livre.Id = id;
                                nouvelleListe.Add(livre);
                                break;
                            case "Magazine":
                                var magazine = new Magazine(titre, auteur, annee, int.Parse(parties[5]));
                                magazine.Id = id;
                                nouvelleListe.Add(magazine);
                                break;
                            case "PDF":
                                var pdf = new DocumentPDF(titre, auteur, annee, double.Parse(parties[5]));
                                pdf.Id = id;
                                nouvelleListe.Add(pdf);
                                break;
                            default:
                                Console.WriteLine("Type de document inconnu: " + type);
                                break;
                        }
                    }
                }

                documents = nouvelleListe;
                Console.WriteLine("Chargement réussi: " + documents.Count + " documents");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("ERREUR: " + ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("ERREUR: Format de fichier incorrect.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("ERREUR d'accès au fichier: " + ex.Message);
            }
        }
    }
}