using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace VolunTap.Services
{
    public static class AsistentaHelper
    {
        private static readonly List<(Regex pattern, string response)> reguli = new()
        {
            (new Regex(@"\b(parola|am uitat parola|resetare parola)\b", RegexOptions.IgnoreCase),
             "Pentru resetarea parolei: acceseaza ecranul Am uitat parola, introdu emailul, apoi codul primit si seteaza parola noua."),

            (new Regex(@"\b(cum (fac|cree[az]?) (un )?eveniment(e)?|organizez(ez)? (un )?eveniment(e)?)\b", RegexOptions.IgnoreCase),
             "Pentru a crea un eveniment: mergi la Activitati, apasa Creeaza Eveniment, completeaza detaliile si salveaza."),

            (new Regex(@"\b(obtin|role|rol|cum pot avea|cum obtin) rol(ul)? de organizator\b", RegexOptions.IgnoreCase),
             "Pentru a deveni organizator: acceseaza Contul Meu > Aplica pentru Organizator si asteapta aprobarea adminului."),

            (new Regex(@"\b(renunt|vreau sa renunt) la rol(ul)? de organizator\b", RegexOptions.IgnoreCase),
             "Pentru a renunta la rolul de organizator: mergi in Contul Meu si apasa Renunta la Organizator."),

            (new Regex(@"\b(evenimente(le)? in desfasurare|evenimente active)\b", RegexOptions.IgnoreCase),
             "Poti vedea toate evenimentele in desfasurare din pagina Activitati."),

            (new Regex(@"\b(evenimente(le)? (mele )? la care particip|evenimente in desfasurare la care particip)\b", RegexOptions.IgnoreCase),
             "Poti vedea evenimentele active la care participi din pagina Activitati > Evenimente in desfasurare la care particip."),

            (new Regex(@"\b(evenimente(le)? incheiate|ce evenimente s-au incheiat)\b", RegexOptions.IgnoreCase),
             "Poti vedea toate evenimentele incheiate din pagina Activitati > Evenimente Incheiate."),

            (new Regex(@"\b(evenimente(le)? la care am participat|participarile mele)\b", RegexOptions.IgnoreCase),
             "Poti vedea evenimentele incheiate la care ai participat din pagina Activitati > Evenimente Incheiate La Care Am Participat."),

            (new Regex(@"\b(evenimente(le)? mele (active|in desfasurare|organizez))\b", RegexOptions.IgnoreCase),
             "Poti vedea evenimentele active pe care le organizezi in pagina Activitati > Evenimentele Mele In Desfasurare."),

            (new Regex(@"\b(evenimente(le)? mele (incheiate|terminate)|evenimente organizate (incheiate|terminate))\b", RegexOptions.IgnoreCase),
             "Poti vedea evenimentele pe care le-ai organizat si care s-au incheiat in pagina Activitati > Evenimentele Mele Incheiate."),

            (new Regex(@"\bactivare cont|activez contul\b", RegexOptions.IgnoreCase),
             "Pentru activarea contului: logheaza-te si introdu codul primit pe email in pagina Activare cont."),

            (new Regex(@"\blog ?out\b|ies(ire)? din cont\b", RegexOptions.IgnoreCase),
             "Pentru delogare: mergi la Contul Meu si apasa Log Out."),

            (new Regex(@"\b(schimb|modific|actualiz)(ez)? (nume|prenume|descriere|data nasterii|gen|poza|profil)\b", RegexOptions.IgnoreCase),
             "Poti edita profilul din Contul Meu: nume, prenume, data nasterii, gen, descriere si poza."),

            (new Regex(@"\b(modific|actualizez|editez?) datele evenimentului\b", RegexOptions.IgnoreCase),
             "Pentru modificarea unui eveniment: acceseaza evenimentul si apasa Modifica, apoi Salveaza."),

            (new Regex(@"\bparticip(ar| la eveniment)|inscriu la (un )?eveniment(e)?\b", RegexOptions.IgnoreCase),
             "Pentru a participa: acceseaza evenimentul dorit si apasa butonul Participa."),

            (new Regex(@"\b(renunt|ies) din eveniment(e)?\b|renunt la (un )?eveniment(e)?\b", RegexOptions.IgnoreCase),
             "Pentru a renunta: intra in eveniment si apasa butonul Renunta."),

            (new Regex(@"\binchei(e|ere)? (un )?eveniment(e)?\b|inchid (un )?eveniment(e)?\b", RegexOptions.IgnoreCase),
             "Pentru a incheia un eveniment: acceseaza evenimentul si apasa Incheie Eveniment."),
        };

        public static string GetReply(string userMsg)
        {
            string msgLower = userMsg.ToLowerInvariant();

            var matches = new List<string>();

            foreach (var regula in reguli)
            {
                if (regula.pattern.IsMatch(msgLower))
                {
                    matches.Add(regula.response);
                }
            }

            if (matches.Count == 0)
            {
                return "Nu am inteles intrebarea ta. Te rog reformuleaza mai clar.";
            }
            else if (matches.Count > 1)
            {
                return "Te rog sa pui o intrebare mai specifica.";
            }
            else
            {
                return matches[0];
            }
        }
    }
}
