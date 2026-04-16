using Cybersecurite;
using System.Numerics;

ProfilSecurite profilSecurite = new ProfilSecurite( true, new DateTime(23/03/2026), new DateTime(21/43/47),  1, true, 1, 5);
Utilisateur utilisateur = new Utilisateur(new DateTime(23/03/2026), "toto@libre.fr",1, "hash123", "Alice","profile",profilSecurite);

Console.WriteLine(utilisateur.ToString());
Console.WriteLine(profilSecurite.ToString());   